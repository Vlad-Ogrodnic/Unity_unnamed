using System.Collections.Generic;
using Game.Combat;
using Game.Core;
using Game.Dungeon;
using Game.Enemies;
using Game.Player;
using Game.Rooms;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>Hit stop and screen shake when the player's melee lands and when a bomb explodes; only the shake for heavy hits of enemies.</summary>
    public sealed class ImpactFeedback : MonoBehaviour
    {
        [SerializeField] private FeedbackConfig _config;
        [SerializeField] private MeleeAttack _melee;
        [SerializeField] private BombThrower _bombs;
        [SerializeField] private HitStop _hitStop;
        [SerializeField] private ScreenShake _screenShake;

        [Tooltip("Optional: whose enemies can shake the screen.")]
        [SerializeField] private FloorBuilder _floor;

        private readonly List<IHeavyImpact> _impacts = new List<IHeavyImpact>();

        private void OnEnable()
        {
            _melee.Hit += OnMeleeHit;
            if (_bombs != null)
                _bombs.BombExploded += OnBombExploded;
            if (_floor != null)
                _floor.FloorBuilt += OnFloorBuilt;
        }

        private void OnDisable()
        {
            _melee.Hit -= OnMeleeHit;
            if (_bombs != null)
                _bombs.BombExploded -= OnBombExploded;
            if (_floor != null)
                _floor.FloorBuilt -= OnFloorBuilt;
            ForgetEnemies();
        }

        private void OnFloorBuilt(FloorLayout layout, IReadOnlyList<Room> rooms)
        {
            ForgetEnemies();
            foreach (Room room in rooms)
            {
                foreach (Health enemy in room.Enemies)
                {
                    if (!enemy.TryGetComponent(out IHeavyImpact impact))
                        continue;
                    impact.Impacted += ShakeHard;
                    _impacts.Add(impact);
                }
            }
        }

        private void ForgetEnemies()
        {
            foreach (IHeavyImpact impact in _impacts)
                impact.Impacted -= ShakeHard;
            _impacts.Clear();
        }

        private void OnMeleeHit(int _)
        {
            _hitStop.Play(_config.HitStopDuration);
            _screenShake.Shake(_config.ScreenShakeStrength, _config.ScreenShakeDuration);
        }

        private void OnBombExploded()
        {
            _hitStop.Play(_config.ExplosionHitStopDuration);
            ShakeHard();
        }

        private void ShakeHard() => _screenShake.Shake(_config.ExplosionShakeStrength, _config.ExplosionShakeDuration);
    }
}
