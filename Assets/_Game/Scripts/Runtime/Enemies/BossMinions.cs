using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>The enemies a boss called: wakes them up on the player and takes them down with the boss.</summary>
    public sealed class BossMinions
    {
        private readonly List<Health> _minions = new List<Health>();

        public bool AnyAlive
        {
            get
            {
                foreach (Health minion in _minions)
                {
                    if (minion != null && !minion.IsDead)
                        return true;
                }
                return false;
            }
        }

        /// <summary>Returns null if the prefab can't be hurt.</summary>
        public Health Spawn(GameObject prefab, Vector3 position, Transform parent, Transform target, Bounds playArea)
        {
            GameObject minion = Object.Instantiate(prefab, position, Quaternion.identity, parent);
            minion.SetActive(true);
            foreach (IEnemyBehaviour behaviour in minion.GetComponents<IEnemyBehaviour>())
                behaviour.SetTarget(target);
            if (minion.TryGetComponent(out IRoomBound flyer))
                flyer.SetBounds(playArea);
            if (minion.TryGetComponent(out Health health))
                Track(health);
            return health;
        }

        // Also what a minion leaves behind when it dies, e.g. the pieces of a Slime.
        private void Track(Health minion)
        {
            _minions.Add(minion);
            if (minion.TryGetComponent(out IEnemySpawner spawner))
                spawner.Spawned += Track;
        }

        public void KillAll(GameObject source)
        {
            // The list grows meanwhile if a dying minion leaves others behind.
            for (int i = 0; i < _minions.Count; i++)
            {
                Health minion = _minions[i];
                if (minion != null && !minion.IsDead)
                    minion.TryTakeDamage(new DamageInfo(minion.Current, Vector3.zero, 0f, source));
            }
            _minions.Clear();
        }
    }
}
