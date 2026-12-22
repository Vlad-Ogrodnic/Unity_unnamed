using System;
using System.Collections.Generic;
using Game.Core;
using Game.Dungeon;
using Game.Rooms;
using UnityEngine;

namespace Game.Run
{
    /// <summary>What the end screen says about the run: how long it took and how many enemies were defeated. One per game scene.</summary>
    public sealed class RunStats : MonoBehaviour
    {
        [SerializeField] private FloorBuilder _floor;

        private readonly List<Health> _enemies = new List<Health>();
        private float _startTime;
        private bool _hasStarted;

        /// <summary>Enemies killed this run. A boss counts as one.</summary>
        public int EnemiesDefeated { get; private set; }

        /// <summary>Since the first floor appeared. In game time, so pauses and hit stop don't count.</summary>
        public TimeSpan Duration => TimeSpan.FromSeconds(_hasStarted ? Time.time - _startTime : 0f);

        private void OnEnable() => _floor.FloorBuilt += OnFloorBuilt;

        private void OnDisable()
        {
            _floor.FloorBuilt -= OnFloorBuilt;
            Unsubscribe();
        }

        private void OnFloorBuilt(FloorLayout _, IReadOnlyList<Room> rooms)
        {
            if (!_hasStarted)
            {
                _hasStarted = true;
                _startTime = Time.time;
            }

            Unsubscribe();
            foreach (Room room in rooms)
            {
                foreach (Health enemy in room.Enemies)
                {
                    enemy.Died += OnEnemyDied;
                    _enemies.Add(enemy);
                }
            }
        }

        private void OnEnemyDied() => EnemiesDefeated++;

        private void Unsubscribe()
        {
            foreach (Health enemy in _enemies)
            {
                if (enemy != null)
                    enemy.Died -= OnEnemyDied;
            }
            _enemies.Clear();
        }
    }
}
