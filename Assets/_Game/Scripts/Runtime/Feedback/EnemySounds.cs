using System;
using Game.Combat;
using Game.Core;
using Game.Enemies;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>
    /// The sounds of any enemy, on its root: hits, death, and shots, charge warnings and lasers if it has them.
    /// The sounds play in the scene's SoundPlayer, so they go on when the enemy disappears.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public sealed class EnemySounds : MonoBehaviour
    {
        [SerializeField] private SoundBank _bank;

        private Health _health;
        private bool _isBoss;
        private BomberBehaviour _bomber;
        private RangedAttack[] _ranged = Array.Empty<RangedAttack>();
        private LaserAttack[] _lasers = Array.Empty<LaserAttack>();
        private IAttackTelegraph[] _telegraphs = Array.Empty<IAttackTelegraph>();

        private void Awake()
        {
            _health = GetComponent<Health>();
            _isBoss = TryGetComponent(out IBoss _);
            _bomber = GetComponent<BomberBehaviour>();
            _ranged = GetComponentsInChildren<RangedAttack>(true);
            _lasers = GetComponentsInChildren<LaserAttack>(true);
            _telegraphs = GetComponentsInChildren<IAttackTelegraph>(true);
        }

        private void OnEnable()
        {
            _health.Damaged += OnDamaged;
            _health.Blocked += OnBlocked;
            _health.Died += OnDied;
            if (_bomber != null)
                _bomber.Exploded += OnExploded;
            foreach (RangedAttack ranged in _ranged)
                ranged.Fired += OnFired;
            foreach (LaserAttack laser in _lasers)
                laser.PhaseChanged += OnLaserPhaseChanged;
            foreach (IAttackTelegraph telegraph in _telegraphs)
                telegraph.TelegraphStarted += OnTelegraphStarted;
        }

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _health.Blocked -= OnBlocked;
            _health.Died -= OnDied;
            if (_bomber != null)
                _bomber.Exploded -= OnExploded;
            foreach (RangedAttack ranged in _ranged)
                ranged.Fired -= OnFired;
            foreach (LaserAttack laser in _lasers)
                laser.PhaseChanged -= OnLaserPhaseChanged;
            foreach (IAttackTelegraph telegraph in _telegraphs)
                telegraph.TelegraphStarted -= OnTelegraphStarted;
        }

        private void OnDamaged(DamageInfo damage)
        {
            // An explosion is already loud enough.
            if (damage.Kind == DamageKind.Melee)
                _bank.Play(SoundId.MeleeHit);
            else if (damage.Kind == DamageKind.Ranged)
                _bank.Play(SoundId.ProjectileHit);
        }

        private void OnBlocked(DamageInfo _) => _bank.Play(SoundId.BlockedHit);

        private void OnDied() => _bank.Play(_isBoss ? SoundId.BossDeath : SoundId.EnemyDeath);

        private void OnExploded() => _bank.Play(SoundId.Explosion);

        private void OnFired() => _bank.Play(SoundId.EnemyShot);

        private void OnTelegraphStarted(Vector3 _) => _bank.Play(SoundId.ChargeWarning);

        private void OnLaserPhaseChanged(LaserAttack.LaserPhase phase)
        {
            if (phase == LaserAttack.LaserPhase.Telegraph)
                _bank.Play(SoundId.LaserWarning);
            else if (phase == LaserAttack.LaserPhase.Active)
                _bank.Play(SoundId.LaserFire);
        }
    }
}
