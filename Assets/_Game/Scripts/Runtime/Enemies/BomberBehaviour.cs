using System;
using Game.Combat;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Chase (around obstacles) → Fuse (stands still and blinks) → explodes, hurting everyone near it, other enemies
    /// too, and breaking crates. Killed before that, it doesn't explode.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public sealed class BomberBehaviour : MonoBehaviour, IEnemyBehaviour, IAimProvider, IAttackTelegraph, IHeavyImpact
    {
        private enum State
        {
            Chase,
            Fuse
        }

        [SerializeField] private BomberConfig _config;
        [SerializeField] private Health _health;
        [SerializeField] private Transform _target;

        private readonly KnockbackState _knockback = new KnockbackState();
        private Rigidbody _body;
        private ObstacleSteering _steering;
        private State _state;
        private float _explodeTime;

        public event Action<Vector3> TelegraphStarted;
        public event Action TelegraphEnded;

        /// <summary>It blew itself up (not when it is killed).</summary>
        public event Action Impacted;

        public float BlastRadius => _config.Blast.ExplosionRadius;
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
            _state = State.Chase;
        }

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            if (_state == State.Fuse)
                TelegraphEnded?.Invoke();
            _state = State.Chase;
            _knockback.Clear();
            _body.linearVelocity = Vector3.zero;
        }

        private void FixedUpdate()
        {
            if (_state == State.Fuse && Time.time >= _explodeTime)
            {
                Explode();
                return;
            }

            if (_knockback.IsActive)
            {
                _body.linearVelocity = _knockback.Velocity;
                _knockback.Tick(Time.fixedDeltaTime);
                return;
            }

            if (_state == State.Chase && _target != null && PlanarMath.Flatten(_target.position - _body.position).magnitude <= _config.FuseDistance)
            {
                _state = State.Fuse;
                _explodeTime = Time.time + _config.FuseDuration;
                TelegraphStarted?.Invoke(AimDirection);
            }

            _body.linearVelocity = _state == State.Chase && _target != null
                ? _steering.DirectionTo(_body.position, _target.position) * _config.MoveSpeed
                : Vector3.zero;
        }

        private void Explode()
        {
            Vector3 position = transform.position;
            Bomb blast = Instantiate(_config.Blast.BombPrefab, position, Quaternion.identity, transform.parent);
            blast.Launch(position, position, _config.Blast, gameObject);
            Impacted?.Invoke();
            _health.TryTakeDamage(new DamageInfo(_health.Current, Vector3.zero, 0f, gameObject));
        }

        private void OnDamaged(DamageInfo damage) =>
            _knockback.Apply(damage.Direction, damage.KnockbackForce, _config.KnockbackDuration);
    }
}
