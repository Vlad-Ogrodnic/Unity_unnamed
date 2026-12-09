using System.Collections.Generic;
using Game.Core;
using Game.Dungeon;
using Game.Enemies;
using Game.Rooms;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>The boss's health bar (GDD ch. 10): shown while the player fights the boss, hidden otherwise.</summary>
    public sealed class BossHealthBar : MonoBehaviour
    {
        [SerializeField] private FloorBuilder _floor;
        [SerializeField] private GameObject _panel;
        [SerializeField] private Image _fill;
        [SerializeField] private Text _label;

        private Room _bossRoom;
        private Health _boss;

        private void OnEnable() => _floor.FloorBuilt += OnFloorBuilt;

        private void OnDisable()
        {
            _floor.FloorBuilt -= OnFloorBuilt;
            Unhook();
        }

        private void Start() => _panel.SetActive(false);

        private void OnFloorBuilt(FloorLayout layout, IReadOnlyList<Room> rooms)
        {
            Unhook();
            _panel.SetActive(false);
            for (int i = 0; i < layout.Rooms.Count; i++)
            {
                if (layout.Rooms[i].Type != RoomType.Boss)
                    continue;
                _bossRoom = rooms[i];
                foreach (Health enemy in _bossRoom.Enemies)
                {
                    if (enemy.TryGetComponent(out WardenBehaviour warden))
                    {
                        _boss = enemy;
                        _label.text = warden.DisplayName.ToUpperInvariant();
                    }
                }
            }
            if (_bossRoom == null || _boss == null)
                return;
            _bossRoom.PlayerEntered += OnBossRoomEntered;
            _boss.Damaged += OnBossDamaged;
            _boss.Died += OnBossDied;
        }

        private void OnBossRoomEntered(Room room, Transform _)
        {
            if (_boss.IsDead)
                return;
            _panel.SetActive(true);
            Refresh();
        }

        private void OnBossDamaged(DamageInfo _) => Refresh();

        private void OnBossDied() => _panel.SetActive(false);

        // The fill image is pivoted on its left edge; scaling it shows the remaining health.
        private void Refresh() => _fill.rectTransform.localScale = new Vector3((float)_boss.Current / _boss.Max, 1f, 1f);

        private void Unhook()
        {
            if (_bossRoom != null)
                _bossRoom.PlayerEntered -= OnBossRoomEntered;
            if (_boss != null)
            {
                _boss.Damaged -= OnBossDamaged;
                _boss.Died -= OnBossDied;
            }
            _bossRoom = null;
            _boss = null;
        }
    }
}
