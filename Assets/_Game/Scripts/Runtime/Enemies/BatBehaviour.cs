using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>Flies at its target in a wavy line, over obstacles. Its Rigidbody must exclude the Obstacle layer.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class BatBehaviour : MonoBehaviour, IEnemyBehaviour, IAimProvider, IRoomBound
    {
        [SerializeField] private BatConfig _config;
        [SerializeField] private Health _health;
        [SerializeField] private Transform _target;

        private readonly KnockbackState _knockback = new KnockbackState();
        private readonly FlightArea _area = new FlightArea();
        private Rigidbody _body;
        private float _phase;

        public Vector3 AimDirection => _target != null ? PlanarMath.Direction(transform.position, _target.position, Vector3.forward) : Vector3.forward;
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
            // So a swarm doesn't move as one.
            _phase = Random.value * 2f * Mathf.PI;
        }

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _knockback.Clear();
            _body.linearVelocity = Vector3.zero;
        }

        private void FixedUpdate()
        {
            Vector3 velocity = Vector3.zero;
            if (_knockback.IsActive)
            {
                velocity = _knockback.Velocity;
                _knockback.Tick(Time.fixedDeltaTime);
            }
            else if (_target != null)
            {
                float turn = Mathf.Sin(Time.time / _config.WeavePeriod * 2f * Mathf.PI + _phase) * _config.WeaveAngle;
                velocity = Quaternion.Euler(0f, turn, 0f) * PlanarMath.Direction(_body.position, _target.position, Vector3.zero) * _config.MoveSpeed;
            }
            _body.linearVelocity = _area.Limit(_body.position, velocity);
        }

        private void OnDamaged(DamageInfo damage) =>
            _knockback.Apply(damage.Direction, damage.KnockbackForce, _config.KnockbackDuration);
    }
}
