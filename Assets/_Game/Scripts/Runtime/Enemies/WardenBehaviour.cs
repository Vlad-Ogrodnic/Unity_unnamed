using System;
using System.Collections.Generic;
using Game.Combat;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// The Warden boss (GDD ch. 6). Loops: wait → telegraph (arrow) → charge until a wall → recover
    /// → ring of projectiles → wait. At half health: faster, and calls two Chasers once; they die
    /// with the boss. Not pushed by knockback. Its charge breaks destructible obstacles without stopping.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public sealed class WardenBehaviour : MonoBehaviour, IEnemyBehaviour, IAimProvider, IChargeTelegraph, IBoss, ISummoner
    {
        private enum State
        {
            Wait,
            Telegraph,
            Charge,
            Recover,
            Volley
        }

        private const float HeadOnDot = -0.5f;
        private const float MinionSpawnDistance = 1.8f;
        private const float MinionClearance = 0.45f;
        private const float MinionDistanceToTarget = 1.5f;
        private const float MinionAngleStep = 30f;

        [SerializeField] private WardenConfig _config;
        [SerializeField] private Health _health;
        [SerializeField] private RangedAttack _ranged;
        [SerializeField] private Transform _target;

        private readonly List<Health> _minions = new List<Health>();
        private Rigidbody _body;
        private float _radius;
        private int _collisionMask;
        private State _state = State.Wait;
        private float _stateEndTime;
        private Vector3 _chargeDirection = Vector3.forward;
        private bool _secondPhase;

        public event Action<Vector3> TelegraphStarted;
        public event Action TelegraphEnded;
        public event Action<Health> Summoned;

        public string DisplayName => _config.DisplayName;

        /// <summary>The locked charge direction from the telegraph until it recovers, else towards the target. The ring doesn't use it.</summary>
        public Vector3 AimDirection
        {
            get
            {
                if (_state == State.Telegraph || _state == State.Charge || _state == State.Recover)
                    return _chargeDirection;
                return _target != null ? PlanarMath.Direction(transform.position, _target.position, Vector3.forward) : Vector3.forward;
            }
        }

        public Vector3 AimPoint => _target != null ? _target.position : transform.position;

        public void SetTarget(Transform target) => _target = target;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _radius = GetComponent<CapsuleCollider>().radius;
            _collisionMask = PhysicsLayers.CollisionMaskFor(gameObject.layer);
        }

        private void OnEnable()
        {
            _health.Damaged += OnDamaged;
            _health.Died += OnDied;
            Enter(State.Wait, _config.WaitDuration);
        }

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _health.Died -= OnDied;
            if (_state == State.Telegraph)
                TelegraphEnded?.Invoke();
            _body.linearVelocity = Vector3.zero;
        }

        private void FixedUpdate()
        {
            float now = Time.time;
            switch (_state)
            {
                case State.Wait:
                    if (now >= _stateEndTime && _target != null)
                    {
                        _chargeDirection = PlanarMath.Direction(_body.position, _target.position, _chargeDirection);
                        Enter(State.Telegraph, Scaled(_config.TelegraphDuration));
                    }
                    break;
                case State.Telegraph:
                    if (now >= _stateEndTime)
                        Enter(State.Charge, _config.MaxChargeDuration);
                    break;
                case State.Charge:
                    if (now >= _stateEndTime)
                        Enter(State.Recover, Scaled(_config.RecoverDuration));
                    break;
                case State.Recover:
                    if (now >= _stateEndTime)
                    {
                        FireRing();
                        Enter(State.Volley, Scaled(_config.WaitDuration));
                    }
                    break;
                case State.Volley:
                    if (now >= _stateEndTime)
                        Enter(State.Wait, 0f);
                    break;
            }

            float speed = _config.ChargeSpeed * (_secondPhase ? _config.SecondPhaseSpeedUp : 1f);
            if (_state == State.Charge)
                ChargePath.Clear(_body.position, _radius, _chargeDirection, speed * Time.fixedDeltaTime, _collisionMask);
            _body.linearVelocity = _state == State.Charge ? _chargeDirection * speed : Vector3.zero;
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
                    Enter(State.Recover, Scaled(_config.RecoverDuration));
                    return;
                }
            }
        }

        private void FireRing()
        {
            int count = _config.RingProjectiles;
            // Offset the ring by half a step each time so the gaps move.
            float offset = UnityEngine.Random.value * 360f / count;
            for (int i = 0; i < count; i++)
                _ranged.FireOnce(Quaternion.Euler(0f, offset + i * 360f / count, 0f) * Vector3.forward);
        }

        private void OnDamaged(DamageInfo _)
        {
            if (_secondPhase || _health.IsDead || _health.Current > _health.Max * _config.SecondPhaseAt)
                return;
            _secondPhase = true;
            SpawnMinions();
        }

        private void SpawnMinions()
        {
            if (_config.MinionPrefab == null)
                return;
            for (int i = 0; i < _config.MinionCount; i++)
            {
                float angle = i * 360f / Mathf.Max(1, _config.MinionCount) + 90f;
                Vector3 position = FindMinionSpot(angle);
                GameObject minion = Instantiate(_config.MinionPrefab, position, Quaternion.identity, transform.parent);
                minion.SetActive(true);
                foreach (IEnemyBehaviour behaviour in minion.GetComponents<IEnemyBehaviour>())
                    behaviour.SetTarget(_target);
                if (minion.TryGetComponent(out Health minionHealth))
                {
                    _minions.Add(minionHealth);
                    Summoned?.Invoke(minionHealth);
                }
            }
        }

        /// <summary>Next to the boss at the given angle, or the closest angle that is neither in a wall nor on top of the player.</summary>
        private Vector3 FindMinionSpot(float angle)
        {
            for (float turn = 0f; turn <= 180f; turn += MinionAngleStep)
            {
                if (IsFreeForMinion(MinionSpot(angle + turn)))
                    return MinionSpot(angle + turn);
                if (IsFreeForMinion(MinionSpot(angle - turn)))
                    return MinionSpot(angle - turn);
            }
            return MinionSpot(angle);
        }

        private Vector3 MinionSpot(float angle) =>
            transform.position + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * MinionSpawnDistance;

        private bool IsFreeForMinion(Vector3 spot)
        {
            if (_target != null && PlanarMath.Flatten(_target.position - spot).magnitude < MinionDistanceToTarget)
                return false;
            return !Physics.CheckSphere(spot + Vector3.up * 0.5f, MinionClearance, PhysicsLayers.ObstacleMask, QueryTriggerInteraction.Ignore);
        }

        private void OnDied()
        {
            foreach (Health minion in _minions)
            {
                if (minion != null && !minion.IsDead)
                    minion.TryTakeDamage(new DamageInfo(minion.Current, Vector3.zero, 0f, gameObject));
            }
            _minions.Clear();
        }

        private float Scaled(float duration) => _secondPhase ? duration / _config.SecondPhaseSpeedUp : duration;

        private void Enter(State state, float duration)
        {
            if (_state == State.Telegraph && state != State.Telegraph)
                TelegraphEnded?.Invoke();
            _state = state;
            _stateEndTime = Time.time + duration;
            if (state == State.Telegraph)
                TelegraphStarted?.Invoke(_chargeDirection);
        }
    }
}
