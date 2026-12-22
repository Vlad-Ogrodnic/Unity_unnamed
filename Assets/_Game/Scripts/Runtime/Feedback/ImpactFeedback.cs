using Game.Combat;
using Game.Player;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>Plays hit stop and screen shake when the player's melee lands and when a bomb explodes.</summary>
    public sealed class ImpactFeedback : MonoBehaviour
    {
        [SerializeField] private FeedbackConfig _config;
        [SerializeField] private MeleeAttack _melee;
        [SerializeField] private BombThrower _bombs;
        [SerializeField] private HitStop _hitStop;
        [SerializeField] private ScreenShake _screenShake;

        private void OnEnable()
        {
            _melee.Hit += OnMeleeHit;
            if (_bombs != null)
                _bombs.BombExploded += OnBombExploded;
        }

        private void OnDisable()
        {
            _melee.Hit -= OnMeleeHit;
            if (_bombs != null)
                _bombs.BombExploded -= OnBombExploded;
        }

        private void OnMeleeHit(int _)
        {
            _hitStop.Play(_config.HitStopDuration);
            _screenShake.Shake(_config.ScreenShakeStrength, _config.ScreenShakeDuration);
        }

        private void OnBombExploded()
        {
            _hitStop.Play(_config.ExplosionHitStopDuration);
            _screenShake.Shake(_config.ExplosionShakeStrength, _config.ExplosionShakeDuration);
        }
    }
}
