using System.Collections.Generic;
using Game.Dungeon;
using Game.Rooms;
using Game.Run;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>The sounds of the floor and the run: doors, stairs appearing, victory and death. One per scene.</summary>
    public sealed class RunSounds : MonoBehaviour
    {
        [SerializeField] private SoundBank _bank;
        [SerializeField] private FloorBuilder _floor;
        [SerializeField] private RunManager _run;

        private readonly List<Room> _rooms = new List<Room>();

        private void OnEnable()
        {
            _floor.FloorBuilt += OnFloorBuilt;
            _run.FloorCompleted += OnFloorCompleted;
            _run.RunEnded += OnRunEnded;
        }

        private void OnDisable()
        {
            _floor.FloorBuilt -= OnFloorBuilt;
            _run.FloorCompleted -= OnFloorCompleted;
            _run.RunEnded -= OnRunEnded;
            Unsubscribe();
        }

        // Doors opened while the floor is put together are already open by now, so they stay silent.
        private void OnFloorBuilt(FloorLayout layout, IReadOnlyList<Room> rooms)
        {
            Unsubscribe();
            _rooms.AddRange(rooms);
            foreach (Room room in _rooms)
            {
                room.FightStarted += OnFightStarted;
                foreach (Door door in room.Doors)
                    door.StateChanged += OnDoorChanged;
            }
        }

        private void Unsubscribe()
        {
            foreach (Room room in _rooms)
            {
                if (room == null)
                    continue;
                room.FightStarted -= OnFightStarted;
                foreach (Door door in room.Doors)
                    door.StateChanged -= OnDoorChanged;
            }
            _rooms.Clear();
        }

        private void OnFightStarted(Room _) => _bank.Play(SoundId.DoorsClose);

        // Opening is heard per door, so it also works for the tutorial's lessons. Closing isn't: the tutorial closes doors nobody sees yet.
        private void OnDoorChanged(Door.DoorState state)
        {
            if (state == Door.DoorState.Open)
                _bank.Play(SoundId.DoorsOpen);
        }

        private void OnFloorCompleted() => _bank.Play(SoundId.FloorComplete);

        private void OnRunEnded(bool victory) => _bank.Play(victory ? SoundId.Victory : SoundId.Death);
    }
}
