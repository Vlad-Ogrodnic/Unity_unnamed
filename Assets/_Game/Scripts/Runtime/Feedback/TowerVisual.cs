using Game.Core;
using Game.Enemies;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>
    /// Lives on the Tower's <c>Visual</c>. Shows the armour through the body's material: closed, blinking
    /// before it opens, open; a lid covers the core unless it is open. Flashes white on real damage and in
    /// another colour on blocked hits.
    /// Replaces <see cref="HitFlash"/> here, because that one restores a fixed material after a flash.
    /// </summary>
    public sealed class TowerVisual : MonoBehaviour
    {
        [SerializeField] private TowerArmor _armor;
        [SerializeField] private Health _health;
        [SerializeField] private FeedbackConfig _config;

        [Tooltip("Armour parts: their material shows whether the Tower is closed or open.")]
        [SerializeField] private Renderer[] _renderers = System.Array.Empty<Renderer>();

        [Tooltip("Other parts: keep their own materials and only join the flashes.")]
        [SerializeField] private Renderer[] _accentRenderers = System.Array.Empty<Renderer>();

        [Tooltip("Parts that cover the core; hidden while open. Also list them above.")]
        [SerializeField] private Renderer[] _lidRenderers = System.Array.Empty<Renderer>();

        [SerializeField] private Material _closedMaterial;
        [SerializeField] private Material _openMaterial;

        [Tooltip("Shown for a moment when a hit bounces off the closed armour.")]
        [SerializeField] private Material _blockedMaterial;

        private Material _current;
        private Material _flash;
        private float _flashEndTime;
        private RendererFlash _accentDamageFlash;
        private RendererFlash _accentBlockedFlash;

        private void Awake()
        {
            _accentDamageFlash = new RendererFlash(_accentRenderers, _config.HitFlashMaterial);
            _accentBlockedFlash = new RendererFlash(_accentRenderers, _blockedMaterial);
        }

        private void OnEnable()
        {
            _health.Damaged += OnDamaged;
            _health.Blocked += OnBlocked;
            _flash = null;
            Show(false);
        }

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _health.Blocked -= OnBlocked;
            _flash = null;
            Show(false);
        }

        private void Update()
        {
            // Real time, so the flash still ends during hit stop.
            if (_flash != null && Time.unscaledTime >= _flashEndTime)
                _flash = null;
            Show(LooksOpen());
        }

        private bool LooksOpen()
        {
            switch (_armor.State)
            {
                case TowerArmor.ArmorState.Open:
                    return true;
                case TowerArmor.ArmorState.Opening:
                    float interval = _config.TelegraphBlinkInterval;
                    return Mathf.Repeat(Time.time, 2f * interval) < interval;
                default:
                    return false;
            }
        }

        private void OnDamaged(DamageInfo _) => Flash(_config.HitFlashMaterial);

        private void OnBlocked(DamageInfo _) => Flash(_blockedMaterial);

        private void Flash(Material material)
        {
            _flash = material;
            _flashEndTime = Time.unscaledTime + _config.HitFlashDuration;
        }

        private void Show(bool open)
        {
            foreach (Renderer lid in _lidRenderers)
                lid.enabled = !open;

            // The one that ends goes first, so it doesn't undo the one that starts.
            bool damage = _flash != null && _flash == _config.HitFlashMaterial;
            bool blocked = _flash != null && !damage;
            if (!damage)
                _accentDamageFlash.Set(false);
            _accentBlockedFlash.Set(blocked);
            _accentDamageFlash.Set(damage);

            Material material = _flash != null ? _flash : open ? _openMaterial : _closedMaterial;
            if (_current == material)
                return;
            _current = material;
            foreach (Renderer target in _renderers)
                target.sharedMaterial = material;
        }
    }
}
