using System;
using System.Collections.Generic;
using Game.Core;
using Game.Dungeon;
using Game.Rooms;
using UnityEngine;

namespace Game.Run
{
    /// <summary>
    /// The run: which floor we're on, when a floor is done (then stairs appear in the last room the
    /// player visited), moving to the next floor, and the end of the run (victory after the last
    /// floor, or the player's death). One per game scene.
    /// </summary>
    public sealed class RunManager : MonoBehaviour
    {
        [SerializeField] private RunConfig _config;
        [SerializeField] private FloorBuilder _floor;
        [SerializeField] private Health _player;

        private readonly List<Room> _rooms = new List<Room>();
        private FloorLayout _layout;
        private FloorProgress _progress;
        private Room _lastVisited;
        private Stairs _stairs;

        public int CurrentFloor { get; private set; } = 1;
        public int FloorCount => _config.FloorCount;
        public bool HasEnded { get; private set; }

        public event Action<int> FloorStarted;
        public event Action FloorCompleted;

        /// <summary>The run is over. True = victory, false = the player died.</summary>
        public event Action<bool> RunEnded;

        public RunConfig Config => _config;

        private void OnEnable()
        {
            _floor.FloorBuilt += OnFloorBuilt;
            _player.Died += OnPlayerDied;
        }

        private void OnDisable()
        {
            _floor.FloorBuilt -= OnFloorBuilt;
            _player.Died -= OnPlayerDied;
            Unsubscribe();
        }

        private void OnFloorBuilt(FloorLayout layout, IReadOnlyList<Room> rooms)
        {
            Unsubscribe();
            _layout = layout;
            _rooms.Clear();
            _rooms.AddRange(rooms);

            int combatRooms = 0;
            foreach (PlacedRoom placed in layout.Rooms)
            {
                if (placed.Type == RoomType.Combat)
                    combatRooms++;
            }
            _progress = new FloorProgress(combatRooms);

            foreach (Room room in _rooms)
            {
                room.PlayerEntered += OnPlayerEntered;
                room.Cleared += OnRoomCleared;
            }
            FloorStarted?.Invoke(CurrentFloor);
        }

        private void OnPlayerEntered(Room room, Transform _) => _lastVisited = room;

        private void OnRoomCleared(Room room)
        {
            RoomType type = _layout.Rooms[_rooms.IndexOf(room)].Type;
            bool completed = type == RoomType.Boss ? _progress.BossDefeated()
                : type == RoomType.Combat && _progress.CombatRoomCleared();
            if (!completed)
                return;

            Room at = _lastVisited != null ? _lastVisited : room;
            _stairs = Instantiate(_config.StairsPrefab, at.DropPoint, Quaternion.identity, at.transform);
            _stairs.Used += OnStairsUsed;
            FloorCompleted?.Invoke();
        }

        private void OnStairsUsed()
        {
            if (HasEnded)
                return;

            if (CurrentFloor >= _config.FloorCount)
            {
                End(true);
                return;
            }

            CurrentFloor++;
            _stairs = null;
            _floor.Build(_floor.NewSeed(), CurrentFloor);
        }

        private void OnPlayerDied() => End(false);

        private void End(bool victory)
        {
            if (HasEnded)
                return;
            HasEnded = true;
            RunEnded?.Invoke(victory);
        }

        private void Unsubscribe()
        {
            foreach (Room room in _rooms)
            {
                if (room == null)
                    continue;
                room.PlayerEntered -= OnPlayerEntered;
                room.Cleared -= OnRoomCleared;
            }
            if (_stairs != null)
                _stairs.Used -= OnStairsUsed;
            _lastVisited = null;
        }
    }
}
