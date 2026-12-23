using Ryugeki.Controls;
using Ryugeki.Data;
using UnityEngine;

namespace Ryugeki.Combat
{
    /// <summary>
    /// Connects one fighter in the scene to the simulation: it supplies the input and draws the
    /// result. It makes no combat decisions. Drawing may use floats, because nothing here feeds
    /// back into the simulation.
    /// </summary>
    public sealed class FighterController : MonoBehaviour
    {
        private const float MetresPerUnit = 1f / FixedMath.UnitsPerMetre;
        private const float PoseSpeed = 22f;
        private const float FlashSeconds = 0.15f;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly Color HitColor = Color.white;
        private static readonly Color BlockColor = new Color(0.25f, 0.4f, 1f);

        [SerializeField] private FighterData data;

        [Tooltip("Leave empty for a dummy that stands still.")]
        [SerializeField] private InputSourceBehaviour inputSource;

        [Tooltip("The child that holds the capsule. Only this part squashes and leans.")]
        [SerializeField] private Transform visual;

        [Tooltip("Stands in for the arm or leg that is attacking.")]
        [SerializeField] private Transform limb;

        [SerializeField] private MeshRenderer body;

        private MaterialPropertyBlock colorOverride;
        private int seenHits;
        private float flashLeft;
        private float poseHeight = 1f;
        private float poseLean;

        public FighterData Data => data;

        private void Awake() => colorOverride = new MaterialPropertyBlock();

        public InputButtons ReadInput() => inputSource != null ? inputSource.ReadTick() : InputButtons.None;

        /// <summary>
        /// Draws the fighter between the last two ticks. "blend" is 0 at the older tick and 1 at
        /// the newer one, which keeps movement smooth at any frame rate.
        /// </summary>
        public void Render(in FighterSimState previous, in FighterSimState current,
            FighterConfig config, float blend)
        {
            var from = new Vector3(previous.X, previous.Y, previous.Z);
            var to = new Vector3(current.X, current.Y, current.Z);
            var facing = Vector3.Lerp(
                new Vector3(previous.FaceX, 0f, previous.FaceZ),
                new Vector3(current.FaceX, 0f, current.FaceZ), blend);

            transform.position = Vector3.Lerp(from, to, blend) * MetresPerUnit;
            if (facing.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(facing);

            UpdatePose(in current);
            UpdateLimb(in current, config);
            UpdateFlash(in current);
        }

        /// <summary>Stand-in poses until real animations arrive in Phase 8.</summary>
        private void UpdatePose(in FighterSimState fighter)
        {
            float height = fighter.IsLow ? 0.6f : 1f;
            float lean = 0f;
            switch (fighter.State)
            {
                case FighterStateId.Jump: height = fighter.Y > 0 ? 1.08f : 0.8f; break;
                case FighterStateId.Dash: lean = 18f; break;
                case FighterStateId.Backdash: lean = -14f; break;
                case FighterStateId.WalkForward: lean = 5f; break;
                case FighterStateId.WalkBack: lean = -4f; break;
                case FighterStateId.Attack: lean = 8f; break;
                case FighterStateId.Hitstun: lean = -22f; break;
                case FighterStateId.Blockstun: lean = -7f; break;
            }

            float step = 1f - Mathf.Exp(-PoseSpeed * Time.deltaTime);
            poseHeight = Mathf.Lerp(poseHeight, height, step);
            poseLean = Mathf.Lerp(poseLean, lean, step);
            visual.localScale = new Vector3(1f, poseHeight, 1f);
            visual.localRotation = Quaternion.Euler(poseLean, 0f, 0f);
        }

        /// <summary>Pushes a simple limb out to the hit area, in time with the frame data.</summary>
        private void UpdateLimb(in FighterSimState fighter, FighterConfig config)
        {
            bool isAttacking = fighter.State == FighterStateId.Attack;
            if (limb.gameObject.activeSelf != isAttacking) limb.gameObject.SetActive(isAttacking);
            if (!isAttacking) return;

            AttackMove move = config.Moves[fighter.MoveIndex];
            float tick = fighter.StateTicks;
            float recoveryStart = move.startup - 1 + move.active;
            float reach = tick <= move.startup
                ? Mathf.Pow(tick / move.startup, 3f) // Slow at first, then it snaps out.
                : 1f - Mathf.Clamp01((tick - recoveryStart) / move.recovery);

            Vector3 shoulder = new Vector3(0f, Mathf.Min(move.hitHeight, 13000) * MetresPerUnit, 0.1f);
            Vector3 target = new Vector3(0f, move.hitHeight, move.hitForward) * MetresPerUnit;
            Vector3 tip = Vector3.Lerp(shoulder, target, reach);
            Vector3 along = tip - shoulder;

            limb.localPosition = (shoulder + tip) * 0.5f;
            if (along.sqrMagnitude > 0.0001f) limb.localRotation = Quaternion.LookRotation(along);
            limb.localScale = new Vector3(0.16f, 0.16f, along.magnitude + 0.16f);
        }

        /// <summary>Flashes white when hit and blue when blocking.</summary>
        private void UpdateFlash(in FighterSimState fighter)
        {
            if (fighter.HitCount != seenHits)
            {
                seenHits = fighter.HitCount;
                flashLeft = FlashSeconds;
                colorOverride.SetColor(BaseColorId, fighter.LastResult == HitResult.Blocked ? BlockColor : HitColor);
                body.SetPropertyBlock(colorOverride);
            }
            else if (flashLeft > 0f)
            {
                flashLeft -= Time.deltaTime;
                if (flashLeft <= 0f) body.SetPropertyBlock(null); // Back to the material's own colour.
            }
        }
    }
}
