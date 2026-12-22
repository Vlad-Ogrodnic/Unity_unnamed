using UnityEngine;

namespace Game.Enemies
{
    /// <summary>Keeps a flying enemy between the walls of its room; everything lower doesn't matter to it.</summary>
    public sealed class FlightArea
    {
        private const float Margin = 0.5f;

        private Bounds _bounds;
        private bool _hasBounds;

        public void Set(Bounds playArea)
        {
            _bounds = playArea;
            _hasBounds = true;
        }

        /// <summary>The velocity without the part that would leave the room.</summary>
        public Vector3 Limit(Vector3 position, Vector3 velocity)
        {
            if (!_hasBounds)
                return velocity;
            velocity.x = LimitAxis(position.x, velocity.x, _bounds.min.x + Margin, _bounds.max.x - Margin);
            velocity.z = LimitAxis(position.z, velocity.z, _bounds.min.z + Margin, _bounds.max.z - Margin);
            return velocity;
        }

        private static float LimitAxis(float position, float velocity, float min, float max)
        {
            float next = Mathf.Clamp(position + velocity * Time.fixedDeltaTime, min, max);
            return (next - position) / Time.fixedDeltaTime;
        }
    }
}
