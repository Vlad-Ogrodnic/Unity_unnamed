using System;
using System.Collections.Generic;
using Game.Core;
using Game.Enemies;
using Game.Items;
using UnityEngine;

namespace Game.Rooms
{
    /// <summary>
    /// One room of a floor. Unvisited → (player enters) → Active: doors close, enemies wake up and get
    /// the player as target → (last enemy dies) → Cleared: doors open, maybe a drop. Rooms without
    /// enemies are cleared on entry. The room's own collider (a trigger over the walkable floor,
    /// on the RoomTrigger layer) detects the player.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public sealed class Room : MonoBehaviour
    {
        public enum RoomState
        {
            Unvisited,
            Active,
            Cleared
        }

        private const float DropSpacing = 0.45f;

        [SerializeField] private RoomConfig _config;
        [SerializeField] private Vector2Int _cells = Vector2Int.one;

        [Tooltip("First floor of a run this room may appear on.")]
        [SerializeField, Min(1)] private int _firstFloor = 1;

        [Tooltip("Last floor it may appear on. 0 = no limit.")]
        [SerializeField, Min(0)] private int _lastFloor;

        [Tooltip("Floor collider covering the room including its walls (for camera framing).")]
        [SerializeField] private BoxCollider _floor;

        [SerializeField] private Door[] _doors = Array.Empty<Door>();

        [Tooltip("Parent of the room's enemies; they start inactive and wake up when the player enters.")]
        [SerializeField] private Transform _enemiesRoot;

        [SerializeField] private Transform _dropPoint;

        private readonly List<Health> _enemies = new List<Health>();
        private BoxCollider _playArea;
        private int _aliveEnemies;

        /// <summary>The player walked into this room (every time, not only the first).</summary>
        public event Action<Room, Transform> PlayerEntered;

        /// <summary>The doors just closed and the enemies woke up. Not raised for a room without enemies.</summary>
        public event Action<Room> FightStarted;

        public event Action<Room> Cleared;

        /// <summary>It was cleared before the run was saved, and is again now that the run continues.</summary>
        public event Action<Room> Restored;

        public RoomState State { get; private set; } = RoomState.Unvisited;
        public Vector2Int Cells => _cells;
        public int FirstFloor => _firstFloor;
        public IReadOnlyList<Door> Doors => _doors;

        /// <summary>The room's enemies (inactive until the player enters).</summary>
        public IReadOnlyList<Health> Enemies => _enemies;

        /// <summary>Whether a floor of the run (1-based) may contain this room.</summary>
        public bool AppearsOn(int floor) => floor >= _firstFloor && (_lastFloor == 0 || floor <= _lastFloor);

        /// <summary>Free spot near the middle of the room, for drops and the stairs.</summary>
        public Vector3 DropPoint => _dropPoint.position;

        /// <summary>Walkable floor of the room, flattened to the floor plane.</summary>
        public Bounds PlayArea => Flatten(_playArea.bounds, _playArea.bounds.min.y);

        /// <summary>The room including its walls, flattened to the floor plane.</summary>
        public Bounds RoomArea => Flatten(_floor.bounds, _floor.bounds.max.y);

        private void Awake()
        {
            _playArea = GetComponent<BoxCollider>();
            if (_enemiesRoot == null)
                return;

            foreach (Transform child in _enemiesRoot)
            {
                if (child.TryGetComponent(out Health health))
                {
                    _enemies.Add(health);
                    child.gameObject.SetActive(false);
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            Health health = other.GetComponentInParent<Health>();
            if (health == null || health.Team != Team.Player)
                return;

            // Wake the enemies first, so listeners of PlayerEntered (e.g. the boss bar) see them ready.
            if (State == RoomState.Unvisited)
                Activate(health.transform);
            PlayerEntered?.Invoke(this, health.transform);
        }

        private void Activate(Transform player)
        {
            if (_enemies.Count == 0)
            {
                State = RoomState.Cleared;
                Cleared?.Invoke(this);
                return;
            }

            State = RoomState.Active;
            foreach (Door door in _doors)
                door.Close();

            _aliveEnemies = _enemies.Count;
            foreach (Health enemy in _enemies)
            {
                enemy.gameObject.SetActive(true);
                foreach (IEnemyBehaviour behaviour in enemy.GetComponents<IEnemyBehaviour>())
                    behaviour.SetTarget(player);
                if (enemy.TryGetComponent(out IRoomBound flyer))
                    flyer.SetBounds(PlayArea);
                if (enemy.TryGetComponent(out IEnemySpawner spawner))
                    spawner.Spawned += OnEnemySpawned;
                // After it woke up: what it leaves behind on death must be counted before its death is.
                enemy.Died += OnEnemyDied;
            }
            FightStarted?.Invoke(this);
        }

        private void OnEnemySpawned(Health enemy)
        {
            _aliveEnemies++;
            _enemies.Add(enemy);
            if (enemy.TryGetComponent(out IEnemySpawner spawner))
                spawner.Spawned += OnEnemySpawned;
            enemy.Died += OnEnemyDied;
        }

        private void OnEnemyDied()
        {
            _aliveEnemies--;
            if (_aliveEnemies > 0)
                return;

            foreach (Health enemy in _enemies)
                enemy.Died -= OnEnemyDied;

            State = RoomState.Cleared;
            foreach (Door door in _doors)
                door.Open();

            DropRewards();
            Cleared?.Invoke(this);
        }

        /// <summary>For continuing a saved run: visited and cleared, without a fight or rewards.</summary>
        public void RestoreCleared()
        {
            State = RoomState.Cleared;
            foreach (Health enemy in _enemies)
                Destroy(enemy.gameObject);
            _enemies.Clear();
            Restored?.Invoke(this);
        }

        /// <summary>Each kind of drop has its own chance, so a room can give several or nothing.</summary>
        private void DropRewards()
        {
            if (_config == null)
                return;

            int cells = _cells.x * _cells.y;
            if (_config.PotionPickupPrefab != null && _config.RollPotion(cells))
                Drop(_config.PotionPickupPrefab, Vector3.left);

            if (_config.BombPickupPrefab != null && _config.RollBomb(cells))
                Drop(_config.BombPickupPrefab, Vector3.back);

            int coins = _config.RollCoins(cells);
            if (_config.CoinPickupPrefab != null && coins > 0)
                Drop(_config.CoinPickupPrefab, Vector3.right).GetComponent<Pickup>().SetAmount(coins);
        }

        // Slightly apart, so drops can be told from each other but stay on the same free tile.
        private GameObject Drop(GameObject prefab, Vector3 side) =>
            Instantiate(prefab, _dropPoint.position + side * DropSpacing, Quaternion.identity, transform);

        /// <summary>The door on a given cell side, or null.</summary>
        public Door FindDoor(Vector2Int cell, DoorSide side)
        {
            foreach (Door door in _doors)
            {
                if (door.Cell == cell && door.Side == side)
                    return door;
            }
            return null;
        }

        private static Bounds Flatten(Bounds b, float y) =>
            new Bounds(new Vector3(b.center.x, y, b.center.z), new Vector3(b.size.x, 0f, b.size.z));
    }
}
