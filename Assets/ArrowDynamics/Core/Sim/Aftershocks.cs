using System;
using System.Collections.Generic;

namespace ArrowDynamics.Core
{
    /// <summary>
    /// Recent things the player broke, blew up or cut loose. A death soon after and close by, that
    /// nothing else claims, was that shot's doing: the guard who walked into the gap where the
    /// bridge was, the rider thrown when the car beside him went up.
    /// </summary>
    public sealed class Aftershocks
    {
        public const float Window = 6f;
        public const float Reach = 5f;

        private struct Shock { public V2 pos; public float radius; public Cause cause; public float time; }
        private readonly List<Shock> _recent = new List<Shock>();

        public void Note(V2 pos, float radius, Cause cause, float time)
        {
            if (!cause.IsPlayer) return;
            _recent.RemoveAll(s => time - s.time > Window);
            if (_recent.Count >= 64) _recent.RemoveAt(0);
            _recent.Add(new Shock { pos = pos, radius = Math.Max(radius, 0f) + Reach, cause = cause, time = time });
        }

        /// <summary>The cause of the most interesting recent shock within reach of <paramref name="pos"/>, if any.</summary>
        public Cause Near(V2 pos, float time)
        {
            Cause best = Cause.None;
            foreach (var s in _recent)
            {
                if (time - s.time > Window || time < s.time) continue;
                if ((s.pos - pos).Length > s.radius) continue;
                best = Cause.Prefer(best, s.cause.Next());
            }
            return best;
        }

        public void Clear() => _recent.Clear();
    }
}
