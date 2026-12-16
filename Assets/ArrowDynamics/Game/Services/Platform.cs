using System;
using System.Collections;
using System.IO;
using ArrowDynamics.Core;
using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace ArrowDynamics.Game
{
    public enum Haptic { Light, Medium, Heavy, Success, Failure }

    /// <summary>
    /// Haptic feedback. Android drives the vibrator service directly for short, crisp pulses;
    /// iOS uses the Taptic Engine through a small native bridge (Plugins/iOS/ArrowNative.mm).
    /// </summary>
    public static class Haptics
    {
        public static bool Enabled = true;
        private static float _last;

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern void _ArrowHaptic(int style);
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
        private static AndroidJavaObject _vibrator;
        private static int _sdk = -1;
        private static bool _failed;
#endif

        public static void Play(Haptic h)
        {
            if (!Enabled) return;
            // Never buzz more than ~20 times a second; overlapping pulses feel like a fault.
            if (Time.unscaledTime - _last < 0.05f && h != Haptic.Heavy) return;
            _last = Time.unscaledTime;
#if UNITY_IOS && !UNITY_EDITOR
            try { _ArrowHaptic((int)h); } catch (Exception) { }
#elif UNITY_ANDROID && !UNITY_EDITOR
            int ms = h == Haptic.Light ? 12 : h == Haptic.Medium ? 22 : h == Haptic.Heavy ? 45 : h == Haptic.Success ? 30 : 60;
            int amp = h == Haptic.Light ? 60 : h == Haptic.Medium ? 130 : 255;
            AndroidVibrate(ms, amp);
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private static void AndroidVibrate(int ms, int amplitude)
        {
            if (_failed) return;
            try
            {
                if (_vibrator == null)
                {
                    using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                        _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                    using (var version = new AndroidJavaClass("android.os.Build$VERSION")) _sdk = version.GetStatic<int>("SDK_INT");
                }
                if (_vibrator == null) { _failed = true; return; }
                if (_sdk >= 26)
                {
                    using (var effectClass = new AndroidJavaClass("android.os.VibrationEffect"))
                    using (var effect = effectClass.CallStatic<AndroidJavaObject>("createOneShot", (long)ms, amplitude))
                        _vibrator.Call("vibrate", effect);
                }
                else _vibrator.Call("vibrate", (long)ms);
            }
            catch (Exception)
            {
                _failed = true;
            }
        }

        // Referencing Handheld.Vibrate makes the build add android.permission.VIBRATE to the manifest.
        internal static void LegacyVibrate() { Handheld.Vibrate(); }
#endif
    }

    // ---------------------------------------------------------------------------------------------
    //  Monetisation seams. The game only ever talks to these two interfaces. The default providers
    //  below simulate the flows so every screen can be exercised in the editor and in development
    //  builds; shipping builds plug in real SDK adapters via Game.Ads.Provider / Game.Store.Provider
    //  (see docs/MONETISATION.md). Without a real provider, release builds simply hide the offers.
    // ---------------------------------------------------------------------------------------------

    public interface IAdsProvider
    {
        bool RewardedReady { get; }
        bool InterstitialReady { get; }
        /// <summary>Shows a rewarded advert; the callback receives true only if the reward was earned.</summary>
        void ShowRewarded(string placement, Action<bool> done);
        void ShowInterstitial(string placement, Action done);
    }

    public interface IStoreProvider
    {
        bool Available { get; }
        /// <summary>Localised price string, or null to use the fallback in Balance.Products.</summary>
        string Price(string productId);
        void Purchase(string productId, Action<bool> done);
        /// <summary>Re-delivers owned non-consumables; the callback receives each restored product id.</summary>
        void Restore(Action<string> restored, Action<bool> finished);
    }

    public sealed class AdsService
    {
        public IAdsProvider Provider = new SimulatedAds();
        private bool _showing;

        public bool CanOfferRewarded => Provider != null && Provider.RewardedReady && !_showing;

        public void ShowRewarded(string placement, Action<bool> done)
        {
            if (!CanOfferRewarded) { done?.Invoke(false); return; }
            _showing = true;
            Game.Audio.SetPaused(true);
            Provider.ShowRewarded(placement, ok =>
            {
                _showing = false;
                Game.Audio.SetPaused(false);
                done?.Invoke(ok);
            });
        }

        /// <summary>Shows an interstitial if one is due and the player has not removed adverts.</summary>
        public void MaybeInterstitial(string placement, Action then)
        {
            var p = Game.Profile;
            if (_showing || Provider == null || !Provider.InterstitialReady || !p.ShouldShowInterstitial()) { then?.Invoke(); return; }
            _showing = true;
            Game.Audio.SetPaused(true);
            Provider.ShowInterstitial(placement, () =>
            {
                _showing = false;
                Game.Audio.SetPaused(false);
                p.InterstitialShown();
                then?.Invoke();
            });
        }
    }

    public sealed class StoreService
    {
        public IStoreProvider Provider = new SimulatedStore();

        public bool Available => Provider != null && Provider.Available;

        public string Price(string productId)
        {
            string p = Available ? Provider.Price(productId) : null;
            return !string.IsNullOrEmpty(p) ? p : (Balance.Product(productId)?.price ?? "");
        }

        public void Purchase(string productId, Action<bool> done)
        {
            if (!Available) { done?.Invoke(false); return; }
            Provider.Purchase(productId, ok =>
            {
                if (ok)
                {
                    Game.Profile.GrantProduct(productId);
                    Game.Save.Flush();
                }
                done?.Invoke(ok);
            });
        }

        public void Restore(Action<bool> finished)
        {
            if (!Available) { finished?.Invoke(false); return; }
            Provider.Restore(id => Game.Profile.GrantProduct(id), ok => { Game.Save.Flush(); finished?.Invoke(ok); });
        }
    }

    /// <summary>
    /// Stand-in advert provider. Active in the editor and development builds only, where it
    /// "plays" a two-second placeholder so reward flows can be tested end to end.
    /// </summary>
    public sealed class SimulatedAds : IAdsProvider
    {
        private static bool Enabled => Application.isEditor || Debug.isDebugBuild;
        public bool RewardedReady => Enabled;
        public bool InterstitialReady => Enabled;

        public void ShowRewarded(string placement, Action<bool> done)
        {
            Runner.Run(Fake("Rewarded advert placeholder (" + placement + ")", () => done?.Invoke(true)));
        }

        public void ShowInterstitial(string placement, Action done)
        {
            Runner.Run(Fake("Interstitial advert placeholder (" + placement + ")", done));
        }

        private static IEnumerator Fake(string label, Action done)
        {
            var veil = UiKit.Veil(label);
            yield return new WaitForSecondsRealtime(2f);
            if (veil != null) UnityEngine.Object.Destroy(veil);
            done?.Invoke();
        }
    }

    /// <summary>Stand-in store: purchases succeed instantly in the editor and development builds.</summary>
    public sealed class SimulatedStore : IStoreProvider
    {
        public bool Available => Application.isEditor || Debug.isDebugBuild;
        public string Price(string productId) => null;
        public void Purchase(string productId, Action<bool> done) => Runner.After(0.4f, () => done?.Invoke(true));
        public void Restore(Action<string> restored, Action<bool> finished) => Runner.After(0.4f, () => finished?.Invoke(true));
    }

    /// <summary>Hands a file to the operating system's share sheet.</summary>
    public static class ShareService
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern void _ArrowShare(string path, string text);
#endif

        /// <summary>
        /// Shares an image file. Returns false if no share sheet could be shown; the file is still
        /// on disk at <paramref name="path"/> in that case.
        /// </summary>
        public static bool ShareImage(string path, string mime, string text)
        {
            if (!File.Exists(path)) return false;
#if UNITY_IOS && !UNITY_EDITOR
            try { _ArrowShare(path, text); return true; } catch (Exception e) { Debug.LogWarning("[Share] " + e.Message); return false; }
#elif UNITY_ANDROID && !UNITY_EDITOR
            return AndroidShare(path, mime, text);
#else
            Debug.Log("[Share] " + text + " -> " + path);
            return false;
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        /// <summary>
        /// Publishes the file to the device's shared Pictures collection through MediaStore (which
        /// needs no storage permission on Android 10+ and no FileProvider), then opens the chooser
        /// with the resulting content URI.
        /// </summary>
        private static bool AndroidShare(string path, string mime, string text)
        {
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var resolver = activity.Call<AndroidJavaObject>("getContentResolver"))
                using (var values = new AndroidJavaObject("android.content.ContentValues"))
                using (var media = new AndroidJavaClass("android.provider.MediaStore$Images$Media"))
                using (var collection = media.GetStatic<AndroidJavaObject>("EXTERNAL_CONTENT_URI"))
                {
                    values.Call("put", "_display_name", Path.GetFileName(path));
                    values.Call("put", "mime_type", mime);
                    using (var uri = resolver.Call<AndroidJavaObject>("insert", collection, values))
                    {
                        if (uri == null) return false;
                        using (var stream = resolver.Call<AndroidJavaObject>("openOutputStream", uri))
                        {
                            byte[] bytes = File.ReadAllBytes(path);
                            stream.Call("write", (object)ToSigned(bytes));
                            stream.Call("flush");
                            stream.Call("close");
                        }
                        using (var intent = new AndroidJavaObject("android.content.Intent", "android.intent.action.SEND"))
                        {
                            intent.Call<AndroidJavaObject>("setType", mime);
                            intent.Call<AndroidJavaObject>("putExtra", "android.intent.extra.STREAM", uri);
                            intent.Call<AndroidJavaObject>("putExtra", "android.intent.extra.TEXT", text);
                            intent.Call<AndroidJavaObject>("addFlags", 1); // FLAG_GRANT_READ_URI_PERMISSION
                            using (var intentClass = new AndroidJavaClass("android.content.Intent"))
                            using (var chooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intent, "Share replay"))
                                activity.Call("startActivity", chooser);
                        }
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Share] Android share failed: " + e.Message);
                return false;
            }
        }

        private static sbyte[] ToSigned(byte[] bytes)
        {
            var s = new sbyte[bytes.Length];
            Buffer.BlockCopy(bytes, 0, s, 0, bytes.Length);
            return s;
        }
#endif
    }
}
