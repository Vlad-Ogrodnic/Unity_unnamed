using UnityEngine;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using Game.Core;
using Game.Dungeon;
using Game.Economy;
using Game.Feedback;
using Game.Items;
using Game.Player;
using Game.Rooms;
using Game.Run;
using UnityEngine.InputSystem;
#endif

namespace Game.Playtest
{
    /// <summary>
    /// Shortcuts for playtesting (F1): jump to any floor, boss or room, take items, never die. Only in the Editor
    /// and in development builds; players never see it, so it uses Unity's plain debug UI.
    /// </summary>
    public sealed class PlaytestMenu : MonoBehaviour
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private const float DesignHeight = 720f;
        private const float InsideDoor = 1.5f;
        private const int CoinsGiven = 50;

        [SerializeField] private RunManager _run;
        [SerializeField] private FloorBuilder _floor;
        [SerializeField] private RoomCatalog _rooms;
        [SerializeField] private ItemCatalog _items;
        [SerializeField] private ForgeUpgrade[] _upgrades = Array.Empty<ForgeUpgrade>();
        [SerializeField] private Health _player;

        private PlayerItems _playerItems;
        private PlayerUpgrades _playerUpgrades;
        private PlayerInventory _inventory;
        private Vector2 _scroll;
        private bool _isOpen;
        private bool _immortal;

        private void Awake()
        {
            _playerItems = _player.GetComponent<PlayerItems>();
            _playerUpgrades = _player.GetComponent<PlayerUpgrades>();
            _inventory = _player.GetComponent<PlayerInventory>();
        }

        private void OnEnable() => _player.Damaged += OnPlayerDamaged;

        private void OnDisable()
        {
            _player.Damaged -= OnPlayerDamaged;
            SetOpen(false);
        }

        private void OnPlayerDamaged(DamageInfo _)
        {
            if (_immortal)
                _player.Heal(_player.Max);
        }

        private void SetOpen(bool open)
        {
            _isOpen = open;
            if (open)
                GameTime.Freeze(this);
            else
                GameTime.Release(this);
        }

        // Read directly, not through PlayerInputReader: it isn't a control of the game and must not be rebindable.
        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame && !_run.HasEnded)
                SetOpen(!_isOpen);
        }

        private void OnGUI()
        {
            if (!_isOpen)
                return;

            float scale = Screen.height / DesignHeight;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;
            GUILayout.BeginArea(new Rect(20f, 20f, width - 40f, DesignHeight - 40f), GUI.skin.window);
            GUILayout.Label($"PLAYTEST MENU (F1 closes)   Floor {_run.CurrentFloor} / {_run.FloorCount}");
            _scroll = GUILayout.BeginScrollView(_scroll);
            DrawPlaces();
            DrawPlayer();
            DrawItems();
            DrawRooms();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private void DrawPlaces()
        {
            GUILayout.BeginHorizontal();
            for (int floor = 1; floor <= _run.FloorCount; floor++)
            {
                if (GUILayout.Button($"Floor {floor}"))
                    GoTo(floor, RoomType.Start);
                if (GUILayout.Button($"Boss {floor}"))
                    GoTo(floor, RoomType.Boss);
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Treasure room"))
                EnterRoom(RoomType.Choice);
            if (GUILayout.Button("Forge"))
                EnterRoom(RoomType.Forge);
            if (GUILayout.Button("Boss of this floor"))
                EnterRoom(RoomType.Boss);
            if (GUILayout.Button("Kill enemies in the room"))
                KillEnemies();
            if (GUILayout.Button("Restart run"))
                SceneLoader.ReloadCurrent();
            GUILayout.EndHorizontal();
        }

        private void DrawPlayer()
        {
            GUILayout.BeginHorizontal();
            _immortal = GUILayout.Toggle(_immortal, "Can't die");
            bool numbers = FeedbackSettings.ShowDamageNumbers;
            if (GUILayout.Toggle(numbers, "Damage numbers") != numbers)
                FeedbackSettings.ShowDamageNumbers = !numbers;
            if (GUILayout.Button("Full HP"))
                _player.Heal(_player.Max);
            if (GUILayout.Button($"+{CoinsGiven} coins"))
                _inventory.AddCoins(CoinsGiven);
            if (GUILayout.Button("+1 potion"))
                _inventory.TryAddPotions(1);
            if (GUILayout.Button("+1 bomb"))
                _inventory.TryAddBombs(1);
            GUILayout.EndHorizontal();
        }

        private void DrawItems()
        {
            GUILayout.Label("Take an item (each once)");
            int column = 0;
            GUILayout.BeginHorizontal();
            foreach (ItemDefinition item in _items.Items)
            {
                NextColumn(ref column, 5);
                GUI.enabled = !Owns(item);
                if (GUILayout.Button(item.DisplayName, GUILayout.Width(200f)))
                    _playerItems.Take(item);
                GUI.enabled = true;
            }
            GUILayout.EndHorizontal();

            GUILayout.Label("Free Forge upgrades");
            GUILayout.BeginHorizontal();
            foreach (ForgeUpgrade upgrade in _upgrades)
            {
                if (GUILayout.Button(upgrade.DisplayName))
                {
                    _playerUpgrades.Restore(upgrade, 1);
                    _player.Heal(upgrade.HealAmount);
                    _inventory.TryAddPotions(upgrade.Potions);
                }
            }
            GUILayout.EndHorizontal();
        }

        private void DrawRooms()
        {
            GUILayout.Label("Try one combat room (replaces the current floor)");
            int column = 0;
            GUILayout.BeginHorizontal();
            foreach (Room room in _rooms.CombatRooms)
            {
                NextColumn(ref column, 6);
                if (GUILayout.Button(room.name.Replace("Room_", ""), GUILayout.Width(170f)))
                    TryRoom(room);
            }
            GUILayout.EndHorizontal();
        }

        private static void NextColumn(ref int column, int columns)
        {
            if (column == columns)
            {
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                column = 0;
            }
            column++;
        }

        private bool Owns(ItemDefinition item)
        {
            foreach (ItemDefinition owned in _playerItems.Owned)
            {
                if (owned == item)
                    return true;
            }
            return false;
        }

        private void GoTo(int floor, RoomType type)
        {
            _run.GoToFloor(floor);
            EnterRoom(type);
        }

        private void EnterRoom(RoomType type)
        {
            foreach (PlacedRoom placed in _floor.Layout.Rooms)
            {
                if (placed.Type != type)
                    continue;
                if (type != RoomType.Start)
                    _floor.MovePlayer(BesideDoor(_floor.Rooms[placed.Index]));
                SetOpen(false);
                return;
            }
        }

        private void TryRoom(Room template)
        {
            var placed = new List<PlacedRoom>
            {
                new PlacedRoom(0, Vector2Int.zero, Vector2Int.one, RoomType.Start),
                new PlacedRoom(1, Vector2Int.right, template.Cells, RoomType.Combat)
            };
            var connections = new List<RoomConnection> { new RoomConnection(0, 1, Vector2Int.zero, DoorSide.East) };
            _floor.Assemble(new FloorLayout(_floor.NewSeed(), placed, connections), new[] { _rooms.StartRooms[0], template });
            _floor.MovePlayer(BesideDoor(_floor.Rooms[1]));
            SetOpen(false);
        }

        // As if the player had just walked in.
        private static Vector3 BesideDoor(Room room)
        {
            Bounds inside = room.PlayArea;
            inside.Expand(new Vector3(-InsideDoor * 2f, 0f, -InsideDoor * 2f));
            foreach (Door door in room.Doors)
            {
                if (door.IsConnected)
                    return inside.ClosestPoint(door.transform.position);
            }
            return room.DropPoint;
        }

        private void KillEnemies()
        {
            foreach (Room room in _floor.Rooms)
            {
                if (room.State != Room.RoomState.Active)
                    continue;
                // The list grows meanwhile if a dying enemy leaves others behind.
                for (int i = 0; i < room.Enemies.Count; i++)
                    room.Enemies[i].Kill();
            }
            SetOpen(false);
        }
#endif
    }
}
