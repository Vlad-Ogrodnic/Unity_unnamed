using Game.Core;
using Game.Enemies;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>
    /// Lives on the Tower's <c>Visual</c>. Shows the armour through the body's material: closed, blinking
    /// before it opens, open. Flashes white on real damage and in another colour on blocked hits.
    /// Replaces <see cref="HitFlash"/> here, because that one restores a fixed material after a flash.
    /// </summary>
    public sealed class TowerVisual : MonoBehaviour
    {
        [SerializeField] private TowerArmor _armor;
        [SerializeField] private Health _health;
        [SerializeField] private FeedbackConfig _config;
        [SerializeField] private Renderer[] _renderers = System.Array.Empty<Renderer>();
        [SerializeField] private Material _closedMaterial;
        [SerializeField] private Material _openMaterial;

        [Tooltip("Shown for a moment when a hit bounces off the closed armour.")]
        [SerializeField] private Material _blockedMaterial;

        private Material _current;
        private Material _flash;
        private float _flashEndTime;

        private void OnEnable()
        {
            _health.Damaged += OnDamaged;
            _health.Blocked += OnBlocked;
            _flash = null;
            Show(_closedMaterial);
        }

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _health.Blocked -= OnBlocked;
        }

        private void Update()
        {
            // Real time, so the flash still ends during hit stop.
            if (_flash != null && Time.unscaledTime >= _flashEndTime)
                _flash = null;
            Show(_flash != null ? _flash : ArmorMaterial());
        }

        private Material ArmorMaterial()
        {
            switch (_armor.State)
            {
                case TowerArmor.ArmorState.Open:
                    return _openMaterial;
                case TowerArmor.ArmorState.Opening:
                    float interval = _config.TelegraphBlinkInterval;
                    return Mathf.Repeat(Time.time, 2f * interval) < interval ? _openMaterial : _closedMaterial;
                default:
                    return _closedMaterial;
            }
        }

        private void OnDamaged(DamageInfo _) => Flash(_config.HitFlashMaterial);

        private void OnBlocked(DamageInfo _) => Flash(_blockedMaterial);

        private void Flash(Material material)
        {
            _flash = material;
            _flashEndTime = Time.unscaledTime + _config.HitFlashDuration;
        }

        private void Show(Material material)
        {
            if (_current == material)
                return;
            _current = material;
            foreach (Renderer target in _renderers)
                target.sharedMaterial = material;
        }
    }
}
