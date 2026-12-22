using System;
using System.Collections;
using Game.Combat;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// The Slime King boss (GDD ch. 6). Hops at the player and fires a ring with its last hop; then jumps out of
    /// reach, follows the player with its shadow and lands there with a bigger ring. At half health it spits out
    /// Slimes once and jumps twice in a row. The body stays on the floor plane; the height is only for visuals.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public sealed class SlimeKingBehaviour : MonoBehaviour, IEnemyBehaviour, IAimProvider, IRoomBound, IAttackTelegraph, IBoss, ISummoner, IHeavyImpact
    {
        // Kept free next to the walls, so it doesn't land half inside one.
        private const float WallMargin = 1.3f;
        private const float MinionDistance = 2f;

        private static readonly Collider[] HitBuffer = new Collider[4];

        [SerializeField] private SlimeKingConfig _config;
        [SerializeField] private Health _health;
        [SerializeField] private RangedAttack _ranged;
        [SerializeField] private Transform _target;

        private readonly BossMinions _minions = new BossMinions();
        private readonly WaitForFixedUpdate _nextStep = new WaitForFixedUpdate();
        private Rigidbody _body;
        private CapsuleCollider _capsule;
        private LayerMask _playerMask;
        private Bounds _room;
        private bool _hasRoom;
        private bool _calledMinions;
        private Vector3 _velocity;

        public event Action<Vector3> TelegraphStarted;
        public event Action TelegraphEnded;
        public event Action<Health> Summoned;
        public event Action Impacted;

        public string DisplayName => _config.DisplayName;

        /// <summary>For visuals: 0-1 through a small hop, 0 otherwise.</summary>
        public float HopProgress { get; private set; }

        /// <summary>For visuals: 0 on the floor, 1 out of sight above the room.</summary>
        public float JumpHeight { get; private set; }

        /// <summary>In the air above the room: nothing can hit it, only its shadow is there.</summary>
        public bool IsAirborne { get; private set; }

        public float LandingRadius => _config.LandingRadius;

        public Vector3 AimDirection => _target != null ? PlanarMath.Direction(transform.position, _target.position, Vector3.forward) : Vector3.forward;
        public Vector3 AimPoint => _target != null ? _target.position : transform.position;

        private bool SecondPhase => _health.Current <= _health.Max * _config.SecondPhaseAt;

        public void SetTarget(Transform target) => _target = target;

        public void SetBounds(Bounds playArea)
        {
            _room = playArea;
            _hasRoom = true;
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _capsule = GetComponent<CapsuleCollider>();
            _playerMask = LayerMask.GetMask("Player");
        }

        private void OnEnable()
        {
            _health.Died += OnDied;
            StartCoroutine(Fight());
        }

        private void OnDisable()
        {
            _health.Died -= OnDied;
            StopAllCoroutines();
            TelegraphEnded?.Invoke();
            _body.linearVelocity = Vector3.zero;
        }

        private void FixedUpdate() => _body.linearVelocity = _velocity;

        private IEnumerator Fight()
        {
            while (_target == null || !_hasRoom)
                yield return _nextStep;

            yield return Wait(_config.StartDelay);
            while (true)
            {
                for (int i = 1; i <= _config.Hops; i++)
                {
                    yield return Hop();
                    if (i == _config.Hops)
                        FireRing(_config.HopRing);
                    yield return Wait(_config.HopRest);
                }

                if (SecondPhase && !_calledMinions)
                    CallMinions();

                int jumps = SecondPhase ? _config.SecondPhaseJumps : 1;
                for (int i = 0; i < jumps; i++)
                    yield return Jump();
                yield return Wait(_config.RecoverDuration);
            }
        }

        private IEnumerator Hop()
        {
            _velocity = AimDirection * _config.MoveSpeed;
            float start = Time.time;
            while (Time.time < start + _config.HopDuration)
            {
                HopProgress = (Time.time - start) / _config.HopDuration;
                yield return _nextStep;
            }
            HopProgress = 0f;
            _velocity = Vector3.zero;
        }

        private IEnumerator Jump()
        {
            TelegraphStarted?.Invoke(Vector3.zero);
            yield return Wait(_config.JumpWarningDuration);
            TelegraphEnded?.Invoke();

            IsAirborne = true;
            _capsule.enabled = false;
            yield return Rise(0f, 1f, _config.RiseDuration);

            float end = Time.time + _config.FollowDuration;
            while (Time.time < end)
            {
                Vector3 toSpot = PlanarMath.Flatten(LandingSpot() - _body.position);
                // Doesn't overshoot, so the shadow rests under a player who stands still.
                _velocity = Vector3.ClampMagnitude(toSpot / Time.fixedDeltaTime, _config.FollowSpeed);
                yield return _nextStep;
            }
            _velocity = Vector3.zero;

            yield return Rise(1f, 0f, _config.FallDuration);
            _capsule.enabled = true;
            IsAirborne = false;
            HitPlayerBelow();
            FireRing(_config.LandingRing);
            Impacted?.Invoke();
        }

        private IEnumerator Rise(float from, float to, float duration)
        {
            float start = Time.time;
            while (Time.time < start + duration)
            {
                float t = (Time.time - start) / duration;
                // Slow at the top, fast near the floor.
                JumpHeight = from < to ? 1f - (1f - t) * (1f - t) : 1f - t * t;
                yield return _nextStep;
            }
            JumpHeight = to;
        }

        private Vector3 LandingSpot()
        {
            Vector3 spot = _target.position;
            spot.x = Mathf.Clamp(spot.x, _room.min.x + WallMargin, _room.max.x - WallMargin);
            spot.z = Mathf.Clamp(spot.z, _room.min.z + WallMargin, _room.max.z - WallMargin);
            return spot;
        }

        private void HitPlayerBelow()
        {
            int count = Physics.OverlapSphereNonAlloc(_body.position, _config.LandingRadius, HitBuffer, _playerMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                IDamageable player = HitBuffer[i].GetComponentInParent<IDamageable>();
                if (player == null || player.Team == _health.Team)
                    continue;
                Vector3 away = PlanarMath.Direction(_body.position, HitBuffer[i].transform.position, Vector3.back);
                player.TryTakeDamage(new DamageInfo(_config.ContactDamage, away, _config.ContactKnockbackForce, gameObject));
            }
        }

        private void FireRing(int count)
        {
            // A random turn, so the gaps move.
            float offset = UnityEngine.Random.value * 360f / count;
            for (int i = 0; i < count; i++)
                _ranged.FireOnce(Quaternion.Euler(0f, offset + i * 360f / count, 0f) * Vector3.forward);
        }

        private void CallMinions()
        {
            _calledMinions = true;
            if (_config.MinionPrefab == null)
                return;
            for (int i = 0; i < _config.MinionCount; i++)
            {
                Vector3 position = _body.position + Quaternion.Euler(0f, 90f + i * 360f / _config.MinionCount, 0f) * AimDirection * MinionDistance;
                position.x = Mathf.Clamp(position.x, _room.min.x + 1f, _room.max.x - 1f);
                position.z = Mathf.Clamp(position.z, _room.min.z + 1f, _room.max.z - 1f);
                Health minion = _minions.Spawn(_config.MinionPrefab, position, transform.parent, _target, _room);
                if (minion != null)
                    Summoned?.Invoke(minion);
            }
        }

        private IEnumerator Wait(float duration)
        {
            float end = Time.time + duration;
            while (Time.time < end)
                yield return _nextStep;
        }

        private void OnDied() => _minions.KillAll(gameObject);
    }
}
