using Game.Combat;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Clears destructible obstacles out of a charge's way just before the body reaches them. Waiting for
    /// the collision would be too late: physics would already have stopped the body for that step.
    /// </summary>
    public static class ChargePath
    {
        // Obstacles are 1 m high boxes, so their mid-height is a safe level to look at.
        private const float Height = 0.5f;

        // Reaches a little past the body, further than the physics contact offset.
        private const float Skin = 0.03f;

        private static readonly Collider[] Buffer = new Collider[32];

        /// <summary>Breaks every destructible obstacle the body touches while moving <paramref name="distance"/> m.</summary>
        /// <param name="mask">Layers the body collides with.</param>
        public static void Clear(Vector3 position, float radius, Vector3 direction, float distance, int mask)
        {
            Vector3 from = position + Vector3.up * Height;
            int count = Physics.OverlapCapsuleNonAlloc(from, from + direction * distance, radius + Skin, Buffer, mask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                TryBreak(Buffer[i]);
        }

        /// <summary>Breaks it if it is a destructible obstacle; returns false for anything else.</summary>
        public static bool TryBreak(Collider other)
        {
            DestructibleObstacle obstacle = other.GetComponentInParent<DestructibleObstacle>(true);
            if (obstacle == null)
                return false;

            obstacle.Break();
            return true;
        }
    }
}
