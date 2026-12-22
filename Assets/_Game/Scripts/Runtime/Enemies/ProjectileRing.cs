using UnityEngine;

namespace Game.Enemies
{
    /// <summary>Directions of a ring of evenly spaced projectiles.</summary>
    public static class ProjectileRing
    {
        /// <param name="index">Which projectile, 0 to <paramref name="count"/> - 1.</param>
        /// <param name="count">Projectiles in the ring.</param>
        /// <param name="shifted">Turned by half a gap, so it fires through the middle of an unshifted ring's gaps.</param>
        public static Vector3 Direction(int index, int count, bool shifted) =>
            Quaternion.Euler(0f, (index + (shifted ? 0.5f : 0f)) * 360f / count, 0f) * Vector3.forward;
    }
}
