using System;
using Game.Combat;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Fly (circles its target, over obstacles) → Warning (hangs still, blinks, direction locked) → fires a fan → Fly.
    /// Never attacks from above an obstacle: its shots would end there, and it couldn't be shot either.
    /// Its Rigidbody must exclude the Obstacle layer.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class WispBehaviour : MonoBehaviour, IEnemyBehaviour, IAimProvider, IAttackTelegraph, IRoomBound
    {
        private enum State
        {
            Fly,
            Warning
        }

        // Half the body's height, and a little wider than its shots.
        private const float CheckHeight = 0.5f;
        private const float CheckRadius = 0.45f;

        // Turns around when a wall leaves it less than this part of its speed.
        private const float BlockedSpeedPart = 0.3f;

        [SerializeField] private WispConfig _config;
        [SerializeField] private Health _health;
        [SerializeField] private RangedAttack _ranged;
        [SerializeField] private Transform _target;

        private readonly KnockbackState _knockback = new KnockbackState();
        private readonly FlightArea _area = new FlightArea();
        private Rigidbody _body;
        private State _state;
        private float _stateEndTime;
        private float _orbitSide = 1f;
        private Vector3 _lockedDirection = Vector3.forward;

        public event Action<Vector3> TelegraphStarted;
        public event Action TelegraphEnded;

        public Vector3 AimDirection
        {
            get
            {
                if (_state == State.Warning || _target == null)
                    return _lockedDirection;
                return PlanarMath.Direction(transform.position, _target.position, _lockedDirection);
            }
        }

        public Vector3 AimPoint => _target != null ? _target.position : transform.position;

        public void SetTarget(Transform target) => _target = target;
        public void SetBounds(Bounds playArea) => _area.Set(playArea);

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
        }

        private void OnEnable()
        {
            _health.Damaged += OnDamaged;
            _orbitSide = UnityEngine.Random.value < 0.5f ? -1f : 1f;
            Enter(State.Fly, _config.StartDelay);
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
                _body.linearVelocity = _area.Limit(_body.position, _knockback.Velocity);
                _knockback.Tick(Time.fixedDeltaTime);
                return;
            }

            if (_target != null && Time.time >= _stateEndTime)
            {
                if (_state == State.Warning)
                {
                    FireFan();
                    Enter(State.Fly, _config.FlyDuration);
                }
                else if (IsAboveFreeFloor())
                {
                    _lockedDirection = AimDirection;
                    Enter(State.Warning, _config.WarningDuration);
                }
            }

            _body.linearVelocity = _state == State.Fly && _target != null ? FlyVelocity() : Vector3.zero;
        }

        /// <summary>Around the target, drifting in or out towards the orbit distance.</summary>
        private Vector3 FlyVelocity()
        {
            Vector3 toTarget = PlanarMath.Flatten(_target.position - _body.position);
            Vector3 inwards = PlanarMath.FlattenAndNormalize(toTarget);
            Vector3 around = Quaternion.Euler(0f, 90f * _orbitSide, 0f) * inwards;
            float correction = Mathf.Clamp(toTarget.magnitude - _config.OrbitDistance, -1f, 1f);
            Vector3 wanted = PlanarMath.FlattenAndNormalize(around + inwards * correction) * _config.MoveSpeed;

            Vector3 velocity = _area.Limit(_body.position, wanted);
            if (velocity.magnitude < _config.MoveSpeed * BlockedSpeedPart)
                _orbitSide = -_orbitSide;
            return velocity;
        }

        private bool IsAboveFreeFloor()
        {
            Vector3 position = _body.position;
            position.y = CheckHeight;
            return !Physics.CheckSphere(position, CheckRadius, PhysicsLayers.ObstacleMask, QueryTriggerInteraction.Ignore);
        }

        private void FireFan()
        {
            float angle = -(_config.FanProjectiles - 1) * 0.5f * _config.FanSpread;
            for (int i = 0; i < _config.FanProjectiles; i++, angle += _config.FanSpread)
                _ranged.FireOnce(Quaternion.Euler(0f, angle, 0f) * _lockedDirection);
        }

        private void Enter(State state, float duration)
        {
            if (_state == State.Warning && state != State.Warning)
                TelegraphEnded?.Invoke();

            _state = state;
            _stateEndTime = Time.time + duration;

            if (state == State.Warning)
                TelegraphStarted?.Invoke(_lockedDirection);
        }

        private void OnDamaged(DamageInfo damage) =>
            _knockback.Apply(damage.Direction, damage.KnockbackForce, _config.KnockbackDuration);
    }
}
