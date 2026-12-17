using System;
using System.IO;
using System.Linq;
using System.Text;
using ArrowDynamics.Content;
using ArrowDynamics.Core;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ArrowDynamics.EditorTools
{
    /// <summary>
    /// The repository carries code and generated art, not hand-edited editor assets. On first open
    /// this configures everything else: the stage scene, build settings, player settings and icon.
    /// Safe to run again from the menu at any time.
    /// </summary>
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        public const string ScenePath = "Assets/ArrowDynamics/Scenes/Main.unity";
        private const string Configured = "ArrowDynamics.Configured.v2";

        static ProjectSetup()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                if (!File.Exists(ScenePath) || PlayerSettings.productName != "Arrow Dynamics" || !SessionState.GetBool(Configured, false))
                {
                    Configure(false);
                    SessionState.SetBool(Configured, true);
                }
            };
        }

        [MenuItem("Arrow Dynamics/Configure Project", priority = 0)]
        public static void ConfigureFromMenu() => Configure(true);

        public static void Configure(bool verbose)
        {
            EnsureScene();
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            PlayerSettings.companyName = "Arrowgance";
            PlayerSettings.productName = "Arrow Dynamics";
            PlayerSettings.bundleVersion = string.IsNullOrEmpty(PlayerSettings.bundleVersion) || PlayerSettings.bundleVersion == "0.1" ? "1.0.0" : PlayerSettings.bundleVersion;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.arrowgance.arrowdynamics");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.arrowgance.arrowdynamics");

            // Landscape only, either way up.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.statusBarHidden = true;
            PlayerSettings.runInBackground = false;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.backgroundColor = new Color(0.055f, 0.07f, 0.125f);
            PlayerSettings.colorSpace = ColorSpace.Gamma;
            PlayerSettings.gpuSkinning = false;
            PlayerSettings.MTRendering = true;

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Low);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.iOS, ManagedStrippingLevel.Low);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.renderOutsideSafeArea = true;
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.iOS.requiresFullScreen = true;
            PlayerSettings.iOS.hideHomeButton = true;

            QualitySettings.vSyncCount = 0;
            QualitySettings.antiAliasing = 0;
            QualitySettings.shadows = ShadowQuality.Disable;
            Time.fixedDeltaTime = 1f / 60f;
            Physics2D.gravity = new Vector2(0f, -Balance.Gravity);

            SetIcon();
            MonetisationSetup.ApplyAdMobAppIds();
            EnsureAlwaysIncludedShader("ArrowDynamics/Additive");
            AssetDatabase.SaveAssets();
            if (verbose) Debug.Log("[Arrow Dynamics] Project configured.");
        }

        private static void EnsureScene()
        {
            if (File.Exists(ScenePath)) return;
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            // The game builds itself at runtime (see Game.Boot); the scene is an empty stage.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
        }

        private static void SetIcon()
        {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/ArrowDynamics/Resources/Art/UI/icon.png");
            if (icon == null) return;
            foreach (var target in new[] { NamedBuildTarget.Unknown, NamedBuildTarget.Android, NamedBuildTarget.iOS })
            {
                var sizes = PlayerSettings.GetIconSizes(target, IconKind.Any);
                if (sizes.Length == 0) sizes = new[] { 1024 };
                PlayerSettings.SetIcons(target, Enumerable.Repeat(icon, sizes.Length).ToArray(), IconKind.Any);
            }
        }

        private static void EnsureAlwaysIncludedShader(string name)
        {
            var shader = Shader.Find(name);
            if (shader == null) return;
            var settings = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.GraphicsSettings>("ProjectSettings/GraphicsSettings.asset");
            if (settings == null) return;
            var so = new SerializedObject(settings);
            var list = so.FindProperty("m_AlwaysIncludedShaders");
            for (int i = 0; i < list.arraySize; i++) if (list.GetArrayElementAtIndex(i).objectReferenceValue == shader) return;
            list.InsertArrayElementAtIndex(list.arraySize);
            list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = shader;
            so.ApplyModifiedProperties();
        }

        // ------------------------------------------------------------------ content
        [MenuItem("Arrow Dynamics/Validate All Missions", priority = 20)]
        public static void ValidateFromMenu()
        {
            string report = ValidateAll(out int errors, out int warnings);
            if (errors > 0) Debug.LogError(report); else Debug.Log(report);
            EditorUtility.DisplayDialog("Mission validation", errors == 0 ? "All " + EraCatalog.TotalMissions + " missions are valid (" + warnings + " warnings). See the Console for details." : errors + " errors found. See the Console.", "OK");
        }

        public static string ValidateAll(out int errors, out int warnings)
        {
            ContentRegistry.EnsureLoaded();
            errors = 0; warnings = 0;
            var sb = new StringBuilder("[Arrow Dynamics] Mission validation\n");
            foreach (var era in EraCatalog.All)
            {
                if (era.Missions.Length != 20) { errors++; sb.AppendLine(era.id + ": has " + era.Missions.Length + " missions, expected 20."); }
                foreach (var m in era.Missions)
                {
                    var r = LevelValidator.Validate(m, era);
                    errors += r.errors.Count; warnings += r.warnings.Count;
                    foreach (var e in r.errors) sb.AppendLine(m.id + " ERROR " + e);
                    foreach (var w in r.warnings) sb.AppendLine(m.id + " warn  " + w);
                }
            }
            sb.AppendLine(errors + " errors, " + warnings + " warnings.");
            return sb.ToString();
        }

        [MenuItem("Arrow Dynamics/Open Save Folder", priority = 40)]
        public static void OpenSaveFolder() => EditorUtility.RevealInFinder(Application.persistentDataPath);

        [MenuItem("Arrow Dynamics/Delete Save and Audio Cache", priority = 41)]
        public static void DeleteSave()
        {
            foreach (string f in new[] { "save.json", "save.bak", "save.tmp" })
            {
                string p = Path.Combine(Application.persistentDataPath, f);
                if (File.Exists(p)) File.Delete(p);
            }
            string cache = Path.Combine(Application.temporaryCachePath, "audio");
            if (Directory.Exists(cache)) Directory.Delete(cache, true);
            Debug.Log("[Arrow Dynamics] Save and audio cache deleted.");
        }
    }

    /// <summary>Refuses to build a player if any mission fails validation.</summary>
    public sealed class ContentGate : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            string text = ProjectSetup.ValidateAll(out int errors, out _);
            if (errors > 0) throw new BuildFailedException("Mission validation failed:\n" + text);
        }
    }

    /// <summary>Import rules for generated art, keyed by folder.</summary>
    public sealed class ArtImporter : AssetPostprocessor
    {
        private const string Root = "Assets/ArrowDynamics/Resources/Art/";

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Root)) return;
            var ti = (TextureImporter)assetImporter;
            string folder = assetPath.Substring(Root.Length).Split('/')[0];
            ti.textureType = TextureImporterType.Default;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.npotScale = TextureImporterNPOTScale.None;
            ti.sRGBTexture = true;
            ti.filterMode = FilterMode.Bilinear;
            ti.maxTextureSize = folder == "Backgrounds" || folder == "UI" ? 2048 : 1024;

            // Sprites that the runtime packs into per-era atlases must be readable; packing frees the copies.
            bool packed = folder == "Props" || folder == "Actors" || folder == "Decor" || folder == "Gear" || folder == "Wildlife" || (folder == "Fx" && !assetPath.EndsWith("/rope.png") && !assetPath.EndsWith("/chain.png"));
            ti.isReadable = packed;
            ti.textureCompression = packed ? TextureImporterCompression.Uncompressed : TextureImporterCompression.Compressed;
            ti.wrapMode = folder == "Tiles" || folder == "Backgrounds" || assetPath.EndsWith("/rope.png") || assetPath.EndsWith("/chain.png") || assetPath.EndsWith("_top.png") || assetPath.EndsWith("/laser.png") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;

            // Menu chrome is drawn with hairline edges and thin glyph strokes that 6x6 blocks smear. The
            // 9-slice frames (small, and stretched) and the arrow divider stay uncompressed, as does the app icon,
            // which player settings read; icons, the logo and the wax seal use the finer 4x4 blocks; painted art keeps 6x6.
            string file = Path.GetFileNameWithoutExtension(assetPath);
            bool raw = folder == "UI" && (Array.IndexOf(UiFrames, file) >= 0 || file == "icon" || file == "rule_arrow");
            bool fine = folder == "UI" && (file.StartsWith("icon_", StringComparison.Ordinal) || file == "logo" || file == "seal");
            if (raw) ti.textureCompression = TextureImporterCompression.Uncompressed;
            if (file == "icon" && folder == "UI") ti.maxTextureSize = 1024;
            if (!packed)
            {
                var format = fine ? TextureImporterFormat.ASTC_4x4 : TextureImporterFormat.ASTC_6x6;
                foreach (string platform in new[] { "Android", "iPhone" })
                {
                    var p = ti.GetPlatformTextureSettings(platform);
                    p.overridden = !raw; p.format = format; p.maxTextureSize = ti.maxTextureSize;
                    ti.SetPlatformTextureSettings(p);
                }
            }
        }

        /// <summary>The menu's 9-slice frames (tools/art/ui_frames.cjs).</summary>
        private static readonly string[] UiFrames =
            { "panel", "panel_dark", "button", "button_gold", "button_red", "button_dark", "chip", "bar_bg", "bar_fill", "tooltip", "keyline" };
    }

    /// <summary>Command-line builds for CI: -executeMethod ArrowDynamics.EditorTools.Builds.Android (or IOS).</summary>
    public static class Builds
    {
        public static void Android()
        {
            ProjectSetup.Configure(true);
            EditorUserBuildSettings.buildAppBundle = Environment.GetEnvironmentVariable("AAB") == "1";
            Run(BuildTarget.Android, "Builds/Android/ArrowDynamics" + (EditorUserBuildSettings.buildAppBundle ? ".aab" : ".apk"));
        }

        public static void IOS()
        {
            ProjectSetup.Configure(true);
            Run(BuildTarget.iOS, "Builds/iOS");
        }

        // The paid "Royal Edition": the whole game unlocked from the first launch (the Royal Warrant) and no
        // advert code, for a separate store listing. Most releases only need the free build with the in-app
        // Royal Warrant. See docs/MONETISATION.md.
        public const string RoyalBundleId = "com.arrowgance.arrowdynamics.royal";
        public const string RoyalDefine = "ARROW_PREMIUM_EDITION";

        [MenuItem("Arrow Dynamics/Build/Royal Edition (Android)", priority = 60)]
        public static void AndroidRoyal()
        {
            ProjectSetup.Configure(true);
            EditorUserBuildSettings.buildAppBundle = Environment.GetEnvironmentVariable("AAB") != "0";
            Royal(BuildTarget.Android, NamedBuildTarget.Android, "Builds/Android/ArrowDynamics-Royal" + (EditorUserBuildSettings.buildAppBundle ? ".aab" : ".apk"));
        }

        [MenuItem("Arrow Dynamics/Build/Royal Edition (iOS)", priority = 61)]
        public static void IOSRoyal()
        {
            ProjectSetup.Configure(true);
            Royal(BuildTarget.iOS, NamedBuildTarget.iOS, "Builds/iOS-Royal");
        }

        private static void Royal(BuildTarget target, NamedBuildTarget named, string path)
        {
            string id = PlayerSettings.GetApplicationIdentifier(named), name = PlayerSettings.productName;
            try
            {
                MonetisationSetup.PremiumEditionBuild = true;
                PlayerSettings.SetApplicationIdentifier(named, RoyalBundleId);
                PlayerSettings.productName = "Arrow Dynamics: Royal Edition";
                Run(target, path, new[] { RoyalDefine });
            }
            finally
            {
                MonetisationSetup.PremiumEditionBuild = false;
                PlayerSettings.SetApplicationIdentifier(named, id);
                PlayerSettings.productName = name;
            }
        }

        private static void Run(BuildTarget target, string path, string[] defines = null)
        {
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ProjectSetup.ScenePath },
                locationPathName = path,
                target = target,
                options = Environment.GetEnvironmentVariable("DEVELOPMENT") == "1" ? BuildOptions.Development : BuildOptions.None,
                extraScriptingDefines = defines,
            };
            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log("[Arrow Dynamics] Build " + report.summary.result + " → " + path + " (" + report.summary.totalSize / (1024 * 1024) + " MB)");
            if (Application.isBatchMode) EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
