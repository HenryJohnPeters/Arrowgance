using System;
using System.Collections.Generic;

namespace ArrowDynamics.Core
{
    /// <summary>
    /// One chapter of the campaign. Eras are registered at start-up (see Content/ContentRegistry);
    /// adding a seventh era is a matter of registering another EraDef with a higher order, its
    /// catalogue entries and its art. Nothing else in the game enumerates eras by hand.
    /// </summary>
    public sealed class EraDef
    {
        public string id;
        public int order;
        public string name;
        /// <summary>Roughly when, as the mercenary would put it.</summary>
        public string period;
        public string tagline;
        /// <summary>Who hands out the contracts here.</summary>
        public string client;
        public string clientTitle;
        public List<LineDef> arrival = new List<LineDef>();
        public List<LineDef> departure = new List<LineDef>();

        // Visual identity (hex RRGGBB). The sky is a three-stop gradient; the rest tint terrain and UI.
        public string skyTop = "3B6FB6";
        public string skyMid = "8FC1E8";
        public string skyLow = "F6E3B4";
        public string haze = "DCE8F0";
        public string accent = "E0B040";
        public string ground = "6B5A3A";
        public string groundTop = "5E8C3A";
        public string rock = "7A7468";

        public Mat terrain = Mat.Dirt;
        public string[] wildlife = new string[0];
        /// <summary>Bow awarded for defeating this era's boss.</summary>
        public string rewardBow;
        /// <summary>Mission index → unlock id granted on first completion (arrow types, outfits).</summary>
        public Dictionary<int, string> rewards = new Dictionary<int, string>();

        /// <summary>Lazily builds the era's missions. Supplied by the content assembly.</summary>
        public Func<MissionDef[]> build;

        private MissionDef[] _missions;

        public MissionDef[] Missions
        {
            get
            {
                if (_missions == null)
                {
                    _missions = build != null ? build() : new MissionDef[0];
                    for (int i = 0; i < _missions.Length; i++)
                    {
                        _missions[i].eraId = id;
                        _missions[i].index = i + 1;
                        _missions[i].id = id + "_" + (i + 1).ToString("00");
                    }
                }
                return _missions;
            }
        }
    }

    public static class EraCatalog
    {
        private static readonly List<EraDef> Eras = new List<EraDef>();

        public static IReadOnlyList<EraDef> All => Eras;

        public static void Register(EraDef era)
        {
            for (int i = 0; i < Eras.Count; i++)
                if (Eras[i].id == era.id) { Eras[i] = era; Sort(); return; }
            Eras.Add(era);
            Sort();
        }

        private static void Sort() => Eras.Sort((a, b) => a.order.CompareTo(b.order));

        public static EraDef Get(string id)
        {
            for (int i = 0; i < Eras.Count; i++) if (Eras[i].id == id) return Eras[i];
            return null;
        }

        public static int IndexOf(string id)
        {
            for (int i = 0; i < Eras.Count; i++) if (Eras[i].id == id) return i;
            return -1;
        }

        /// <summary>The era after <paramref name="id"/>, or null if it is the last one.</summary>
        public static EraDef Next(string id)
        {
            int i = IndexOf(id);
            return i >= 0 && i + 1 < Eras.Count ? Eras[i + 1] : null;
        }

        public static MissionDef FindMission(string missionId)
        {
            if (string.IsNullOrEmpty(missionId)) return null;
            int cut = missionId.LastIndexOf('_');
            if (cut <= 0) return null;
            var era = Get(missionId.Substring(0, cut));
            if (era == null) return null;
            if (!int.TryParse(missionId.Substring(cut + 1), out int index)) return null;
            var ms = era.Missions;
            return index >= 1 && index <= ms.Length ? ms[index - 1] : null;
        }

        /// <summary>The mission that follows, crossing into the next era after a boss; null at the very end.</summary>
        public static MissionDef NextMission(MissionDef m)
        {
            var era = Get(m.eraId);
            if (era == null) return null;
            if (m.index < era.Missions.Length) return era.Missions[m.index];
            var next = Next(m.eraId);
            return next != null && next.Missions.Length > 0 ? next.Missions[0] : null;
        }

        public static int TotalMissions
        {
            get
            {
                int n = 0;
                for (int i = 0; i < Eras.Count; i++) n += Eras[i].Missions.Length;
                return n;
            }
        }
    }
}
