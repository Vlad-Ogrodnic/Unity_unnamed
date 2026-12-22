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

        public bool HasCombatRoom(Vector2Int size)
        {
            foreach (Room room in _combatRooms)
            {
                if (room.Cells == size)
                    return true;
            }
            return false;
        }

        /// <summary>A random template of the given type and size (null if none).</summary>
        public Room Pick(RoomType type, Vector2Int size, System.Random random)
        {
            return PickFrom(RoomsOf(type), size, random);
        }

        /// <summary>A random boss room out of <paramref name="allowed"/>, or out of the whole catalog if none of those fits.</summary>
        public Room PickBoss(IReadOnlyList<Room> allowed, Vector2Int size, System.Random random)
        {
            Room room = PickFrom(allowed, size, random);
            return room != null ? room : Pick(RoomType.Boss, size, random);
        }

        private static Room PickFrom(IReadOnlyList<Room> source, Vector2Int size, System.Random random)
        {
            var matches = new List<Room>();
            foreach (Room room in source)
            {
                if (room != null && room.Cells == size)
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
