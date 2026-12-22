using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Feedback
{
    /// <summary>
    /// The red edges of the screen: they show for a moment when the player is hurt and pulse faintly at low HP.
    /// First child of the HUD canvas, so the HUD is drawn over it.
    /// </summary>
    public sealed class HurtVignette : MonoBehaviour
    {
        [SerializeField] private Health _health;
        [SerializeField] private FeedbackConfig _config;
        [SerializeField] private Image _image;

        private float _hurtTime = float.NegativeInfinity;

        private void Awake() => _image.enabled = false;

        private void OnEnable() => _health.Damaged += OnDamaged;

        private void OnDisable() => _health.Damaged -= OnDamaged;

        private void Update()
        {
            float alpha = Mathf.Max(HurtAlpha(), LowHealthAlpha());
            _image.enabled = alpha > 0f;
            if (!_image.enabled)
                return;

            Color color = _config.HurtColor;
            color.a = alpha;
            _image.color = color;
        }

        private void OnDamaged(DamageInfo _) => _hurtTime = Time.unscaledTime;

        // Real time, so it also fades during hit stop and behind the end screen.
        private float HurtAlpha()
        {
            float left = 1f - (Time.unscaledTime - _hurtTime) / _config.HurtDuration;
            return left > 0f ? _config.HurtAlpha * left * left : 0f;
        }

        // Game time, so it holds still in the pause menu.
        private float LowHealthAlpha()
        {
            if (_health.IsDead || _health.Current > _config.LowHealth)
                return 0f;
            float wave = 0.5f - 0.5f * Mathf.Cos(Time.time / _config.LowHealthPulsePeriod * 2f * Mathf.PI);
            return _config.LowHealthAlpha * wave;
        }
    }
}
