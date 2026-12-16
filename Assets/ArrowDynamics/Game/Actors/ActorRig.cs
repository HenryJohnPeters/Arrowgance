using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    public enum Pose { Idle, Walk, Run, Sit, Sleep, Busy, Sentry, Panic, Cower, Cheer, Aim }

    /// <summary>Marks a hit volume on a living actor so an arrow knows what it struck.</summary>
    public sealed class ActorPart : MonoBehaviour
    {
        public Actor actor;
        public BodyPart part;
        public bool shield;
    }

    /// <summary>
    /// A character assembled from a sprite sheet with the fixed layout in docs/ART_PIPELINE.md and
    /// animated procedurally: no animation clips, just a handful of joint angles driven by sine
    /// waves, which also makes the hand-over to ragdoll physics seamless (the limbs are already
    /// separate objects pivoted on their joints).
    /// </summary>
    public sealed class ActorRig
    {
        public sealed class Bone
        {
            public Transform t;
            public SpriteRenderer sr;
            public Transform parent;
            public Vector3 bindPos;
            public Quaternion bindRot;
            public Vector3 bindScale;
            public float mass;
            public Vector2 colliderSize;
            public Vector2 colliderOffset;
            public float limit;
            public bool isHead, isTorso;
        }

        public readonly Transform root;
        public readonly Transform body;      // moves with the hips; everything hangs off it
        public readonly Rig kind;
        public readonly List<Bone> bones = new List<Bone>();
        public Bone torso, head, armNearU, armNearL, armFarU, armFarL, legNearU, legNearL, legFarU, legFarL, item, shield, tail;
        public Bone legFrontNear, legFrontFar, legRearNear, legRearFar;
        public float hipHeight;
        public float height;
        public bool facingLeft;

        private readonly float _scale;
        private float _phase;
        private float _walk;
        private readonly int _order;

        private const float QuadPPU = 169f;
        private const float SinglePPU = 160f;

        public ActorRig(Transform parent, string sheet, Rig kind, float scale, int order, bool withShield)
        {
            this.kind = kind;
            _scale = scale;
            _order = order;
            root = parent.Child("rig").transform;
            root.localScale = new Vector3(scale, scale, 1f);
            body = root.Child("body").transform;
            _phase = Random.value * 10f;
            string path = "Actors/" + sheet;

            if (kind == Rig.Humanoid) BuildHumanoid(path, withShield);
            else if (kind == Rig.Quadruped) BuildQuadruped(path);
            else BuildSingle(path);

            foreach (var b in bones)
            {
                b.parent = b.t.parent;
                b.bindPos = b.t.localPosition;
                b.bindRot = b.t.localRotation;
                b.bindScale = b.t.localScale;
            }
        }

        private Bone Add(string name, Transform parent, Vector2 localPos, Sprite sprite, int order, float tint, float mass, Vector2 colSize, Vector2 colOffset, float limit)
        {
            var go = parent.Child(name);
            go.transform.localPosition = localPos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = _order + order;
            sr.color = new Color(tint, tint, tint, 1f);
            var b = new Bone { t = go.transform, sr = sr, mass = mass, colliderSize = colSize, colliderOffset = colOffset, limit = limit };
            bones.Add(b);
            return b;
        }

        private void BuildHumanoid(string path, bool withShield)
        {
            const float P = SpriteBank.PPU;
            hipHeight = 0.78f;
            height = 1.82f;
            body.localPosition = new Vector3(0f, hipHeight, 0f);
            Sprite Cell(int x, int y, int w, int h, float px, float py) => SpriteBank.Cell(path, x, y, w, h, px, py, P, 512, 256);

            // Draw order back to front: far arm, far leg, torso, head, near leg, near arm.
            // Sorting is by order, not hierarchy, so the torso can be built first and both arms hang off it.
            torso = Add("torso", body, Vector2.zero, Cell(192, 0, 128, 128, 64, 82), 0, 1f, 3f, new Vector2(0.42f, 0.54f), new Vector2(0f, 0.26f), 0f);
            torso.isTorso = true;
            armFarU = Add("armFarU", torso.t, new Vector2(0.03f, 0.44f), Cell(320, 0, 64, 64, 32, 14), -4, 0.76f, 0.5f, new Vector2(0.14f, 0.32f), new Vector2(0f, -0.15f), 0f);
            armFarL = Add("armFarL", armFarU.t, new Vector2(0f, -0.30f), Cell(384, 0, 64, 64, 32, 12), -5, 0.76f, 0.4f, new Vector2(0.13f, 0.32f), new Vector2(0f, -0.15f), 130f);
            legFarU = Add("legFarU", body, new Vector2(0.04f, 0f), Cell(320, 64, 64, 64, 32, 12), -3, 0.76f, 0.9f, new Vector2(0.17f, 0.4f), new Vector2(0f, -0.19f), 100f);
            legFarL = Add("legFarL", legFarU.t, new Vector2(0f, -0.38f), Cell(384, 64, 64, 64, 22, 10), -3, 0.76f, 0.7f, new Vector2(0.16f, 0.4f), new Vector2(0f, -0.2f), 130f);
            head = Add("head", torso.t, new Vector2(0f, 0.52f), Cell(0, 0, 192, 192, 96, 150), 2, 1f, 1f, new Vector2(0.5f, 0.5f), new Vector2(0f, 0.27f), 45f);
            head.isHead = true;
            legNearU = Add("legNearU", body, new Vector2(-0.04f, 0f), Cell(320, 64, 64, 64, 32, 12), 1, 1f, 0.9f, new Vector2(0.17f, 0.4f), new Vector2(0f, -0.19f), 100f);
            legNearL = Add("legNearL", legNearU.t, new Vector2(0f, -0.38f), Cell(384, 64, 64, 64, 22, 10), 1, 1f, 0.7f, new Vector2(0.16f, 0.4f), new Vector2(0f, -0.2f), 130f);
            armNearU = Add("armNearU", torso.t, new Vector2(-0.03f, 0.44f), Cell(320, 0, 64, 64, 32, 14), 4, 1f, 0.5f, new Vector2(0.14f, 0.32f), new Vector2(0f, -0.15f), 0f);
            armNearL = Add("armNearL", armNearU.t, new Vector2(0f, -0.30f), Cell(384, 0, 64, 64, 32, 12), 5, 1f, 0.4f, new Vector2(0.13f, 0.32f), new Vector2(0f, -0.15f), 130f);

            if (SheetHasInk(path, 192, 128, 256, 64))
            {
                item = Add("item", armNearL.t, new Vector2(0f, -0.30f), Cell(192, 128, 256, 64, 40, 32), 3, 1f, 0f, Vector2.zero, Vector2.zero, 0f);
                item.t.localRotation = U.Rot(80f);
            }
            if (withShield)
            {
                shield = Add("shield", armFarL.t, new Vector2(0.1f, -0.2f), Cell(448, 0, 64, 128, 32, 64), 6, 1f, 0f, Vector2.zero, Vector2.zero, 0f);
            }
        }

        /// <summary>Optional cells (held item) are skipped when the art leaves them empty.</summary>
        private static bool SheetHasInk(string path, int x, int y, int w, int h)
        {
            // Atlas-packed and non-readable textures cannot be sampled cheaply; assume the cell is used.
            var tex = Resources.Load<Texture2D>("Art/" + path);
            if (tex == null || !tex.isReadable) return SpriteBank.Exists(path);
            try
            {
                int th = tex.height;
                for (int yy = y + 8; yy < y + h; yy += 12)
                    for (int xx = x + 8; xx < x + w; xx += 12)
                        if (xx < tex.width && th - 1 - yy >= 0 && tex.GetPixel(xx, th - 1 - yy).a > 0.2f) return true;
                return false;
            }
            catch (UnityException) { return true; }
        }

        private void BuildQuadruped(string path)
        {
            const float P = QuadPPU;
            hipHeight = 104f / P;
            height = 186f / P;
            body.localPosition = new Vector3(0f, hipHeight, 0f);
            Sprite Cell(int x, int y, int w, int h, float px, float py) => SpriteBank.Cell(path, x, y, w, h, px, py, P, 512, 256);
            float fx = (214f - 140f) / P, rx = (66f - 140f) / P;

            legFrontFar = Add("legFF", body, new Vector2(fx + 0.06f, 0f), Cell(448, 0, 64, 128, 32, 14), -3, 0.76f, 1.2f, new Vector2(0.2f, 0.6f), new Vector2(0f, -0.3f), 80f);
            legRearFar = Add("legRF", body, new Vector2(rx + 0.06f, 0f), Cell(448, 128, 64, 128, 32, 14), -3, 0.76f, 1.2f, new Vector2(0.2f, 0.6f), new Vector2(0f, -0.3f), 80f);
            tail = Add("tail", body, new Vector2((30f - 140f) / P, (112f - 58f) / P), Cell(288, 128, 128, 64, 112, 32), -1, 1f, 0.3f, new Vector2(0.5f, 0.12f), new Vector2(-0.3f, 0f), 60f);
            torso = Add("torso", body, Vector2.zero, Cell(0, 0, 288, 160, 140, 112), 0, 1f, 9f, new Vector2(1.35f, 0.58f), new Vector2(0.05f, 0.2f), 0f);
            torso.isTorso = true;
            head = Add("head", torso.t, new Vector2((236f - 140f) / P, (112f - 60f) / P), Cell(288, 0, 160, 128, 36, 70), 2, 1f, 2f, new Vector2(0.6f, 0.5f), new Vector2(0.3f, 0f), 40f);
            head.isHead = true;
            legFrontNear = Add("legFN", body, new Vector2(fx - 0.05f, 0f), Cell(448, 0, 64, 128, 32, 14), 1, 1f, 1.2f, new Vector2(0.2f, 0.6f), new Vector2(0f, -0.3f), 80f);
            legRearNear = Add("legRN", body, new Vector2(rx - 0.05f, 0f), Cell(448, 128, 64, 128, 32, 14), 1, 1f, 1.2f, new Vector2(0.2f, 0.6f), new Vector2(0f, -0.3f), 80f);
        }

        private void BuildSingle(string path)
        {
            hipHeight = 0f;
            height = 0.8f;
            body.localPosition = Vector3.zero;
            torso = Add("torso", body, Vector2.zero, SpriteBank.Get(path, 0.5f, 0.5f, SinglePPU, 256, 128), 0, 1f, 2f, new Vector2(1.2f, 0.6f), Vector2.zero, 0f);
            torso.isTorso = true;
        }

        public void Face(bool left)
        {
            facingLeft = left;
            root.localScale = new Vector3(left ? -_scale : _scale, _scale, 1f);
        }

        public void Tint(Color c)
        {
            foreach (var b in bones)
            {
                float k = b.sr.sortingOrder < _order - 1 ? 0.76f : 1f;
                b.sr.color = new Color(c.r * k, c.g * k, c.b * k, c.a);
            }
        }

        public void Flash(float amount)
        {
            foreach (var b in bones) b.sr.color = Color.Lerp(b.sr.color, Color.white, amount);
        }

        public void SetAlpha(float a)
        {
            foreach (var b in bones) { var c = b.sr.color; c.a = a; b.sr.color = c; }
        }

        /// <summary>Puts every bone back to its rest transform under the rig (after a ragdoll recovers).</summary>
        public void Rebind()
        {
            foreach (var b in bones)
            {
                b.t.SetParent(b.parent, false);
                b.t.localPosition = b.bindPos;
                b.t.localRotation = b.bindRot;
                b.t.localScale = b.bindScale;
            }
        }

        private static void Rz(Bone b, float deg) { if (b != null) b.t.localRotation = U.Rot(deg); }

        /// <summary>Advances the procedural animation. <paramref name="speed"/> is ground speed in m/s.</summary>
        public void Animate(Pose pose, float dt, float speed, float aimAngle = 0f, float draw = 0f)
        {
            _phase += dt;
            if (kind == Rig.Single)
            {
                body.localPosition = new Vector3(0f, Mathf.Sin(_phase * 2.4f) * 0.12f, 0f);
                torso.t.localRotation = U.Rot(Mathf.Clamp(-speed * 4f, -14f, 14f) + Mathf.Sin(_phase * 1.7f) * 2f);
                return;
            }
            if (kind == Rig.Quadruped) { AnimateQuad(pose, dt, speed); return; }

            float breathe = Mathf.Sin(_phase * 2f) * 0.012f;
            float hip = hipHeight, lean = 0f;
            float aU = 6f, aL = 8f, bU = -4f, bL = 8f;        // near/far arm upper+lower
            float lU = 0f, lL = 0f, mU = 0f, mL = 0f;          // near/far leg upper+lower
            float headTilt = Mathf.Sin(_phase * 0.7f) * 2f;

            bool moving = pose == Pose.Walk || pose == Pose.Run || pose == Pose.Panic;
            if (moving)
            {
                float rate = pose == Pose.Walk ? 5.2f : 8.5f;
                _walk += dt * rate * Mathf.Clamp(speed / (pose == Pose.Walk ? 1.6f : 3.4f), 0.5f, 1.8f);
                float s = Mathf.Sin(_walk), c = Mathf.Cos(_walk);
                float stride = pose == Pose.Walk ? 28f : 42f;
                lU = s * stride; mU = -s * stride;
                lL = -Mathf.Max(0f, -c) * stride * 1.3f; mL = -Mathf.Max(0f, c) * stride * 1.3f;
                hip += Mathf.Abs(c) * 0.04f - 0.02f;
                lean = pose == Pose.Walk ? -3f : -10f;
                aU = -s * stride * 0.8f; bU = s * stride * 0.8f; aL = 20f; bL = 20f;
                if (pose == Pose.Panic) { aU = 160f + s * 12f; bU = 170f - s * 12f; aL = 10f; bL = 10f; headTilt = s * 6f; }
            }
            else switch (pose)
            {
                case Pose.Sit:
                    hip = hipHeight - 0.36f; lU = 82f; mU = 78f; lL = -84f; mL = -80f; aU = 20f; bU = 16f; aL = 30f; bL = 30f; lean = 4f;
                    break;
                case Pose.Sleep:
                    hip = hipHeight - 0.36f; lU = 82f; mU = 78f; lL = -84f; mL = -80f; aU = 10f; bU = 8f; lean = 14f;
                    headTilt = -26f + Mathf.Sin(_phase * 1.1f) * 3f; breathe *= 2f;
                    break;
                case Pose.Busy:
                    float hammer = Mathf.Abs(Mathf.Sin(_phase * 4f));
                    aU = 40f + hammer * 80f; aL = 50f - hammer * 30f; bU = 20f; bL = 40f; lean = -6f - hammer * 4f;
                    break;
                case Pose.Sentry:
                    aU = 70f; aL = 30f; bU = 60f; bL = 70f; lean = -2f;
                    break;
                case Pose.Cower:
                    hip = hipHeight - 0.26f; lU = 60f; mU = 55f; lL = -100f; mL = -95f; aU = 150f; bU = 155f; aL = 100f; bL = 100f; lean = -20f; headTilt = 20f;
                    break;
                case Pose.Cheer:
                    float hopping = Mathf.Abs(Mathf.Sin(_phase * 7f));
                    hip += hopping * 0.14f; aU = 165f + Mathf.Sin(_phase * 14f) * 10f; bU = 170f - Mathf.Sin(_phase * 14f) * 10f; aL = 15f; bL = 15f;
                    break;
                case Pose.Aim:
                    // Bow arm (far) points along the aim; string arm (near) draws back with the pull.
                    bU = 90f + aimAngle; bL = 0f;
                    aU = 90f + aimAngle - 18f - draw * 20f; aL = 30f + draw * 105f;
                    lean = Mathf.Clamp(-aimAngle * 0.12f, -8f, 8f) + draw * 3f; headTilt = aimAngle * 0.25f;
                    // Arms ride the torso, so take its lean back out: the bow must point where the arrow will go.
                    bU -= lean; aU -= lean;
                    lU = -10f; mU = 14f;
                    break;
                default:
                    aU = 5f + Mathf.Sin(_phase * 1.6f) * 3f; bU = -3f - Mathf.Sin(_phase * 1.6f) * 3f;
                    break;
            }

            body.localPosition = new Vector3(0f, hip + breathe, 0f);
            Rz(torso, lean);
            Rz(head, headTilt - lean * 0.6f);
            Rz(armNearU, aU); Rz(armNearL, aL);
            Rz(armFarU, bU); Rz(armFarL, bL);
            Rz(legNearU, lU); Rz(legNearL, lL);
            Rz(legFarU, mU); Rz(legFarL, mL);

            // Held items stay roughly upright (they hang off the hand), except when the pose is
            // the work itself (hammering) or aiming. Shields always face forward, upright.
            if (item != null) Rz(item, pose == Pose.Busy ? 80f : 93f - (aU + aL) - lean);
            if (shield != null) Rz(shield, -(bU + bL) - lean);
        }

        private void AnimateQuad(Pose pose, float dt, float speed)
        {
            bool moving = pose == Pose.Walk || pose == Pose.Run || pose == Pose.Panic;
            float bob = 0f, a = 0f, b = 0f, headA = Mathf.Sin(_phase * 0.9f) * 3f, tailA = Mathf.Sin(_phase * 3f) * 10f;
            if (moving)
            {
                float rate = pose == Pose.Walk ? 5f : 9f;
                _walk += dt * rate * Mathf.Clamp(speed / 2.5f, 0.5f, 2f);
                float stride = pose == Pose.Walk ? 22f : 36f;
                a = Mathf.Sin(_walk) * stride; b = -a;
                bob = Mathf.Abs(Mathf.Cos(_walk)) * 0.05f;
                headA = Mathf.Sin(_walk * 2f) * 4f - (pose == Pose.Walk ? 0f : 8f);
                tailA = Mathf.Sin(_walk * 2f) * 16f;
            }
            else if (pose == Pose.Sleep)
            {
                // Lying down: legs folded, body on the ground.
                body.localPosition = new Vector3(0f, hipHeight * 0.42f + Mathf.Sin(_phase * 1.2f) * 0.02f, 0f);
                Rz(legFrontNear, 80f); Rz(legFrontFar, 76f); Rz(legRearNear, -80f); Rz(legRearFar, -76f);
                Rz(head, -24f); Rz(tail, -20f);
                return;
            }
            body.localPosition = new Vector3(0f, hipHeight + bob + Mathf.Sin(_phase * 1.8f) * 0.012f, 0f);
            Rz(legFrontNear, a); Rz(legRearFar, a * 0.9f);
            Rz(legFrontFar, b); Rz(legRearNear, b * 0.9f);
            Rz(head, headA); Rz(tail, tailA);
        }
    }
}
