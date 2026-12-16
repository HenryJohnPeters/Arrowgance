using System;

namespace ArrowDynamics.Core
{
    /// <summary>
    /// Speed profile for kinematic movers (trains, chariots, lifts). They ease away from a stop and
    /// brake into the next one, so loose cargo rides along on friction instead of being left behind
    /// (or thrown forward) by an instant change of speed.
    /// </summary>
    public static class MoverMotion
    {
        /// <summary>
        /// Acceleration in m/s². A vehicle carrying loose cargo eases in at 2.5, gentle enough for
        /// friction to hold a keg on a flatcar or a glass pod on an aircar; an empty one (a chariot,
        /// whose riders stand fixed to it) reaches its top speed in about 1.5 s.
        /// </summary>
        public static float Accel(float topSpeed, bool cargo) => cargo ? 2.5f : Math.Max(2.5f, topSpeed / 1.5f);

        /// <summary>True if the mover comes to rest on reaching path point <paramref name="target"/>.</summary>
        public static bool StopsAt(MoverDef d, int target, int dir)
        {
            if (d.dwell > 0f) return true;
            int n = d.path.Length;
            switch (d.mode)
            {
                case LoopMode.Loop: return false;
                case LoopMode.Once: return target >= n - 1;
                default: return target + dir >= n || target + dir < 0;
            }
        }

        /// <summary>
        /// The speed for the next step, given the current speed and the distance to the next stop
        /// (float.MaxValue if the mover is not about to stop).
        /// </summary>
        public static float NextSpeed(float speed, float topSpeed, float distToStop, float dt, bool cargo)
        {
            float a = Accel(topSpeed, cargo);
            float cap = topSpeed;
            // Arrive at a crawl of one step's acceleration so the stop is always reached.
            if (distToStop < float.MaxValue) cap = Math.Min(cap, (float)Math.Sqrt(2f * a * distToStop) + a * dt);
            return speed < cap ? Math.Min(cap, speed + a * dt) : Math.Max(cap, speed - a * dt * 2f);
        }
    }
}
