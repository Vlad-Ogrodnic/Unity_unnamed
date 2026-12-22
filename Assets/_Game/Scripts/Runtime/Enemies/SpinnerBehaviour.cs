using System;
using Game.Combat;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Drift (slowly towards the target) → Warning (stands still and blinks) → fires a ring of slow projectiles
    /// in all directions → Drift. Every second ring is turned by half a gap, so standing in one spot doesn't work.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class SpinnerBehaviour : MonoBehaviour, IEnemyBehaviour, IAimProvider, IAttackTelegraph
    {
        private enum State
        {
            Drift,
            Warning
        }

        [SerializeField] private SpinnerConfig _config;
        [SerializeField] private Health _health;
        [SerializeField] private RangedAttack _ranged;
        [SerializeField] private Transform _target;

        private readonly KnockbackState _knockback = new KnockbackState();
        private Rigidbody _body;
        private ObstacleSteering _steering;
        private State _state = State.Drift;
        private float _stateEndTime;
        private bool _shiftRing;

        public event Action<Vector3> TelegraphStarted;
        public event Action TelegraphEnded;

        public Vector3 AimDirection => _target != null ? PlanarMath.Direction(transform.position, _target.position, Vector3.forward) : Vector3.forward;
        public Vector3 AimPoint => _target != null ? _target.position : transform.position;

        public void SetTarget(Transform target) => _target = target;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _steering = new ObstacleSteering(GetComponent<CapsuleCollider>().radius);
        }

        private void OnEnable()
        {
            _health.Damaged += OnDamaged;
            Enter(State.Drift, _config.StartDelay);
        }

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            if (_state == State.Warning)
                TelegraphEnded?.Invoke();
            _knockback.Clear();
            _body.linearVelocity = Vector3.zero;
        }

        private void FixedUpdate()
        {
            if (_knockback.IsActive)
            {
                _body.linearVelocity = _knockback.Velocity;
                _knockback.Tick(Time.fixedDeltaTime);
                return;
            }

            if (_target != null && Time.time >= _stateEndTime)
            {
                if (_state == State.Drift)
                {
                    Enter(State.Warning, _config.WarningDuration);
                }
                else
                {
                    FireRing();
                    Enter(State.Drift, _config.DriftDuration);
                }
            }

            _body.linearVelocity = _state == State.Drift && _target != null
                ? _steering.DirectionTo(_body.position, _target.position) * _config.MoveSpeed
                : Vector3.zero;
        }

        private void FireRing()
        {
            int count = _config.RingProjectiles;
            for (int i = 0; i < count; i++)
                _ranged.FireOnce(ProjectileRing.Direction(i, count, _shiftRing));
            _shiftRing = !_shiftRing;
        }

        private void Enter(State state, float duration)
        {
            if (_state == State.Warning && state != State.Warning)
                TelegraphEnded?.Invoke();

            _state = state;
            _stateEndTime = Time.time + duration;

            if (state == State.Warning)
                TelegraphStarted?.Invoke(Vector3.zero);
        }

        private void OnDamaged(DamageInfo damage)
        {
            _knockback.Apply(damage.Direction, damage.KnockbackForce, _config.KnockbackDuration);
        }
    }
}
