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

        [SerializeField] private FighterData data;

        [Tooltip("Leave empty for a dummy that stands still.")]
        [SerializeField] private InputSourceBehaviour inputSource;

        [Tooltip("The child that holds the capsule. Only this part squashes and leans.")]
        [SerializeField] private Transform visual;

        private float poseHeight = 1f;
        private float poseLean;

        public FighterData Data => data;

        public InputButtons ReadInput() => inputSource != null ? inputSource.ReadTick() : InputButtons.None;

        /// <summary>
        /// Draws the fighter between the last two ticks. "blend" is 0 at the older tick and 1 at
        /// the newer one, which keeps movement smooth at any frame rate.
        /// </summary>
        public void Render(in FighterSimState previous, in FighterSimState current, float blend)
        {
            var from = new Vector3(previous.X, previous.Y, previous.Z);
            var to = new Vector3(current.X, current.Y, current.Z);
            var facing = Vector3.Lerp(
                new Vector3(previous.FaceX, 0f, previous.FaceZ),
                new Vector3(current.FaceX, 0f, current.FaceZ), blend);

            transform.position = Vector3.Lerp(from, to, blend) * MetresPerUnit;
            if (facing.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(facing);

            UpdatePose(in current);
        }

        /// <summary>Stand-in poses until real animations arrive in Phase 8.</summary>
        private void UpdatePose(in FighterSimState fighter)
        {
            float height = 1f;
            float lean = 0f;
            switch (fighter.State)
            {
                case FighterStateId.Crouch: height = 0.6f; break;
                case FighterStateId.Jump: height = fighter.Y > 0 ? 1.08f : 0.8f; break;
                case FighterStateId.Dash: lean = 18f; break;
                case FighterStateId.Backdash: lean = -14f; break;
                case FighterStateId.WalkForward: lean = 5f; break;
                case FighterStateId.WalkBack: lean = -4f; break;
            }

            float step = 1f - Mathf.Exp(-PoseSpeed * Time.deltaTime);
            poseHeight = Mathf.Lerp(poseHeight, height, step);
            poseLean = Mathf.Lerp(poseLean, lean, step);
            visual.localScale = new Vector3(1f, poseHeight, 1f);
            visual.localRotation = Quaternion.Euler(poseLean, 0f, 0f);
        }
    }
}
