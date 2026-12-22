using System.Collections.Generic;
using Game.Rooms;
using UnityEngine;

namespace Game.Dungeon
{
    /// <summary>The room templates a floor is built from. Filled by Game → Rooms → Rebuild Room Prefabs.</summary>
    [CreateAssetMenu(menuName = "Game/Room Catalog", fileName = "RoomCatalog")]
    public sealed class RoomCatalog : ScriptableObject
    {
        [SerializeField] private Room[] _startRooms = System.Array.Empty<Room>();
        [SerializeField] private Room[] _combatRooms = System.Array.Empty<Room>();
        [SerializeField] private Room[] _bossRooms = System.Array.Empty<Room>();
        [SerializeField] private Room[] _choiceRooms = System.Array.Empty<Room>();
        [SerializeField] private Room[] _forgeRooms = System.Array.Empty<Room>();

        public IReadOnlyList<Room> StartRooms => _startRooms;
        public IReadOnlyList<Room> CombatRooms => _combatRooms;
        public bool HasBossRoom => _bossRooms.Length > 0;
        public bool HasRoom(RoomType type) => RoomsOf(type).Length > 0;

        public bool HasCombatRoom(Vector2Int size, int floor)
        {
            foreach (Room room in _combatRooms)
            {
                if (room.Cells == size && room.AppearsOn(floor))
                    return true;
            }
            return false;
        }

        /// <summary>A random template of the given type and size for this floor (null if none).</summary>
        /// <param name="laterRoomWeight">How much likelier rooms that don't exist on floor 1 are than the others.</param>
        public Room Pick(RoomType type, Vector2Int size, System.Random random, int floor = 1, int laterRoomWeight = 1)
        {
            return PickFrom(RoomsOf(type), size, random, floor, laterRoomWeight);
        }

        /// <summary>A random boss room out of <paramref name="allowed"/>, or out of the whole catalog if none of those fits.</summary>
        public Room PickBoss(IReadOnlyList<Room> allowed, Vector2Int size, System.Random random, int floor)
        {
            Room room = PickFrom(allowed, size, random, floor, 1);
            return room != null ? room : Pick(RoomType.Boss, size, random, floor);
        }

        private static Room PickFrom(IReadOnlyList<Room> source, Vector2Int size, System.Random random, int floor, int laterRoomWeight)
        {
            var matches = new List<Room>();
            foreach (Room room in source)
            {
                if (room == null || room.Cells != size || !room.AppearsOn(floor))
                    continue;

                int entries = room.FirstFloor > 1 ? laterRoomWeight : 1;
                for (int i = 0; i < entries; i++)
                    matches.Add(room);
            }
            return matches.Count > 0 ? matches[random.Next(matches.Count)] : null;
        }

        private Room[] RoomsOf(RoomType type)
        {
            switch (type)
            {
                case RoomType.Start: return _startRooms;
                case RoomType.Boss: return _bossRooms;
                case RoomType.Choice: return _choiceRooms;
                case RoomType.Forge: return _forgeRooms;
                default: return _combatRooms;
            }
        }
    }
}
