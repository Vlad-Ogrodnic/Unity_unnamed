using System;
using System.Collections.Generic;
using Game.Combat;
using Game.Core;
using Game.Dungeon;
using Game.Enemies;
using Game.Items;
using Game.Player;
using Game.Rooms;
using UnityEngine;

namespace Game.Tutorial
{
    /// <summary>
    /// Runs the tutorial: puts its fixed rooms in a row, watches what the player does and keeps the door
    /// to the next room closed until the current lesson is done. Everything else (fights, items, Forge,
    /// stairs, end screen) is the normal game.
    /// </summary>
    public sealed class TutorialDirector : MonoBehaviour
    {
        [SerializeField] private TutorialConfig _config;

        [Tooltip("Its 'Build On Start' must be off.")]
        [SerializeField] private FloorBuilder _floor;

        [Tooltip("Gives the bomb that replaces a wasted one.")]
        [SerializeField] private RoomConfig _roomConfig;

        [Header("Player")]
        [SerializeField] private Health _health;
        [SerializeField] private PlayerInventory _inventory;
        [SerializeField] private PlayerItems _items;
        [SerializeField] private RangedAttack _ranged;
        [SerializeField] private MeleeAttack _melee;
        [SerializeField] private BombThrower _bombs;

        private readonly List<Room> _rooms = new List<Room>();
        private TutorialProgress _progress;
        private int _shownStep;
        private Vector3 _startPosition;
        private int _startHealth;
        private int _intactObstacles;
        private int _potionCount;
        private int _bombCount;
        private int _coinCount;

        /// <summary>The text to show now, with keys still written as {Fire} etc.</summary>
        public event Action<string> HintChanged;

        /// <summary>Index of the furthest room reached, -1 before the first.</summary>
        public int CurrentLesson { get; private set; } = -1;

        public bool IsLessonDone => _progress != null && _progress.IsLessonDone;

        private void OnEnable()
        {
            _inventory.Changed += OnInventoryChanged;
            _items.Taken += OnItemTaken;
            _melee.Swung += OnMeleeSwung;
            _bombs.BombExploded += OnBombExploded;
        }

        private void OnDisable()
        {
            _inventory.Changed -= OnInventoryChanged;
            _items.Taken -= OnItemTaken;
            _melee.Swung -= OnMeleeSwung;
            _bombs.BombExploded -= OnBombExploded;
            foreach (Room room in _rooms)
            {
                if (room == null)
                    continue;
                room.PlayerEntered -= OnPlayerEntered;
                room.Cleared -= OnRoomCleared;
            }
        }

        // Start, not Awake: listeners of FloorBuilt have subscribed and the player's components are ready.
        private void Start()
        {
            RememberCounts();
            BuildRooms();
            for (int i = 0; i < _rooms.Count; i++)
            {
                _rooms[i].PlayerEntered += OnPlayerEntered;
                _rooms[i].Cleared += OnRoomCleared;
                if (i < _rooms.Count - 1)
                    Exit(i).Close();
                if (_config.Lessons[i].PassiveEnemies)
                    MakePassive(_rooms[i]);
            }
        }

        private void Update()
        {
            if (_progress == null)
                return;

            if (_ranged.TriggerHeld)
                Achieve(TutorialGoal.Fired);
            if ((PlanarMath.Flatten(_health.transform.position) - _startPosition).sqrMagnitude >= _config.MoveDistance * _config.MoveDistance)
                Achieve(TutorialGoal.Moved);

            ApplyStartHealth();
            _progress.Tick(Time.deltaTime, _config.ReadDuration);
            if (_progress.StepIndex != _shownStep)
                ShowHint();
        }

        /// <summary>One cell per lesson, west to east, each connected to the next.</summary>
        private void BuildRooms()
        {
            var placed = new List<PlacedRoom>();
            var connections = new List<RoomConnection>();
            var templates = new List<Room>();
            for (int i = 0; i < _config.Lessons.Count; i++)
            {
                TutorialConfig.Lesson lesson = _config.Lessons[i];
                placed.Add(new PlacedRoom(i, new Vector2Int(i, 0), Vector2Int.one, lesson.Type));
                templates.Add(lesson.Room);
                if (i > 0)
                    connections.Add(new RoomConnection(i - 1, i, new Vector2Int(i - 1, 0), DoorSide.East));
            }
            _floor.Assemble(new FloorLayout(0, placed, connections), templates);
            _rooms.AddRange(_floor.Rooms);
        }

        private Door Exit(int room) => _rooms[room].FindDoor(Vector2Int.zero, DoorSide.East);

        private static void MakePassive(Room room)
        {
            foreach (Health enemy in room.Enemies)
            {
                foreach (IEnemyBehaviour behaviour in enemy.GetComponents<IEnemyBehaviour>())
                    ((MonoBehaviour)behaviour).enabled = false;
                if (enemy.TryGetComponent(out ContactDamage contact))
                    contact.enabled = false;
                // Nothing brakes it any more, so the player would push it around.
                if (enemy.TryGetComponent(out Rigidbody body))
                    body.constraints = RigidbodyConstraints.FreezeAll;
            }
        }

        private void OnPlayerEntered(Room room, Transform _) => StartLesson(_rooms.IndexOf(room));

        private void OnRoomCleared(Room room)
        {
            // An empty room is cleared just before PlayerEntered.
            int index = _rooms.IndexOf(room);
            StartLesson(index);
            if (index != CurrentLesson)
                return;

            Achieve(TutorialGoal.RoomCleared);
            UpdateExit(); // Clearing opened every door, also one that has to wait for the rest of the lesson.
        }

        /// <summary>Does nothing for a room the player only comes back to.</summary>
        private void StartLesson(int index)
        {
            if (index <= CurrentLesson)
                return;

            CurrentLesson = index;
            TutorialConfig.Lesson lesson = _config.Lessons[index];
            var goals = new List<TutorialGoal>();
            foreach (TutorialConfig.Step step in lesson.Steps)
                goals.Add(step.Goal);
            _progress = new TutorialProgress(goals);

            _startPosition = PlanarMath.Flatten(_health.transform.position);
            _startHealth = lesson.StartHealth;
            _intactObstacles = CountObstacles();
            _inventory.AddCoins(Mathf.Max(0, lesson.StartCoins - _inventory.Coins));
            UpdateExit();
            ShowHint();
        }

        /// <summary>Tries again on the next frame if the player is still invulnerable from a real hit.</summary>
        private void ApplyStartHealth()
        {
            if (_startHealth <= 0)
                return;

            int excess = _health.Current - _startHealth;
            if (excess > 0 && !_health.TryTakeDamage(new DamageInfo(excess, Vector3.zero, 0f, null)))
                return;
            _health.Heal(-excess);
            _startHealth = 0;
        }

        private void Achieve(TutorialGoal goal)
        {
            if (_progress != null && _progress.Achieve(goal))
                UpdateExit();
        }

        private void UpdateExit()
        {
            // During a fight the room itself keeps its doors closed; the last room has no exit.
            if (CurrentLesson >= _rooms.Count - 1 || _rooms[CurrentLesson].State == Room.RoomState.Active)
                return;

            if (_progress.IsLessonDone)
                Exit(CurrentLesson).Open();
            else
                Exit(CurrentLesson).Close();
        }

        private void ShowHint()
        {
            _shownStep = _progress.StepIndex;
            IReadOnlyList<TutorialConfig.Step> steps = _config.Lessons[CurrentLesson].Steps;
            HintChanged?.Invoke(_shownStep < steps.Count ? steps[_shownStep].Text : "");
        }

        private void OnMeleeSwung(Vector3 _) => Achieve(TutorialGoal.MeleeSwung);

        private void OnItemTaken(ItemDefinition _) => Achieve(TutorialGoal.ItemTaken);

        /// <summary>Potions, bombs and coins only ever get fewer by drinking, throwing and buying.</summary>
        private void OnInventoryChanged()
        {
            bool drank = _inventory.Potions < _potionCount;
            bool threw = _inventory.Bombs < _bombCount;
            bool bought = _inventory.Coins < _coinCount;
            RememberCounts();
            if (drank)
                Achieve(TutorialGoal.PotionDrunk);
            if (threw)
                Achieve(TutorialGoal.BombThrown);
            if (bought)
                Achieve(TutorialGoal.UpgradeBought);
        }

        private void RememberCounts()
        {
            _potionCount = _inventory.Potions;
            _bombCount = _inventory.Bombs;
            _coinCount = _inventory.Coins;
        }

        private void OnBombExploded()
        {
            // The obstacles hit are already gone, or inactive until the end of the frame.
            if (CurrentLesson < 0 || _intactObstacles == 0)
                return;
            if (CountObstacles() < _intactObstacles)
                Achieve(TutorialGoal.ObstacleBroken);
            else if (_inventory.Bombs == 0)
                Instantiate(_roomConfig.BombPickupPrefab, _rooms[CurrentLesson].DropPoint, Quaternion.identity, _rooms[CurrentLesson].transform);
        }

        private int CountObstacles() => _rooms[CurrentLesson].GetComponentsInChildren<DestructibleObstacle>().Length;
    }
}
