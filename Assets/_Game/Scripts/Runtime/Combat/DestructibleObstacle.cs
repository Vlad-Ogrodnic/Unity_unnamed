using System;
using Game.Items;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Blocks movement and shots like a rock (Obstacle layer), until an explosion or a charge breaks it.
    /// Deliberately not an <see cref="Game.Core.IDamageable"/>: projectiles and melee treat it as a wall.
    /// The root stands on the floor, in the middle of its tile.
    /// </summary>
    public sealed class DestructibleObstacle : MonoBehaviour
    {
        [SerializeField] private DestructibleObstacleConfig _config;

        private bool _broken;

        /// <summary>It was destroyed. Carries its position on the floor.</summary>
        public event Action<Vector3> Broken;

        public void Break()
        {
            if (_broken)
                return;
            _broken = true;
            Broken?.Invoke(transform.position);

            // Inactive right away, so whatever broke it can pass in the same physics step; Destroy waits for the frame's end.
            gameObject.SetActive(false);
            Destroy(gameObject);

            GameObject drop = _config.RollDrop(out int amount);
            if (drop != null)
                Instantiate(drop, transform.position, Quaternion.identity, transform.parent).GetComponent<Pickup>().SetAmount(amount);
        }
    }
}
