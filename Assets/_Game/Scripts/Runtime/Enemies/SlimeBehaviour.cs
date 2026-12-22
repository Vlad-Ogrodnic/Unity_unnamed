using System;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>Hops towards its target, around obstacles, with a rest after each hop. Splits into smaller slimes when it dies.</summary>
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public sealed class SlimeBehaviour : MonoBehaviour, IEnemyBehaviour, IAimProvider, IEnemySpawner
    {
        private enum State
        {
            Rest,
            Hop
        }

        private const float PieceDistance = 0.55f;
        private const float PieceCheckRadius = 0.3f;

        [SerializeField] private SlimeConfig _config;
        [SerializeField] private Health _health;
        [SerializeField] private Transform _target;

        private readonly KnockbackState _knockback = new KnockbackState();
        private Rigidbody _body;
        private ObstacleSteering _steering;
        private State _state;
        private float _stateStartTime;
        private float _stateDuration;

        public event Action<Health> Spawned;

        public Vector3 AimDirection => _target != null ? PlanarMath.Direction(transform.position, _target.position, Vector3.forward) : Vector3.forward;
        public Vector3 AimPoint => _target != null ? _target.position : transform.position;

        /// <summary>For visuals: 0-1 through the current hop, 0 while resting.</summary>
        public float HopProgress => _state == State.Hop ? Mathf.Clamp01((Time.time - _stateStartTime) / _stateDuration) : 0f;

        public void SetTarget(Transform target) => _target = target;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _steering = new ObstacleSteering(GetComponent<CapsuleCollider>().radius);
        }

        private void OnEnable()
        {
            _health.Damaged += OnDamaged;
            _health.Died += OnDied;
            // Different first rests, so a group doesn't hop as one.
            Enter(State.Rest, _config.RestDuration * UnityEngine.Random.Range(0.5f, 1.5f));
        }

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _health.Died -= OnDied;
            _knockback.Clear();
            _body.linearVelocity = Vector3.zero;
        }

        private void FixedUpdate()
        {
            if (_target != null && Time.time >= _stateStartTime + _stateDuration)
            {
                if (_state == State.Rest)
                    Enter(State.Hop, _config.HopDuration);
                else
                    Enter(State.Rest, _config.RestDuration);
            }

            if (_knockback.IsActive)
            {
                _body.linearVelocity = _knockback.Velocity;
                _knockback.Tick(Time.fixedDeltaTime);
                return;
            }

            _body.linearVelocity = _state == State.Hop && _target != null
                ? _steering.DirectionTo(_body.position, _target.position) * _config.MoveSpeed
                : Vector3.zero;
        }

        private void Enter(State state, float duration)
        {
            _state = state;
            _stateStartTime = Time.time;
            _stateDuration = duration;
        }

        private void OnDamaged(DamageInfo damage) =>
            _knockback.Apply(damage.Direction, damage.KnockbackForce, _config.KnockbackDuration);

        private void OnDied()
        {
            if (_config.PiecePrefab == null)
                return;

            // Side by side as seen by the player.
            Vector3 side = Quaternion.Euler(0f, 90f, 0f) * AimDirection;
            for (int i = 0; i < _config.PieceCount; i++)
            {
                Vector3 offset = Quaternion.Euler(0f, i * 360f / _config.PieceCount, 0f) * side * PieceDistance;
                Vector3 position = transform.position + offset;
                if (Physics.CheckSphere(position + Vector3.up * 0.5f, PieceCheckRadius, PhysicsLayers.ObstacleMask, QueryTriggerInteraction.Ignore))
                    position = transform.position;

                GameObject piece = Instantiate(_config.PiecePrefab, position, Quaternion.identity, transform.parent);
                foreach (IEnemyBehaviour behaviour in piece.GetComponents<IEnemyBehaviour>())
                    behaviour.SetTarget(_target);
                Spawned?.Invoke(piece.GetComponent<Health>());
            }
        }
    }
}
