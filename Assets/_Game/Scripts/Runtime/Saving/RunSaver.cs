using System;
using System.Collections.Generic;
using Game.Combat;
using Game.Core;
using Game.Dungeon;
using Game.Economy;
using Game.Items;
using Game.Player;
using Game.Rooms;
using Game.Run;
using UnityEngine;

namespace Game.Saving
{
    /// <summary>
    /// Saves the run by itself whenever something worth keeping changes, and puts it back when it is continued.
    /// A fight left halfway starts over, but with the HP, potions and bombs the player had left, so quitting
    /// doesn't undo a bad fight. The save is deleted when the run ends.
    /// Runs late: its Start needs the floor built by <see cref="FloorBuilder"/>.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class RunSaver : MonoBehaviour
    {
        [SerializeField] private RunManager _run;
        [SerializeField] private FloorBuilder _floor;
        [SerializeField] private RunStats _stats;

        [Header("Player")]
        [SerializeField] private Health _health;
        [SerializeField] private PlayerInventory _inventory;
        [SerializeField] private PlayerItems _items;
        [SerializeField] private PlayerUpgrades _upgrades;

        [Header("What saved names stand for")]
        [SerializeField] private ItemCatalog _itemCatalog;
        [SerializeField] private ForgeUpgrade[] _upgradeCatalog = Array.Empty<ForgeUpgrade>();
        [SerializeField] private RoomConfig _roomConfig;

        private readonly List<Room> _rooms = new List<Room>();
        private readonly List<DestructibleObstacle[]> _obstacles = new List<DestructibleObstacle[]>();
        private RunSave _toContinue;
        private Vector3 _safePosition;
        private bool _changed;

        private void Awake()
        {
            _toContinue = SaveSession.TakeSave();
            if (_toContinue == null)
                return;
            _run.ContinueFrom(_toContinue.Floor);
            _floor.StartWith(_toContinue.Seed, _toContinue.Floor);
        }

        private void Start()
        {
            if (!SaveSession.HasSlot)
            {
                enabled = false;
                return;
            }

            WatchFloor();
            if (_toContinue != null)
                Restore(_toContinue);
            _toContinue = null;

            _floor.FloorBuilt += OnFloorBuilt;
            _run.RunEnded += OnRunEnded;
            _run.FloorCompleted += MarkChanged;
            _health.Damaged += OnDamaged;
            _health.Healed += OnHealed;
            _inventory.Changed += MarkChanged;
            _items.Taken += OnItemTaken;
            _upgrades.Purchased += MarkChanged;
            MarkChanged();
        }

        private void OnDestroy()
        {
            ForgetFloor();
            _floor.FloorBuilt -= OnFloorBuilt;
            _run.RunEnded -= OnRunEnded;
            _run.FloorCompleted -= MarkChanged;
            _health.Damaged -= OnDamaged;
            _health.Healed -= OnHealed;
            _inventory.Changed -= MarkChanged;
            _items.Taken -= OnItemTaken;
            _upgrades.Purchased -= MarkChanged;
        }

        // Once per frame, after everything that happened in it.
        private void LateUpdate()
        {
            if (!_changed || _run.HasEnded)
                return;
            _changed = false;
            SaveSlots.Write(SaveSession.Slot, Capture());
        }

        private void MarkChanged() => _changed = true;

        private void OnDamaged(DamageInfo _) => MarkChanged();

        private void OnHealed(int _) => MarkChanged();

        private void OnItemTaken(ItemDefinition _) => MarkChanged();

        private void OnRoomEntered(Room room, Transform _) => MarkChanged();

        private void OnRoomCleared(Room _) => MarkChanged();

        private void OnRunEnded(bool _) => SaveSlots.Delete(SaveSession.Slot);

        private void OnFloorBuilt(FloorLayout _, IReadOnlyList<Room> __)
        {
            WatchFloor();
            MarkChanged();
        }

        private void WatchFloor()
        {
            ForgetFloor();
            _safePosition = _health.transform.position;
            foreach (Room room in _floor.Rooms)
            {
                room.PlayerEntered += OnRoomEntered;
                room.Cleared += OnRoomCleared;
                _rooms.Add(room);
                _obstacles.Add(room.GetComponentsInChildren<DestructibleObstacle>(true));
            }
        }

        private void ForgetFloor()
        {
            foreach (Room room in _rooms)
            {
                room.PlayerEntered -= OnRoomEntered;
                room.Cleared -= OnRoomCleared;
            }
            _rooms.Clear();
            _obstacles.Clear();
        }

        // ---------- Saving ----------

        private RunSave Capture()
        {
            var save = new RunSave
            {
                SavedAt = DateTime.UtcNow.Ticks,
                Floor = _run.CurrentFloor,
                Seed = _floor.Layout.Seed,
                StairsRoom = _run.StairsRoom,
                Health = _health.Current,
                Coins = _inventory.Coins,
                Potions = _inventory.Potions,
                Bombs = _inventory.Bombs,
                Seconds = (float)_stats.Duration.TotalSeconds,
                EnemiesDefeated = _stats.EnemiesDefeated,
                RoomsCleared = _stats.RoomsCleared,
                DamageDealt = _stats.DamageDealt
            };

            bool inFight = false;
            for (int i = 0; i < _rooms.Count; i++)
            {
                save.RoomNames.Add(NameOf(_rooms[i]));
                inFight |= _rooms[i].State == Room.RoomState.Active;
                if (_rooms[i].State != Room.RoomState.Unvisited)
                    save.Rooms.Add(CaptureRoom(i));
            }

            // A fight starts over from the door the player came through.
            if (!inFight)
                _safePosition = _health.transform.position;
            save.PlayerPosition = _safePosition;

            foreach (ItemDefinition item in _items.Owned)
                save.Items.Add(item.name);
            foreach (KeyValuePair<ForgeUpgrade, int> bought in _upgrades.Purchases)
                save.Upgrades.Add(new RunSave.BoughtUpgrade { Name = bought.Key.name, Times = bought.Value });
            return save;
        }

        private RunSave.VisitedRoom CaptureRoom(int index)
        {
            Room room = _rooms[index];
            var saved = new RunSave.VisitedRoom { Index = index, Cleared = room.State == Room.RoomState.Cleared };

            DestructibleObstacle[] obstacles = _obstacles[index];
            for (int i = 0; i < obstacles.Length; i++)
            {
                if (obstacles[i] == null || !obstacles[i].gameObject.activeSelf)
                    saved.BrokenObstacles.Add(i);
            }
            foreach (Pickup pickup in room.GetComponentsInChildren<Pickup>())
            {
                saved.Pickups.Add(new RunSave.DroppedPickup
                {
                    Kind = pickup.Kind,
                    Amount = pickup.Amount,
                    Position = pickup.transform.position
                });
            }
            if (room.TryGetComponent(out ChoiceRoom choice))
            {
                foreach (ItemDefinition item in choice.Offer)
                    saved.Offer.Add(item.name);
            }
            return saved;
        }

        /// <summary>Without the " #index" that <see cref="FloorBuilder"/> adds.</summary>
        private static string NameOf(Room room) => room.name.Split(' ')[0];

        // ---------- Continuing ----------

        private void Restore(RunSave save)
        {
            // First what raises the limits, then what they limit.
            foreach (string itemName in save.Items)
            {
                ItemDefinition item = FindItem(itemName);
                if (item != null)
                    _items.Restore(item);
            }
            foreach (RunSave.BoughtUpgrade bought in save.Upgrades)
            {
                ForgeUpgrade upgrade = Array.Find(_upgradeCatalog, u => u.name == bought.Name);
                if (upgrade != null)
                    _upgrades.Restore(upgrade, bought.Times);
            }
            _health.Restore(save.Health);
            _inventory.Restore(save.Coins, save.Potions, save.Bombs);
            _stats.Restore(save.Seconds, save.EnemiesDefeated, save.RoomsCleared, save.DamageDealt);

            if (!IsSameFloor(save))
                return;
            foreach (RunSave.VisitedRoom saved in save.Rooms)
                RestoreRoom(saved);
            if (save.StairsRoom >= 0)
                _run.RestoreStairs(save.StairsRoom);
            _floor.MovePlayer(save.PlayerPosition);
            _safePosition = save.PlayerPosition;
        }

        private bool IsSameFloor(RunSave save)
        {
            if (save.RoomNames.Count != _rooms.Count)
                return false;
            for (int i = 0; i < _rooms.Count; i++)
            {
                if (save.RoomNames[i] != NameOf(_rooms[i]))
                    return false;
            }
            return true;
        }

        private void RestoreRoom(RunSave.VisitedRoom saved)
        {
            Room room = _rooms[saved.Index];
            DestructibleObstacle[] obstacles = _obstacles[saved.Index];
            foreach (int broken in saved.BrokenObstacles)
            {
                if (broken < obstacles.Length)
                    Remove(obstacles[broken].gameObject);
            }

            foreach (Pickup placed in room.GetComponentsInChildren<Pickup>())
                Remove(placed.gameObject);
            foreach (RunSave.DroppedPickup dropped in saved.Pickups)
            {
                GameObject prefab = PrefabOf(dropped.Kind);
                if (prefab != null)
                    Instantiate(prefab, dropped.Position, Quaternion.identity, room.transform).GetComponent<Pickup>().SetAmount(dropped.Amount);
            }

            if (saved.Cleared && room.TryGetComponent(out ChoiceRoom choice))
            {
                var offer = new List<ItemDefinition>();
                foreach (string itemName in saved.Offer)
                {
                    ItemDefinition item = FindItem(itemName);
                    if (item != null)
                        offer.Add(item);
                }
                choice.Restore(offer);
            }
            if (saved.Cleared)
                room.RestoreCleared();
        }

        // Inactive right away; Destroy waits for the frame's end.
        private static void Remove(GameObject target)
        {
            target.SetActive(false);
            Destroy(target);
        }

        private ItemDefinition FindItem(string itemName)
        {
            foreach (ItemDefinition item in _itemCatalog.Items)
            {
                if (item.name == itemName)
                    return item;
            }
            return null;
        }

        private GameObject PrefabOf(PickupKind kind)
        {
            switch (kind)
            {
                case PickupKind.Potion: return _roomConfig.PotionPickupPrefab;
                case PickupKind.Bomb: return _roomConfig.BombPickupPrefab;
                default: return _roomConfig.CoinPickupPrefab;
            }
        }
    }
}
