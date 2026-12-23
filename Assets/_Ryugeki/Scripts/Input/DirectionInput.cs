using UnityEngine;

namespace Ryugeki.Controls
{
    /// <summary>Turns a stick or thumb position into one of eight directions.</summary>
    public static class DirectionInput
    {
        // sin(22.5 degrees) splits the circle into eight equal slices.
        private const float SliceEdge = 0.3827f;

        public static InputButtons FromVector(Vector2 value, float deadZone)
        {
            float length = value.magnitude;
            if (length < deadZone || length <= 0f) return InputButtons.None;

            float edge = length * SliceEdge;
            InputButtons result = InputButtons.None;
            if (value.x > edge) result |= InputButtons.Right;
            else if (value.x < -edge) result |= InputButtons.Left;
            if (value.y > edge) result |= InputButtons.Up;
            else if (value.y < -edge) result |= InputButtons.Down;
            return result;
        }
    }
}
