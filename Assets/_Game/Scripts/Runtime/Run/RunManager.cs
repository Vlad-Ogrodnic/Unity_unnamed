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

        /// <summary>Index of the room with the stairs, -1 while there are none.</summary>
        public int StairsRoom { get; private set; } = -1;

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
                room.Restored += OnRoomRestored;
            }
            FloorStarted?.Invoke(CurrentFloor);
        }

        private void OnPlayerEntered(Room room, Transform _) => _lastVisited = room;

        private void OnRoomCleared(Room room)
        {
            if (!CountCleared(room))
                return;
            PlaceStairs(_lastVisited != null ? _lastVisited : room);
            FloorCompleted?.Invoke();
        }

        // Its stairs, if any, come from RestoreStairs.
        private void OnRoomRestored(Room room) => CountCleared(room);

        /// <summary>True if this room completed the floor.</summary>
        private bool CountCleared(Room room)
        {
            RoomType type = _layout.Rooms[_rooms.IndexOf(room)].Type;
            return type == RoomType.Boss ? _progress.BossDefeated()
                : type == RoomType.Combat && _progress.CombatRoomCleared();
        }

        private void PlaceStairs(Room at)
        {
            StairsRoom = _rooms.IndexOf(at);
            _stairs = Instantiate(_config.StairsPrefab, at.DropPoint, Quaternion.identity, at.transform);
            _stairs.Used += OnStairsUsed;
        }

        /// <summary>For continuing a saved run, once its cleared rooms are restored.</summary>
        public void RestoreStairs(int room) => PlaceStairs(_rooms[room]);

        /// <summary>For continuing a saved run. Call it before the first floor is built.</summary>
        public void ContinueFrom(int floor) => CurrentFloor = floor;

        /// <summary>Starts a new floor with this number.</summary>
        public void GoToFloor(int floor)
        {
            CurrentFloor = floor;
            _floor.Build(_floor.NewSeed(), floor);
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

            GoToFloor(CurrentFloor + 1);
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
                room.Restored -= OnRoomRestored;
            }
            if (_stairs != null)
                _stairs.Used -= OnStairsUsed;
            _stairs = null;
            StairsRoom = -1;
            _lastVisited = null;
        }
    }
}
