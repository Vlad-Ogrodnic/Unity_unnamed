using System;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Wait → Telegraph (blinks; direction locked at the start so the player can dodge) →
    /// Charge in a straight line until it hits a wall or solid obstacle → Recover → Wait.
    /// Destructible obstacles in the way break without stopping it.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public sealed class ChargerBehaviour : MonoBehaviour, IEnemyBehaviour, IAimProvider, IChargeTelegraph
    {
        private enum State
        {
            Wait,
            Telegraph,
            Charge,
            Recover
        }

        // A wall stops the charge only if it is hit roughly head-on, not grazed from the side.
        private const float HeadOnDot = -0.5f;

        [SerializeField] private ChargerConfig _config;
        [SerializeField] private Health _health;
        [SerializeField] private Transform _target;

        private readonly KnockbackState _knockback = new KnockbackState();
        private Rigidbody _body;
        private float _radius;
        private int _collisionMask;
        private State _state = State.Wait;
        private float _stateEndTime;
        private Vector3 _chargeDirection;

        /// <summary>For visuals: the telegraph starts. Carries the locked charge direction.</summary>
        public event Action<Vector3> TelegraphStarted;

        /// <summary>For visuals: blinking ends (charge starts, or the telegraph was interrupted).</summary>
        public event Action TelegraphEnded;

        /// <summary>For visuals: the locked charge direction from the telegraph until it recovers, else towards the target.</summary>
        public Vector3 AimDirection
        {
            get
            {
                if (_state != State.Wait)
                    return _chargeDirection;
                return _target != null ? PlanarMath.Direction(transform.position, _target.position, Vector3.forward) : Vector3.forward;
            }
        }

        public Vector3 AimPoint => _target != null ? _target.position : transform.position;

        public void SetTarget(Transform target)
        {
            _target = target;
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _radius = GetComponent<CapsuleCollider>().radius;
            _collisionMask = PhysicsLayers.CollisionMaskFor(gameObject.layer);
        }

        private void OnEnable()
        {
            _health.Damaged += OnDamaged;
            Enter(State.Wait, _config.WaitDuration);
        }

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            if (_state == State.Telegraph)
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

            float now = Time.time;
            switch (_state)
            {
                case State.Wait:
                    if (now >= _stateEndTime && _target != null)
                    {
                        _chargeDirection = PlanarMath.Direction(_body.position, _target.position, transform.forward);
                        Enter(State.Telegraph, _config.TelegraphDuration);
                    }
                    break;
                case State.Telegraph:
                    if (now >= _stateEndTime)
                        Enter(State.Charge, _config.MaxChargeDuration);
                    break;
                case State.Charge:
                    if (now >= _stateEndTime)
                        Enter(State.Recover, _config.RecoverDuration);
                    break;
                case State.Recover:
                    if (now >= _stateEndTime)
                        Enter(State.Wait, _config.WaitDuration);
                    break;
            }

            if (_state == State.Charge)
                ChargePath.Clear(_body.position, _radius, _chargeDirection, _config.ChargeSpeed * Time.fixedDeltaTime, _collisionMask);
            _body.linearVelocity = _state == State.Charge ? _chargeDirection * _config.ChargeSpeed : Vector3.zero;
        }

        private void OnCollisionEnter(Collision collision) => EndChargeAgainst(collision);

        // A charge into the rock it already rests against brings no new Enter.
        private void OnCollisionStay(Collision collision) => EndChargeAgainst(collision);

        private void EndChargeAgainst(Collision collision)
        {
            if (_state != State.Charge || collision.collider.GetComponentInParent<IDamageable>() != null
                || ChargePath.TryBreak(collision.collider))
                return;

            for (int i = 0; i < collision.contactCount; i++)
            {
                if (Vector3.Dot(collision.GetContact(i).normal, _chargeDirection) <= HeadOnDot)
                {
                    Enter(State.Recover, _config.RecoverDuration);
                    return;
                }
            }
        }

        private void Enter(State state, float duration)
        {
            if (_state == State.Telegraph && state != State.Telegraph)
                TelegraphEnded?.Invoke();

            _state = state;
            _stateEndTime = Time.time + duration;

            if (state == State.Telegraph)
                TelegraphStarted?.Invoke(_chargeDirection);
        }

        private void OnDamaged(DamageInfo damage)
        {
            _knockback.Apply(damage.Direction, damage.KnockbackForce, _config.KnockbackDuration);

            // Being knocked back ends a charge in progress.
            if (_knockback.IsActive && _state == State.Charge)
                Enter(State.Recover, _config.RecoverDuration);
        }
    }
}
