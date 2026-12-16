using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using ArrowDynamics.Game;
using UnityEditor.Callbacks;

namespace ArrowDynamics.EditorTools
{
    /// <summary>
    /// Keeps the Google Mobile Ads plugin's settings in step with AdConfig (the plugin refuses to build with an
    /// empty app id), and warns loudly when a release build still carries Google's sample ids. Works by name
    /// through reflection, so this compiles whether or not the plugin is installed.
    /// </summary>
    public sealed class MonetisationSetup : IPreprocessBuildWithReport
    {
        const string SettingsPath = "Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset";
        const string SettingsType = "GoogleMobileAds.Editor.GoogleMobileAdsSettings";

        public int callbackOrder => -100; // before the plugin's own checks

        public void OnPreprocessBuild(BuildReport report)
        {
            if (!PremiumEditionBuild) ApplyAdMobAppIds();
            bool release = (report.summary.options & BuildOptions.Development) == 0;
            if (release && !PremiumEditionBuild && AdConfig.UsesSampleIds && FindType(SettingsType) != null)
                Debug.LogWarning("[Arrow Dynamics] Release build with Google's SAMPLE AdMob ids. Put your own ids in Assets/ArrowDynamics/Game/Services/AdConfig.cs before publishing.");
        }

        /// <summary>Set while a Royal Edition build is running (see Builds).</summary>
        public static bool PremiumEditionBuild;

        [MenuItem("Arrow Dynamics/Monetisation/Apply AdMob App Ids", priority = 30)]
        public static void ApplyAdMobAppIds()
        {
            Type type = FindType(SettingsType);
            if (type == null) return; // plugin not installed
            ScriptableObject settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(SettingsPath);
            if (settings == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath));
                settings = ScriptableObject.CreateInstance(type);
                AssetDatabase.CreateAsset(settings, SettingsPath);
            }
            var so = new SerializedObject(settings);
            bool changed = Set(so, "adMobAndroidAppId", AdConfig.AndroidAppId) | Set(so, "adMobIOSAppId", AdConfig.IosAppId);
            if (!changed) return;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
            Debug.Log("[Arrow Dynamics] AdMob app ids written to " + SettingsPath + (AdConfig.UsesSampleIds ? " (Google sample ids: replace before release)" : ""));
        }

        static bool Set(SerializedObject so, string field, string value)
        {
            SerializedProperty p = so.FindProperty(field);
            if (p == null) { Debug.LogWarning("[Arrow Dynamics] GoogleMobileAdsSettings has no field '" + field + "'; set the app id in Assets → Google Mobile Ads → Settings."); return false; }
            if (p.stringValue == value) return false;
            p.stringValue = value;
            return true;
        }

        /// <summary>
        /// iOS: the tracking-permission text. Only shown if the AdMob privacy message is set up to ask (an IDFA
        /// explainer in AdMob), but iOS ends the app if it is asked for without one.
        /// </summary>
        [PostProcessBuild(100)]
        public static void OnPostprocessBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS || PremiumEditionBuild || FindType(SettingsType) == null) return;
            string plist = Path.Combine(path, "Info.plist");
            if (!File.Exists(plist)) return;
            string text = File.ReadAllText(plist);
            if (text.Contains("NSUserTrackingUsageDescription")) return;
            int end = text.LastIndexOf("</dict>", StringComparison.Ordinal);
            if (end < 0) return;
            text = text.Insert(end, "\t<key>NSUserTrackingUsageDescription</key>\n\t<string>" + TrackingReason + "</string>\n");
            File.WriteAllText(plist, text);
        }

        public const string TrackingReason = "Your choice lets adverts in the free game be more relevant to you. Arrow Dynamics plays the same either way.";

        static Type FindType(string fullName)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type t = asm.GetType(fullName, false);
                if (t != null) return t;
            }
            return null;
        }
    }
}
