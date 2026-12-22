using System.Collections.Generic;
using Game.Core;
using Game.Dungeon;
using Game.Enemies;
using Game.Rooms;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>The boss's health bar (GDD ch. 10): shown while the player fights the boss, hidden otherwise.
    /// For a boss that can be shielded it also says whether it can be hurt now.</summary>
    public sealed class BossHealthBar : MonoBehaviour
    {
        [SerializeField] private FloorBuilder _floor;
        [SerializeField] private GameObject _panel;
        [SerializeField] private Image _fill;
        [SerializeField] private Text _label;

        [Tooltip("Colour of the bar while the boss can't be hurt.")]
        [SerializeField] private Color _shieldedColor = new Color(0.35f, 0.65f, 0.9f);


        private Room _bossRoom;
        private Health _boss;
        private IShielded _shield;
        private bool _shownShielded;
        private string _name;
        private Color _normalColor;

        private void Awake() => _normalColor = _fill.color;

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
                    if (enemy.TryGetComponent(out IBoss boss))
                    {
                        _boss = enemy;
                        _shield = enemy.GetComponent<IShielded>();
                        _name = boss.DisplayName.ToUpperInvariant();
                        ShowShield(_shield != null && _shield.IsShielded);
                    }
                }
            }
            if (_bossRoom == null || _boss == null)
                return;
            _bossRoom.PlayerEntered += OnBossRoomEntered;
            _boss.Damaged += OnBossDamaged;
            _boss.Died += OnBossDied;
        }

        private void Update()
        {
            if (_shield != null && _panel.activeSelf && _shield.IsShielded != _shownShielded)
                ShowShield(!_shownShielded);
        }

        private void ShowShield(bool shielded)
        {
            _shownShielded = shielded;
            _fill.color = shielded ? _shieldedColor : _normalColor;
            _label.text = _shield == null ? _name : _name + (shielded ? " - SHIELDED" : " - VULNERABLE!");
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
            _shield = null;
        }
    }
}
