using Game.Core;
using Game.Enemies;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>
    /// Lives on the Tower's <c>Visual</c>. While it can't be hurt, an energy bubble surrounds it and lights up when a
    /// shot bounces off. The bubble flickers before it opens, then vanishes: the armour changes colour, the lid is
    /// gone, the core beats and a bright ring on the floor invites the player in. Flashes white on real damage.
    /// Replaces <see cref="HitFlash"/> here, because that one restores a fixed material after a flash.
    /// </summary>
    public sealed class TowerVisual : MonoBehaviour
    {
        private const float PulsesPerSecond = 2f;

        [SerializeField] private TowerArmor _armor;
        [SerializeField] private Health _health;
        [SerializeField] private FeedbackConfig _config;

        [Tooltip("Armour parts: their material shows whether the Tower is closed or open.")]
        [SerializeField] private Renderer[] _renderers = System.Array.Empty<Renderer>();

        [Tooltip("Other parts: keep their own materials and only join the damage flash.")]
        [SerializeField] private Renderer[] _accentRenderers = System.Array.Empty<Renderer>();

        [Tooltip("Parts that cover the core; hidden while open. Also list them above.")]
        [SerializeField] private Renderer[] _lidRenderers = System.Array.Empty<Renderer>();

        [SerializeField] private Material _closedMaterial;
        [SerializeField] private Material _openMaterial;

        [Header("Closed: the bubble")]
        [SerializeField] private Renderer _shield;
        [SerializeField] private Material _shieldMaterial;

        [Tooltip("Shown for a moment when a hit bounces off.")]
        [SerializeField] private Material _shieldHitMaterial;

        [Tooltip("Seconds the bubble takes to grow back.")]
        [SerializeField, Min(0.01f)] private float _shieldGrowDuration = 0.25f;

        [Header("Open")]
        [Tooltip("Ring on the floor, shown only while open.")]
        [SerializeField] private Renderer _openMarker;

        [SerializeField] private Transform _core;

        [Tooltip("How much the core and the ring grow with each beat.")]
        [SerializeField, Range(0f, 0.5f)] private float _pulse = 0.18f;

        private Material _current;
        private RendererFlash _accentFlash;
        private Vector3 _shieldScale;
        private Vector3 _markerScale;
        private Vector3 _coreScale;
        private float _shieldSize = 1f;
        private bool _damageFlash;
        private bool _blockedFlash;
        private float _flashEndTime;

        private void Awake()
        {
            _accentFlash = new RendererFlash(_accentRenderers, _config.HitFlashMaterial);
            _shieldScale = _shield.transform.localScale;
            _markerScale = _openMarker.transform.localScale;
            _coreScale = _core.localScale;
        }

        private void OnEnable()
        {
            _health.Damaged += OnDamaged;
            _health.Blocked += OnBlocked;
            ResetLook();
        }

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _health.Blocked -= OnBlocked;
            ResetLook();
        }

        private void ResetLook()
        {
            _damageFlash = false;
            _blockedFlash = false;
            _shieldSize = 1f;
            Show(false, true);
        }

        private void Update()
        {
            // Real time, so a flash still ends during hit stop.
            if (Time.unscaledTime >= _flashEndTime)
            {
                _damageFlash = false;
                _blockedFlash = false;
            }

            bool open = _armor.State == TowerArmor.ArmorState.Open;
            _shieldSize = open ? 0f : Mathf.MoveTowards(_shieldSize, 1f, Time.deltaTime / _shieldGrowDuration);
            float interval = _config.TelegraphBlinkInterval;
            bool flickeredOff = _armor.State == TowerArmor.ArmorState.Opening && Mathf.Repeat(Time.time, 2f * interval) < interval;
            Show(open, !flickeredOff);
        }

        private void OnDamaged(DamageInfo _)
        {
            _damageFlash = true;
            _flashEndTime = Time.unscaledTime + _config.HitFlashDuration;
        }

        private void OnBlocked(DamageInfo _)
        {
            _blockedFlash = true;
            _flashEndTime = Time.unscaledTime + _config.HitFlashDuration;
        }

        private void Show(bool open, bool shieldVisible)
        {
            foreach (Renderer lid in _lidRenderers)
                lid.enabled = !open;

            // A blocked hit always shows the bubble, even in the dark half of a flicker.
            _shield.enabled = !open && (shieldVisible || _blockedFlash);
            _shield.sharedMaterial = _blockedFlash ? _shieldHitMaterial : _shieldMaterial;
            _shield.transform.localScale = _shieldScale * _shieldSize;

            float beat = open ? 1f + _pulse * Mathf.Abs(Mathf.Sin(Time.time * PulsesPerSecond * Mathf.PI)) : 1f;
            _core.localScale = _coreScale * beat;
            _openMarker.enabled = open;
            _openMarker.transform.localScale = new Vector3(_markerScale.x * beat, _markerScale.y, _markerScale.z * beat);

            _accentFlash.Set(_damageFlash);
            Material material = _damageFlash ? _config.HitFlashMaterial : open ? _openMaterial : _closedMaterial;
            if (_current == material)
                return;
            _current = material;
            foreach (Renderer target in _renderers)
                target.sharedMaterial = material;
        }
    }
}
