using System;
using System.Collections.Generic;
using Game.Rooms;
using UnityEngine;

namespace Game.Dungeon
{
    /// <summary>How floors are generated (GDD ch. 2, Structura unui etaj).</summary>
    [CreateAssetMenu(menuName = "Game/Floor Generation Config", fileName = "FloorGenerationConfig")]
    public sealed class FloorGenerationConfig : ScriptableObject
    {
        [Serializable]
        public struct ShapeWeight
        {
            [Tooltip("Room size in cells: 1x1, 2x1, 1x2 or 2x2.")]
            public Vector2Int Size;

            [Min(0f)] public float Weight;
        }

        [Serializable]
        public struct FloorBosses
        {
            [Tooltip("Boss rooms this floor may have; one is picked at random.")]
            public Room[] Rooms;
        }

        [Tooltip("Combat rooms per floor (the start room comes on top).")]
        [SerializeField, Min(1)] private int _combatRoomCount = 8;

        [Tooltip("How often each room size is picked. Sizes without templates are skipped.")]
        [SerializeField] private ShapeWeight[] _shapes =
        {
            new ShapeWeight { Size = new Vector2Int(1, 1), Weight = 6f },
            new ShapeWeight { Size = new Vector2Int(2, 1), Weight = 2f },
            new ShapeWeight { Size = new Vector2Int(1, 2), Weight = 1f },
            new ShapeWeight { Size = new Vector2Int(2, 2), Weight = 1f },
        };

        [Tooltip("Rooms that only appear from floor 2 or 3 on are this many times likelier than the others, so later floors feel different.")]
        [SerializeField, Min(1)] private int _laterRoomWeight = 3;

        [Tooltip("0 = a new random floor every time. Any other value always gives the same floor (for debugging).")]
        [SerializeField] private int _fixedSeed;

        [Tooltip("Add a boss room (GDD ch. 2). Off only for test scenes without a boss template.")]
        [SerializeField] private bool _addBossRoom = true;

        [Tooltip("Boss rooms per floor (first entry = floor 1). A missing or empty entry = any boss room of the catalog.")]
        [SerializeField] private FloorBosses[] _bossesPerFloor = Array.Empty<FloorBosses>();

        [Tooltip("Rooms guaranteed on every floor besides combat rooms and the boss (GDD ch. 2). Skipped without a template.")]
        [SerializeField] private RoomType[] _specialRooms = { RoomType.Choice, RoomType.Forge };

        public RoomType[] SpecialRooms => _specialRooms;
        public int CombatRoomCount => _combatRoomCount;
        public bool AddBossRoom => _addBossRoom;
        public ShapeWeight[] Shapes => _shapes;
        public int LaterRoomWeight => _laterRoomWeight;
        public int FixedSeed => _fixedSeed;

        /// <summary>Boss rooms allowed on a floor (1-based). Empty = no restriction.</summary>
        public IReadOnlyList<Room> BossRoomsFor(int floor)
        {
            int index = floor - 1;
            return index >= 0 && index < _bossesPerFloor.Length && _bossesPerFloor[index].Rooms != null
                ? _bossesPerFloor[index].Rooms
                : Array.Empty<Room>();
        }
    }
}
