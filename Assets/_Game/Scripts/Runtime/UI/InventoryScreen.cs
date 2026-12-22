using System.Collections.Generic;
using System.Text;
using Game.Combat;
using Game.Core;
using Game.Economy;
using Game.Items;
using Game.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// The inventory (GDD ch. 10): the items and Forge upgrades of this run and the player's current stats.
    /// Its key opens and closes it, Esc closes it too (<see cref="PauseMenu"/> asks it first). The game is paused meanwhile.
    /// </summary>
    public sealed class InventoryScreen : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private GameObject _panel;

        [Header("What it shows")]
        [SerializeField] private PlayerItems _items;
        [SerializeField] private PlayerUpgrades _upgrades;
        [SerializeField] private PlayerStats _stats;
        [SerializeField] private Health _health;
        [SerializeField] private PlayerConfig _playerConfig;
        [SerializeField] private RangedAttackConfig _rangedConfig;
        [SerializeField] private MeleeAttackConfig _meleeConfig;

        [Header("Parts")]
        [Tooltip("Copied for every item and upgrade.")]
        [SerializeField] private InventoryEntry _entryTemplate;
        [SerializeField] private Transform _itemList;
        [SerializeField] private Transform _upgradeList;
        [SerializeField] private GameObject _noItems;
        [SerializeField] private GameObject _noUpgrades;
        [SerializeField] private Text _statNames;
        [SerializeField] private Text _statValues;

        [Tooltip("Small text on the HUD with the key that opens it.")]
        [SerializeField] private Text _keyHint;

        [SerializeField] private Color _betterColor = new Color(0.5f, 0.95f, 0.5f);
        [SerializeField] private Color _worseColor = new Color(1f, 0.5f, 0.45f);

        private readonly List<InventoryEntry> _itemEntries = new List<InventoryEntry>();
        private readonly List<InventoryEntry> _upgradeEntries = new List<InventoryEntry>();
        private readonly StringBuilder _names = new StringBuilder();
        private readonly StringBuilder _values = new StringBuilder();

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            _panel.SetActive(false);
            _entryTemplate.gameObject.SetActive(false);
        }

        private void OnEnable() => _input.InventoryPressed += OnInventoryPressed;

        private void OnDisable()
        {
            _input.InventoryPressed -= OnInventoryPressed;
            Close();
        }

        private void Start() => _keyHint.text = $"{_input.GetKeyName(BindableAction.Inventory)}  Inventory";

        /// <summary>Returns false if it wasn't open.</summary>
        public bool Close()
        {
            if (!IsOpen)
                return false;
            IsOpen = false;
            _panel.SetActive(false);
            GameTime.Release(this);
            return true;
        }

        private void OnInventoryPressed()
        {
            // Not over another menu.
            if (Close() || GameTime.BlocksInput)
                return;
            IsOpen = true;
            Fill();
            _panel.SetActive(true);
            GameTime.Freeze(this);
        }

        private void Fill()
        {
            int count = 0;
            foreach (ItemDefinition item in _items.Owned)
                Entry(_itemEntries, _itemList, count++).Show(item.Icon, item.Color, item.DisplayName, item.Description);
            HideFrom(_itemEntries, count);
            _noItems.SetActive(count == 0);

            count = 0;
            foreach (KeyValuePair<ForgeUpgrade, int> purchase in _upgrades.Purchases)
            {
                ForgeUpgrade upgrade = purchase.Key;
                Entry(_upgradeEntries, _upgradeList, count++).Show(upgrade.Icon, upgrade.Color, $"{upgrade.DisplayName} x{purchase.Value}", upgrade.Description);
            }
            HideFrom(_upgradeEntries, count);
            _noUpgrades.SetActive(count == 0);

            FillStats();
        }

        private InventoryEntry Entry(List<InventoryEntry> entries, Transform list, int index)
        {
            if (index == entries.Count)
                entries.Add(Instantiate(_entryTemplate, list));
            entries[index].gameObject.SetActive(true);
            return entries[index];
        }

        private static void HideFrom(List<InventoryEntry> entries, int count)
        {
            for (int i = count; i < entries.Count; i++)
                entries[i].gameObject.SetActive(false);
        }

        private void FillStats()
        {
            _names.Clear();
            _values.Clear();
            ProjectileStats plain = _rangedConfig.BuildStats(null);
            ProjectileStats shot = _rangedConfig.BuildStats(_stats);

            AddStat("Max HP", _playerConfig.MaxHealth, _health.Max);
            AddStat("Movement speed", _playerConfig.MoveSpeed, StatType.MoveSpeed);
            AddStat("Ranged damage", plain.Damage, shot.Damage);
            AddStat("Shots per second", _rangedConfig.FireRate, StatType.FireRate);
            AddStat("Range", plain.Range, shot.Range);
            AddStat("Projectile speed", plain.Speed, shot.Speed);
            AddStat("Melee damage", _meleeConfig.Damage, _stats.EvaluateIntOr(StatType.MeleeDamage, _meleeConfig.Damage));
            AddStat("Melee reach", _meleeConfig.Range, StatType.MeleeRange);
            AddStat("Melee arc", _meleeConfig.ArcDegrees, StatType.MeleeArc);
            AddStat("Melee cooldown", _meleeConfig.Cooldown, StatType.MeleeCooldown, lowerIsBetter: true);

            _statNames.text = _names.ToString();
            _statValues.text = _values.ToString();
        }

        private void AddStat(string label, float baseValue, StatType stat, bool lowerIsBetter = false) =>
            AddStat(label, baseValue, _stats.Evaluate(stat, baseValue), lowerIsBetter);

        private void AddStat(string label, float baseValue, float value, bool lowerIsBetter = false)
        {
            _names.Append(label).Append('\n');
            string text = value.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
            if (Mathf.Approximately(value, baseValue))
            {
                _values.Append(text).Append('\n');
                return;
            }
            Color color = value > baseValue != lowerIsBetter ? _betterColor : _worseColor;
            _values.Append("<color=#").Append(ColorUtility.ToHtmlStringRGB(color)).Append('>').Append(text).Append("</color>\n");
        }
    }
}
