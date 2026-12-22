using System;
using System.Collections.Generic;
using Game.Core;
using Game.Dungeon;
using Game.Enemies;
using Game.Rooms;
using UnityEngine;

namespace Game.Run
{
    /// <summary>What the end screen says about the run: time, enemies defeated, rooms cleared, damage dealt. One per game scene.</summary>
    public sealed class RunStats : MonoBehaviour
    {
        [SerializeField] private FloorBuilder _floor;

        private readonly List<Health> _enemies = new List<Health>();
        private readonly List<Room> _fightRooms = new List<Room>();
        private float _startTime;
        private bool _hasStarted;

        /// <summary>Enemies killed this run. A boss counts as one.</summary>
        public int EnemiesDefeated { get; private set; }

        /// <summary>Fight rooms cleared this run, boss rooms too.</summary>
        public int RoomsCleared { get; private set; }

        /// <summary>HP taken from enemies by attacks and bombs.</summary>
        public int DamageDealt { get; private set; }

        /// <summary>Since the first floor appeared. In game time, so pauses and hit stop don't count.</summary>
        public TimeSpan Duration => TimeSpan.FromSeconds(_hasStarted ? Time.time - _startTime : 0f);

        /// <summary>For continuing a saved run.</summary>
        public void Restore(float seconds, int enemiesDefeated, int roomsCleared, int damageDealt)
        {
            _hasStarted = true;
            _startTime = Time.time - seconds;
            EnemiesDefeated = enemiesDefeated;
            RoomsCleared = roomsCleared;
            DamageDealt = damageDealt;
        }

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
                if (room.Enemies.Count == 0)
                    continue;

                room.Cleared += OnRoomCleared;
                _fightRooms.Add(room);
                foreach (Health enemy in room.Enemies)
                {
                    enemy.Died += OnEnemyDied;
                    TrackDamage(enemy);
                }
            }
        }

        // Also what an enemy leaves behind or calls, which doesn't count as another enemy defeated.
        private void TrackDamage(Health enemy)
        {
            enemy.Damaged += OnEnemyDamaged;
            if (enemy.TryGetComponent(out IEnemySpawner spawner))
                spawner.Spawned += TrackDamage;
            if (enemy.TryGetComponent(out ISummoner summoner))
                summoner.Summoned += TrackDamage;
            _enemies.Add(enemy);
        }

        private void OnEnemyDied() => EnemiesDefeated++;

        private void OnRoomCleared(Room _) => RoomsCleared++;

        private void OnEnemyDamaged(DamageInfo damage)
        {
            // Other = not an attack, e.g. the minions that die with their boss.
            if (damage.Kind != DamageKind.Other)
                DamageDealt += damage.Amount;
        }

        private void Unsubscribe()
        {
            foreach (Health enemy in _enemies)
            {
                if (enemy == null)
                    continue;
                enemy.Died -= OnEnemyDied;
                enemy.Damaged -= OnEnemyDamaged;
                if (enemy.TryGetComponent(out IEnemySpawner spawner))
                    spawner.Spawned -= TrackDamage;
                if (enemy.TryGetComponent(out ISummoner summoner))
                    summoner.Summoned -= TrackDamage;
            }
            _enemies.Clear();

            foreach (Room room in _fightRooms)
            {
                if (room != null)
                    room.Cleared -= OnRoomCleared;
            }
            _fightRooms.Clear();
        }
    }
}
