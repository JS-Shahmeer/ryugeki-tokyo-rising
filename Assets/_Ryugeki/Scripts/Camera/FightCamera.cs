using UnityEngine;

namespace Ryugeki.CameraRig
{
    /// <summary>
    /// Simple side-on camera that turns with the fighters when they sidestep, so player 1 always
    /// stays on the left. Phase 4 replaces it with Cinemachine.
    /// </summary>
    public sealed class FightCamera : MonoBehaviour
    {
        [SerializeField] private Transform fighter1;
        [SerializeField] private Transform fighter2;
        [SerializeField] private float baseDistance = 4.6f;
        [SerializeField] private float distancePerMetre = 0.6f;
        [SerializeField] private float height = 1.9f;
        [SerializeField] private float lookHeight = 1.05f;
        [SerializeField] private float followSpeed = 9f;

        private Vector3 middle;
        private Vector3 side = Vector3.right;
        private float distance;
        private bool isPlaced;

        // LateUpdate runs after every Update, so the fighters have already moved.
        private void LateUpdate()
        {
            Vector3 first = Flatten(fighter1.position);
            Vector3 second = Flatten(fighter2.position);
            Vector3 between = second - first;
            float gap = between.magnitude;

            Vector3 targetMiddle = (first + second) * 0.5f;
            Vector3 targetSide = gap > 0.01f ? between / gap : side;
            float targetDistance = baseDistance + gap * distancePerMetre;

            // Move part of the way each frame. This feels the same at any frame rate.
            float step = isPlaced ? 1f - Mathf.Exp(-followSpeed * Time.deltaTime) : 1f;
            isPlaced = true;
            middle = Vector3.Lerp(middle, targetMiddle, step);
            side = Vector3.Slerp(side, targetSide, step).normalized;
            distance = Mathf.Lerp(distance, targetDistance, step);

            // Turning "player 1 to player 2" by 90 degrees points away from the camera.
            var away = new Vector3(-side.z, 0f, side.x);
            transform.position = middle - away * distance + Vector3.up * height;
            transform.LookAt(middle + Vector3.up * lookHeight);
        }

        private static Vector3 Flatten(Vector3 position) => new Vector3(position.x, 0f, position.z);
    }
}
