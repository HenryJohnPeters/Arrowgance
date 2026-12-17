using System;

namespace ArrowDynamics.Core
{
    /// <summary>Per-frame player intent while an arrow is in the air.</summary>
    public struct FlightInput
    {
        /// <summary>The player is holding the screen.</summary>
        public bool hold;
        /// <summary>Drag offset from where the hold began, normalised so length 1 = full deflection.</summary>
        public V2 steer;
    }

    /// <summary>
    /// The arrow flight model: launch, gravity, drag, focus (slow motion) and steering.
    /// Deliberately free of engine types so the feel of the game can be unit tested and tuned
    /// headlessly. Collision is handled by the caller, which sweeps between successive positions.
    ///
    /// Steering model: while focusing, the drag direction is the heading the player wants. The
    /// arrow turns towards it at <see cref="ArrowStats.turnRate"/> degrees per REAL second, so
    /// slow motion buys both thinking time and much tighter turns per metre flown. Turning bleeds
    /// a little speed, climbing trades speed for height through gravity, and diving wins it back.
    /// </summary>
    public sealed class ArrowFlight
    {
        public V2 pos;
        public V2 vel;
        public ArrowStats stats;

        /// <summary>Seconds of focus remaining.</summary>
        public float focus;
        /// <summary>True after focus has been run dry, until it recovers to the re-arm threshold.</summary>
        public bool focusLocked;
        /// <summary>True on any step where slow motion is actually engaged.</summary>
        public bool focusing;

        /// <summary>Environment modifiers, refreshed by the caller from zones each step.</summary>
        public float gravityScale = 1f;
        public float dragScale = 1f;
        public V2 windAccel;
        /// <summary>Mission-wide multiplier on focus regeneration (daily challenge modifiers).</summary>
        public float regenScale = 1f;

        public float flightTime;
        public float distance;
        public float focusUsed;
        public int ricochets;
        public bool alive;

        public float Speed => vel.Length;
        public float HeadingDeg => vel.AngleDeg;
        public float Focus01 => stats.focusCapacity > 0f ? MathX.Clamp01(focus / stats.focusCapacity) : 0f;

        /// <summary>Launch speed for a draw fraction in 0..1.</summary>
        public static float LaunchSpeed(float draw01, float maxSpeed)
        {
            // Ease-out: most of the power arrives in the first two thirds of the draw.
            float t = MathX.Clamp01(draw01);
            t = 1f - (1f - t) * (1f - t);
            return MathX.Lerp(Balance.MinLaunchSpeed, maxSpeed, t);
        }

        public void Launch(V2 origin, V2 direction, float speed, ArrowStats arrowStats, float startFocus01 = 1f)
        {
            stats = arrowStats;
            pos = origin;
            vel = direction.Normalized * speed;
            focus = stats.focusCapacity * MathX.Clamp01(startFocus01);
            focusLocked = false;
            focusing = false;
            flightTime = 0f;
            distance = 0f;
            focusUsed = 0f;
            ricochets = 0;
            gravityScale = 1f;
            dragScale = 1f;
            windAccel = V2.Zero;
            alive = true;
        }

        /// <summary>
        /// Advances the arrow. <paramref name="dt"/> is scaled game time; <paramref name="realDt"/>
        /// is wall-clock time, which is what focus drains in and what steering responds to.
        /// </summary>
        public void Step(float dt, float realDt, FlightInput input)
        {
            if (!alive) return;

            UpdateFocus(dt, realDt, input.hold);

            float speed = vel.Length;

            if (focusing && speed > 0.01f)
            {
                float mag = input.steer.Length;
                if (mag > Balance.SteerDeadZone)
                {
                    float authority = MathX.InverseLerp(Balance.StallSpeed * 0.5f, Balance.StallSpeed, speed);
                    // Ease-out: most of the turn rate arrives early in the drag.
                    float deflection = MathX.Clamp01((mag - Balance.SteerDeadZone) / (Balance.SteerFullDeflection - Balance.SteerDeadZone));
                    deflection = 1f - (1f - deflection) * (1f - deflection);
                    float want = input.steer.AngleDeg;
                    float have = vel.AngleDeg;
                    float delta = MathX.DeltaAngle(have, want);
                    float maxTurn = stats.turnRate * authority * deflection * realDt;
                    float turn = MathX.Clamp(delta, -maxTurn, maxTurn);
                    if (Math.Abs(turn) > 1e-4f)
                    {
                        float bleed = 1f - Balance.TurnBleed * Math.Abs(turn) * MathX.Deg2Rad;
                        vel = vel.Rotated(turn) * MathX.Max(0.5f, bleed);
                    }
                }
            }

            // Gravity, wind and quadratic drag.
            vel.y -= Balance.Gravity * gravityScale * dt;
            vel += windAccel * dt;
            speed = vel.Length;
            if (speed > 0.01f)
            {
                float decel = Balance.Drag * dragScale * speed * speed * dt;
                float newSpeed = MathX.Max(0f, speed - decel);
                if (newSpeed > Balance.MaxSpeed) newSpeed = Balance.MaxSpeed;
                vel = vel * (newSpeed / speed);
                speed = newSpeed;
            }

            pos += vel * dt;
            distance += speed * dt;
            flightTime += dt;
            if (flightTime >= Balance.MaxFlightTime) alive = false;
        }

        private void UpdateFocus(float dt, float realDt, bool hold)
        {
            bool want = hold && !focusLocked && focus > 0f;
            if (want)
            {
                focus -= realDt;
                focusUsed += realDt;
                if (focus <= 0f)
                {
                    focus = 0f;
                    focusLocked = true;
                    want = false;
                }
            }
            else if (!hold || focusLocked)
            {
                focus = MathX.Min(stats.focusCapacity, focus + stats.focusRegen * regenScale * dt);
                if (focusLocked && focus >= stats.focusCapacity * Balance.FocusRearm) focusLocked = false;
            }
            focusing = want;
        }

        public void AddFocus(float fraction)
        {
            focus = MathX.Min(stats.focusCapacity, focus + stats.focusCapacity * fraction);
            if (focus >= stats.focusCapacity * Balance.FocusRearm) focusLocked = false;
        }

        public void Boost(float extraSpeed)
        {
            float s = vel.Length;
            if (s > 0.01f) vel = vel * (MathX.Min(Balance.MaxSpeed, s + extraSpeed) / s);
        }

        /// <summary>
        /// Fills <paramref name="buffer"/> with the unsteered ballistic path from a launch state.
        /// Used for the aiming guide. Returns the number of points written.
        /// </summary>
        public static int Predict(V2 origin, V2 velocity, V2 wind, float step, V2[] buffer)
        {
            V2 p = origin, v = velocity;
            int n = 0;
            for (; n < buffer.Length; n++)
            {
                buffer[n] = p;
                v.y -= Balance.Gravity * step;
                v += wind * step;
                float s = v.Length;
                if (s > 0.01f)
                {
                    float ns = MathX.Max(0f, s - Balance.Drag * s * s * step);
                    v = v * (ns / s);
                }
                p += v * step;
            }
            return n;
        }
    }
}
