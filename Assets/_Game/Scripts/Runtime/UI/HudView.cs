using System.Collections.Generic;
using Game.Core;
using Game.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// The player's HP as a segmented bar, plus potions, bombs and coins (GDD ch. 10). Only listens to events.
    /// The icon next to each counter is part of the scene. A counter flashes when a Forge purchase fails because of it.
    /// </summary>
    public sealed class HudView : MonoBehaviour
    {
        [SerializeField] private Health _health;
        [SerializeField] private PlayerInventory _inventory;
        [SerializeField] private PlayerUpgrades _upgrades;

        [Header("HP bar")]
        [Tooltip("Parent with a horizontal layout group.")]
        [SerializeField] private RectTransform _segments;

        [Tooltip("One HP; copied for every point of max HP.")]
        [SerializeField] private Image _segmentTemplate;

        [SerializeField] private Color _full = new Color(0.85f, 0.16f, 0.2f);
        [SerializeField] private Color _empty = new Color(0.2f, 0.2f, 0.23f, 0.85f);

        [Header("Counters")]
        [SerializeField] private Text _potions;
        [SerializeField] private Text _bombs;
        [SerializeField] private Text _coins;
        [SerializeField] private Color _normalText = Color.white;
        [SerializeField] private Color _deniedText = new Color(1f, 0.3f, 0.3f);
        [SerializeField, Min(0f)] private float _deniedDuration = 0.4f;

        private readonly List<Image> _images = new List<Image>();
        private Text _flashing;
        private float _flashEnd;

        private void Awake() => _segmentTemplate.gameObject.SetActive(false);

        private void OnEnable()
        {
            _health.Damaged += OnDamaged;
            _health.Healed += OnHealed;
            _health.MaxChanged += RefreshHealth;
            _inventory.Changed += RefreshCounters;
            _upgrades.PurchaseDenied += OnPurchaseDenied;
        }

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _health.Healed -= OnHealed;
            _health.MaxChanged -= RefreshHealth;
            _inventory.Changed -= RefreshCounters;
            _upgrades.PurchaseDenied -= OnPurchaseDenied;
        }

        // Start, not Awake: the player's own components are ready by now.
        private void Start()
        {
            RefreshHealth();
            RefreshCounters();
        }

        private void Update()
        {
            if (_flashing != null && Time.unscaledTime >= _flashEnd)
                StopFlash();
        }

        private void OnDamaged(DamageInfo _) => RefreshHealth();

        private void OnHealed(int _) => RefreshHealth();

        private void RefreshHealth()
        {
            while (_images.Count < _health.Max)
            {
                Image segment = Instantiate(_segmentTemplate, _segments);
                segment.gameObject.SetActive(true);
                _images.Add(segment);
            }
            for (int i = 0; i < _images.Count; i++)
            {
                _images[i].gameObject.SetActive(i < _health.Max);
                _images[i].color = i < _health.Current ? _full : _empty;
            }
        }

        private void RefreshCounters()
        {
            _potions.text = $"x{_inventory.Potions}/{_inventory.MaxPotions}";
            _bombs.text = $"x{_inventory.Bombs}/{_inventory.MaxBombs}";
            _coins.text = $"x{_inventory.Coins}";
        }

        private void OnPurchaseDenied(PlayerUpgrades.DenyReason reason)
        {
            StopFlash();
            _flashing = reason == PlayerUpgrades.DenyReason.PotionsFull ? _potions : _coins;
            _flashing.color = _deniedText;
            _flashEnd = Time.unscaledTime + _deniedDuration;
        }

        private void StopFlash()
        {
            if (_flashing != null)
                _flashing.color = _normalText;
            _flashing = null;
        }
    }
}
