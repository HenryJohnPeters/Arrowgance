using System;
using System.Collections;
using System.Collections.Concurrent;
using ArrowDynamics.Core;
using ArrowDynamics.Game;
using UnityEngine;

namespace ArrowDynamics.Platform
{
    /// <summary>
    /// Connects the real store and advert SDKs when their packages are installed (Packages/manifest.json):
    /// Unity IAP defines ARROW_UNITY_IAP and the Google Mobile Ads plugin defines ARROW_ADMOB, through the
    /// versionDefines in ArrowDynamics.Monetisation.asmdef. Without them nothing here runs and the game keeps
    /// its simulated providers (Editor and development builds) or hides every offer (release builds).
    /// </summary>
    public sealed class MonetisationBootstrap : MonoBehaviour
    {
        static readonly ConcurrentQueue<Action> queue = new ConcurrentQueue<Action>();
        static MonetisationBootstrap instance;

        /// <summary>SDK callbacks can arrive on background threads; the game is only touched from here.</summary>
        public static void Main(Action action) { if (action != null) queue.Enqueue(action); }

        public static MonoBehaviour Host => instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
#if ARROW_UNITY_IAP || ARROW_ADMOB
            var go = new GameObject("Monetisation");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<MonetisationBootstrap>();
#endif
        }

        private void Update()
        {
            while (queue.TryDequeue(out Action a))
            {
                try { a(); } catch (Exception e) { Debug.LogException(e); }
            }
        }

        private IEnumerator Start()
        {
            // Game boots at the same moment; wait for its services instead of relying on call order.
            while (Game.Game.Store == null || Game.Game.Ads == null || Game.Game.Save == null) yield return null;

#if ARROW_UNITY_IAP
            var store = new UnityIapStore();
            Game.Game.Store.Provider = store;
            Game.Game.Store.NotifyChanged();
            store.Connect();
#endif

#if ARROW_ADMOB && !ARROW_PREMIUM_EDITION
            // Players who paid to remove adverts never see a consent form or load the advert SDK.
            if (!Profile.PremiumEdition && !Game.Game.Profile.AdsRemoved)
            {
                if (!Application.isEditor && !Debug.isDebugBuild && AdConfig.UsesSampleIds)
                    Debug.LogError("[Ads] This release build still uses Google's sample AdMob ids (AdConfig.cs). Adverts will not earn anything.");
                var ads = new AdMobAds(this);
                Game.Game.Ads.Provider = ads;
                Game.Game.Ads.ShowPrivacyOptions = ads.ShowPrivacyOptions;
                Game.Game.Ads.PrivacyOptionsRequired = AdMobAds.PrivacyOptionsRequired;
                ads.Start();
            }
#endif
        }
    }
}
