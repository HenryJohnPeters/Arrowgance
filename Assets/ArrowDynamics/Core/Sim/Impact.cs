using System;

namespace ArrowDynamics.Core
{
    public enum ImpactKind
    {
        /// <summary>Arrow embeds and the shot ends.</summary>
        Stick,
        /// <summary>Arrow passes through, slower.</summary>
        Pierce,
        /// <summary>Arrow glances off and keeps flying.</summary>
        Ricochet,
        /// <summary>Target breaks, arrow continues almost unimpeded.</summary>
        Shatter,
        /// <summary>Arrow bounces off dead and the shot ends without embedding.</summary>
        Deflect,
    }

    public struct ImpactOutcome
    {
        public ImpactKind kind;
        /// <summary>Multiplier applied to arrow speed when it continues.</summary>
        public float speedFactor;
        /// <summary>Damage dealt to the thing struck.</summary>
        public float damage;
    }

    public enum BodyPart { Torso, Head, Limb }

    /// <summary>
    /// What happens when an arrow meets a surface. One pure function so penetration, ricochets and
    /// armour can be reasoned about (and tested) in one place.
    /// </summary>
    public static class Impact
    {
        /// <summary>Largest grazing angle (degrees from the surface) at which a material deflects an arrow.</summary>
        public static float RicochetAngle(Mat m)
        {
            switch (m)
            {
                case Mat.Crystal: return 90f;
                case Mat.Metal: return 46f;
                case Mat.Stone: return 36f;
                case Mat.Ice: return 30f;
                case Mat.Bone: return 22f;
                case Mat.Wood: return 11f;
                case Mat.Dirt: return 5f;
                default: return 0f;
            }
        }

        public static float Restitution(Mat m)
        {
            switch (m)
            {
                case Mat.Crystal: return 0.97f;
                case Mat.Metal: return 0.84f;
                case Mat.Stone: return 0.76f;
                case Mat.Ice: return 0.8f;
                case Mat.Bone: return 0.66f;
                case Mat.Wood: return 0.58f;
                default: return 0.4f;
            }
        }

        /// <summary>Penetration energy needed per metre of material.</summary>
        public static float Resistance(Mat m)
        {
            switch (m)
            {
                case Mat.Cloth: return 0.25f;
                case Mat.Flesh: return 0.9f;
                case Mat.Glass: return 0.05f;
                case Mat.Ice: return 1.0f;
                case Mat.Bone: return 1.3f;
                case Mat.Wood: return 1.5f;
                case Mat.Metal: return 3.2f;
                case Mat.Stone: return 5.0f;
                case Mat.Crystal: return 99f;
                default: return 99f; // dirt: nothing goes through the planet
            }
        }

        public static float Density(Mat m)
        {
            switch (m)
            {
                case Mat.Cloth: return 0.5f;
                case Mat.Flesh: return 1.0f;
                case Mat.Glass: return 1.2f;
                case Mat.Ice: return 1.0f;
                case Mat.Bone: return 1.1f;
                case Mat.Wood: return 0.8f;
                case Mat.Metal: return 3.5f;
                case Mat.Stone: return 2.6f;
                case Mat.Crystal: return 2.4f;
                default: return 2f;
            }
        }

        public static float TypePenetration(ArrowType t)
        {
            switch (t)
            {
                case ArrowType.Pierce: return 2.4f;
                case ArrowType.Split: return 0.8f;
                case ArrowType.Explosive: return 0.5f;
                default: return 1f;
            }
        }

        public static float TypeDamage(ArrowType t)
        {
            switch (t)
            {
                case ArrowType.Pierce: return 1.25f;
                case ArrowType.Split: return 0.85f;
                default: return 1f;
            }
        }

        /// <summary>Kinetic "budget" an arrow has for punching through things.</summary>
        public static float Energy(float speed, float penetration, ArrowType type)
            => penetration * TypePenetration(type) * (speed / 30f);

        public static float BaseDamage(float speed, ArrowType type)
            => 14f * MathX.Clamp(speed / 28f, 0.5f, 1.7f) * TypeDamage(type);

        /// <summary>
        /// Resolves an arrow striking a prop or terrain.
        /// </summary>
        /// <param name="grazeDeg">Angle between the arrow's path and the surface: 0 skims, 90 is square on.</param>
        /// <param name="thickness">Metres of material along the arrow's path.</param>
        /// <param name="fragile">Piece shatters on any hit.</param>
        /// <param name="solidWorld">Terrain or an indestructible static: cannot be passed through.</param>
        public static ImpactOutcome OnSurface(Mat mat, float speed, float grazeDeg, float thickness, ArrowType type, float penetration, bool fragile, bool solidWorld)
        {
            var o = new ImpactOutcome { damage = BaseDamage(speed, type), speedFactor = 0f };

            if (fragile || mat == Mat.Glass)
            {
                o.kind = ImpactKind.Shatter;
                o.speedFactor = 0.93f;
                return o;
            }

            if (type == ArrowType.Explosive)
            {
                o.kind = ImpactKind.Stick; // caller detonates
                return o;
            }

            float ricochetAngle = RicochetAngle(mat);
            if (type == ArrowType.Pierce) ricochetAngle *= 0.5f;
            if (mat == Mat.Crystal) ricochetAngle = 90f;
            if (grazeDeg <= ricochetAngle && speed > 8f)
            {
                o.kind = ImpactKind.Ricochet;
                // Shallow glances keep more speed than steep ones.
                float steep = ricochetAngle > 0f ? grazeDeg / ricochetAngle : 1f;
                o.speedFactor = Restitution(mat) * MathX.Lerp(1f, 0.82f, steep);
                o.damage *= 0.25f;
                return o;
            }

            if (!solidWorld)
            {
                float cost = Resistance(mat) * MathX.Max(0.1f, thickness);
                float energy = Energy(speed, penetration, type);
                if (energy > cost)
                {
                    o.kind = ImpactKind.Pierce;
                    o.speedFactor = MathX.Clamp(MathX.Sqrt(1f - cost / energy), 0.3f, 0.95f);
                    return o;
                }
            }

            bool hard = mat == Mat.Stone || mat == Mat.Metal || mat == Mat.Crystal;
            o.kind = hard && speed < 16f ? ImpactKind.Deflect : ImpactKind.Stick;
            return o;
        }

        /// <summary>
        /// Resolves an arrow striking a character.
        /// </summary>
        /// <param name="armoured">The struck part is plated (helmet on the head, cuirass on the torso).</param>
        /// <param name="machine">Robots: metal throughout, no soft parts.</param>
        public static ImpactOutcome OnActor(BodyPart part, bool armoured, bool machine, float speed, float grazeDeg, ArrowType type, float penetration)
        {
            var o = new ImpactOutcome { speedFactor = 0f };
            float dmg = BaseDamage(speed, type);
            float partMul = part == BodyPart.Head ? 3f : (part == BodyPart.Limb ? 0.8f : 1f);
            float energy = Energy(speed, penetration, type);

            if (type == ArrowType.Explosive)
            {
                o.kind = ImpactKind.Stick;
                o.damage = dmg * partMul;
                return o;
            }

            float cost = machine ? 1.5f : Resistance(Mat.Flesh) * (part == BodyPart.Limb ? 0.6f : 1f);

            if (armoured)
            {
                // Above a full-draw base arrow (energy ≈ 1.13), so plate holds until the player has
                // bought better arrowheads or brings a pilum.
                const float plate = 1.25f;
                if (energy <= plate)
                {
                    // Plate holds: glance off if shallow, otherwise clang and drop.
                    bool glance = grazeDeg <= RicochetAngle(Mat.Metal) && speed > 8f;
                    o.kind = glance ? ImpactKind.Ricochet : ImpactKind.Deflect;
                    o.speedFactor = glance ? Restitution(Mat.Metal) * 0.9f : 0f;
                    o.damage = dmg * 0.15f; // a dent and a fright
                    return o;
                }
                energy -= plate;
                dmg *= 0.85f;
            }

            o.damage = dmg * partMul;
            if (energy > cost)
            {
                o.kind = ImpactKind.Pierce;
                o.speedFactor = MathX.Clamp(MathX.Sqrt(1f - cost / MathX.Max(energy, 0.001f)), 0.3f, 0.92f);
            }
            else
            {
                o.kind = ImpactKind.Stick;
            }
            return o;
        }

        /// <summary>Damage a falling or flying body does when it lands on something.</summary>
        /// <summary>
        /// Impulse a blast or a falling weight needs to knock an actor off its feet. Big animals
        /// stand their ground: a mammoth shrugs off what flattens a man.
        /// </summary>
        public static float KnockdownImpulse(float scale) => 7f * Math.Max(1f, scale);

        /// <summary>
        /// Whether something tumbling underfoot is big enough to upend an actor. Anything will do for
        /// a man; a mammoth lets a pebble roll between its legs.
        /// </summary>
        public static bool Upends(float groundMass, float scale) => scale < 1.5f || groundMass > 4f * scale * scale;

        public static float CrushDamage(float relativeSpeed, float mass, bool heavy)
        {
            if (relativeSpeed < 2.5f) return 0f;
            float d = (relativeSpeed - 2f) * (float)Math.Sqrt(Math.Max(0.1f, mass)) * 1.6f;
            return heavy ? d * 1.8f : d;
        }

        /// <summary>Blast damage at a distance from the centre.</summary>
        public static float BlastDamage(float distance, float radius, float power = 60f)
        {
            if (distance >= radius) return 0f;
            float t = 1f - distance / radius;
            return power * t * (0.4f + 0.6f * t);
        }

        /// <summary>Speed (m/s) above which landing hurts, and damage per m/s beyond it.</summary>
        public const float FallSafeSpeed = 9f;
        public const float FallDamagePerSpeed = 4f;
    }
}
