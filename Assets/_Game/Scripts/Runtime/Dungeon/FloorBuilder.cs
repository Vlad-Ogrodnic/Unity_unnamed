using System;
using System.Collections.Generic;
using Game.CameraRig;
using Game.Rooms;
using UnityEngine;

namespace Game.Dungeon
{
    /// <summary>
    /// Generates a floor layout, instantiates a matching template for every room, connects the
    /// doors, registers the rooms with the camera and puts the player in the start room.
    /// </summary>
    public sealed class FloorBuilder : MonoBehaviour
    {
        [SerializeField] private FloorGenerationConfig _config;
        [SerializeField] private RoomCatalog _catalog;
        [SerializeField] private RoomCameraRig _cameraRig;
        [SerializeField] private Transform _player;

        [Tooltip("Off when something else puts the floor together (the tutorial calls Assemble).")]
        [SerializeField] private bool _buildOnStart = true;

        [Tooltip("Seed of the last generated floor (read-only; copy it into the config's Fixed Seed to replay a floor).")]
        [SerializeField] private int _lastSeed;

        private readonly List<Room> _rooms = new List<Room>();
        private int? _startSeed;
        private int _startFloor = 1;

        /// <summary>Raised after a floor is built. Rooms are listed in the same order as the layout's rooms.</summary>
        public event Action<FloorLayout, IReadOnlyList<Room>> FloorBuilt;

        public FloorLayout Layout { get; private set; }
        public IReadOnlyList<Room> Rooms => _rooms;

        private void Start()
        {
            if (_buildOnStart)
                Build(_startSeed ?? (_config.FixedSeed != 0 ? _config.FixedSeed : NewSeed()), _startFloor);
        }

        /// <summary>The first floor to build, instead of a new floor 1. Call it before Start.</summary>
        public void StartWith(int seed, int floor)
        {
            _startSeed = seed;
            _startFloor = floor;
        }

        /// <summary>A fresh random seed for the next floor.</summary>
        public int NewSeed() => Environment.TickCount ^ (_lastSeed * 31 + 17);

        /// <summary>Removes the current floor (if any) and builds a new one, with the player in its start room.</summary>
        /// <param name="floor">Which floor of the run it is (1-based); decides which rooms and bosses it may have.</param>
        public void Build(int seed, int floor = 1)
        {
            _lastSeed = seed;
            var shapes = new List<FloorGenerationConfig.ShapeWeight>();
            foreach (FloorGenerationConfig.ShapeWeight shape in _config.Shapes)
            {
                if (shape.Weight > 0f && _catalog.HasCombatRoom(shape.Size, floor))
                    shapes.Add(shape);
            }

            var specialRooms = new List<RoomType>();
            foreach (RoomType type in _config.SpecialRooms)
            {
                if (_catalog.HasRoom(type))
                    specialRooms.Add(type);
            }

            FloorLayout layout = FloorLayoutGenerator.Generate(seed, _config.CombatRoomCount, shapes, _config.AddBossRoom && _catalog.HasBossRoom, specialRooms);
            var random = new System.Random(seed);

            var templates = new List<Room>();
            foreach (PlacedRoom placed in layout.Rooms)
            {
                templates.Add(placed.Type == RoomType.Boss
                    ? _catalog.PickBoss(_config.BossRoomsFor(floor), placed.Size, random, floor)
                    : _catalog.Pick(placed.Type, placed.Size, random, floor, _config.LaterRoomWeight));
            }
            Assemble(layout, templates);
        }

        /// <summary>Removes the current floor (if any) and puts up the given one, with the player in its first room.</summary>
        /// <param name="templates">The room prefab for each of the layout's rooms, in the same order.</param>
        public void Assemble(FloorLayout layout, IReadOnlyList<Room> templates)
        {
            foreach (Room old in _rooms)
            {
                if (old != null)
                    Destroy(old.gameObject);
            }
            _rooms.Clear();
            _cameraRig.ResetRoom();

            Layout = layout;
            foreach (PlacedRoom placed in Layout.Rooms)
            {
                Room template = templates[placed.Index];
                Vector3 position = new Vector3(
                    (placed.Origin.x + placed.Size.x * 0.5f) * RoomGrid.CellSize.x,
                    0f,
                    (placed.Origin.y + placed.Size.y * 0.5f) * RoomGrid.CellSize.y);
                Room room = Instantiate(template, position, Quaternion.identity, transform);
                room.name = $"{template.name} #{placed.Index}";
                _rooms.Add(room);
            }

            foreach (RoomConnection connection in Layout.Connections)
            {
                // Both sides of a special room's door are marked, so the player sees it coming and going.
                Door.DoorLead lead = LeadOf(Layout.Rooms[connection.RoomA].Type);
                if (lead == Door.DoorLead.Normal)
                    lead = LeadOf(Layout.Rooms[connection.RoomB].Type);
                ConnectSide(connection.RoomA, connection.CellA, connection.SideA, lead);
                ConnectSide(connection.RoomB, connection.CellB, connection.SideB, lead);
            }

            foreach (Room room in _rooms)
                _cameraRig.Register(room);

            MovePlayer(_rooms[0].transform.position);

            FloorBuilt?.Invoke(Layout, _rooms);
        }

        public void MovePlayer(Vector3 position)
        {
            if (_player.TryGetComponent(out Rigidbody body))
                body.position = position;
            _player.position = position;
        }

        private void ConnectSide(int roomIndex, Vector2Int cell, DoorSide side, Door.DoorLead leadsTo)
        {
            PlacedRoom placed = Layout.Rooms[roomIndex];
            Door door = _rooms[roomIndex].FindDoor(cell - placed.Origin, side);
            door.Connect(leadsTo);
        }

        private static Door.DoorLead LeadOf(RoomType type)
        {
            switch (type)
            {
                case RoomType.Boss: return Door.DoorLead.Boss;
                case RoomType.Choice: return Door.DoorLead.Treasure;
                case RoomType.Forge: return Door.DoorLead.Forge;
                default: return Door.DoorLead.Normal;
            }
        }
    }
}
