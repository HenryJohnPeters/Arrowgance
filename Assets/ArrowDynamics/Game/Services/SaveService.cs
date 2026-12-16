using System;
using System.IO;
using System.Text;
using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    /// <summary>
    /// Local, offline persistence. Writes are atomic (temp file, then replace), carry a checksum,
    /// and keep the previous good file as a backup, so a crash or a full disk mid-write never costs
    /// the player their progress: on load the newest file that passes its checksum wins.
    /// </summary>
    public sealed class SaveService
    {
        [Serializable]
        private sealed class Envelope
        {
            public string checksum;
            public string payload;
        }

        private const string FileName = "save.json";
        private const string BackupName = "save.bak";
        private const string TempName = "save.tmp";

        private readonly string _dir;
        private bool _dirty;
        private float _dirtySince;

        public Profile Profile { get; private set; }
        /// <summary>True when a save existed but neither file could be read (shown once to the player).</summary>
        public bool RecoveredFromCorruption { get; private set; }

        public SaveService(string directory = null)
        {
            _dir = directory ?? Application.persistentDataPath;
        }

        private string PathOf(string name) => System.IO.Path.Combine(_dir, name);

        public Profile Load()
        {
            SaveData data = TryRead(PathOf(FileName));
            bool mainExisted = File.Exists(PathOf(FileName));
            if (data == null)
            {
                data = TryRead(PathOf(BackupName));
                if (data == null && (mainExisted || File.Exists(PathOf(BackupName)))) RecoveredFromCorruption = true;
            }
            Profile = new Profile(data);
            Profile.Changed += MarkDirty;
            return Profile;
        }

        private static SaveData TryRead(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                string text = File.ReadAllText(path, Encoding.UTF8);
                var env = JsonUtility.FromJson<Envelope>(text);
                if (env == null || string.IsNullOrEmpty(env.payload)) return null;
                if (env.checksum != Checksum(env.payload)) return null;
                return JsonUtility.FromJson<SaveData>(env.payload);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Save] Could not read " + path + ": " + e.Message);
                return null;
            }
        }

        /// <summary>FNV-1a over the payload: catches truncation and bit rot, not tampering.</summary>
        public static string Checksum(string payload)
        {
            unchecked
            {
                ulong h = 14695981039346656037UL;
                for (int i = 0; i < payload.Length; i++) { h ^= payload[i]; h *= 1099511628211UL; }
                return h.ToString("x16");
            }
        }

        public void MarkDirty()
        {
            if (!_dirty) _dirtySince = Time.unscaledTime;
            _dirty = true;
        }

        /// <summary>Called every frame: flushes a couple of seconds after the last change.</summary>
        public void Tick()
        {
            if (_dirty && Time.unscaledTime - _dirtySince > 2f) Flush();
        }

        /// <summary>Writes immediately. Call on pause, quit and after anything the player paid for.</summary>
        public bool Flush()
        {
            if (Profile == null) return false;
            _dirty = false;
            try
            {
                Profile.data.lastSavedTicks = DateTime.UtcNow.Ticks;
                string payload = JsonUtility.ToJson(Profile.data);
                string text = JsonUtility.ToJson(new Envelope { payload = payload, checksum = Checksum(payload) });
                string main = PathOf(FileName), tmp = PathOf(TempName), bak = PathOf(BackupName);
                Directory.CreateDirectory(_dir);
                File.WriteAllText(tmp, text, Encoding.UTF8);
                if (File.Exists(main))
                {
                    // Keep the last good file as the backup, then swap the new one in.
                    if (File.Exists(bak)) File.Delete(bak);
                    File.Move(main, bak);
                }
                File.Move(tmp, main);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError("[Save] Write failed: " + e.Message);
                _dirty = true;
                _dirtySince = Time.unscaledTime + 8f; // back off before retrying
                return false;
            }
        }

        public void Wipe()
        {
            try
            {
                foreach (string n in new[] { FileName, BackupName, TempName })
                    if (File.Exists(PathOf(n))) File.Delete(PathOf(n));
            }
            catch (Exception e) { Debug.LogWarning("[Save] Wipe failed: " + e.Message); }
            var old = Profile;
            if (old != null) old.Changed -= MarkDirty;
            Profile = new Profile(null);
            // Erasing progress never erases what was paid for. The warrant is carried over as already
            // granted, so wiping cannot be used to collect the welcome purse twice.
            if (old != null && (old.data.premium || Profile.PremiumEdition)) { Profile.data.premium = true; Profile.GrantProduct(Balance.ProductPremium); }
            if (old != null && old.data.removeAds) Profile.data.removeAds = true;
            if (old != null && old.OwnsProduct(Balance.ProductWardrobe)) Profile.GrantProduct(Balance.ProductWardrobe);
            if (old != null && old.OwnsProduct(Balance.ProductWarranty)) Profile.GrantProduct(Balance.ProductWarranty);
            Profile.Changed += MarkDirty;
            Flush();
        }
    }
}
