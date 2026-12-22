using System;
using System.Collections;
using Game.Combat;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// The Rider boss (GDD ch. 6). Floats near the player, then: rides out through a side wall and back in from
    /// the other side, along a lane shown on the floor; fires fans of projectiles; calls flying minions.
    /// At half health it crosses more often, faster, and drops shots to both sides of its lane.
    /// Its Rigidbody must exclude the Obstacle layer. While it rides it passes through the player and hurts them itself.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public sealed class RiderBehaviour : MonoBehaviour, IEnemyBehaviour, IAimProvider, IRoomBound, IAttackTelegraph, IBoss, ISummoner
    {
        /// <summary>The strip of floor it is about to ride through, in riding order.</summary>
        public readonly struct Lane
        {
            public readonly Vector3 Start;
            public readonly Vector3 End;
            public readonly float Width;
            public readonly float WarningDuration;

            public Lane(Vector3 start, Vector3 end, float width, float warningDuration)
            {
                Start = start;
                End = end;
                Width = width;
                WarningDuration = warningDuration;
            }
        }

        // How far beyond the room it goes: past the walls, so it is out of sight.
        private const float OutsideDistance = 3f;
        private const float HoverSlack = 0.5f;
        private const float AlignTolerance = 0.2f;
        private const float MinionSpawnDistance = 1.8f;

        // The last pass ends within this distance of the middle of the room.
        private const float StopSpread = 3f;

        private static readonly Collider[] HitBuffer = new Collider[4];

        [SerializeField] private RiderConfig _config;
        [SerializeField] private Health _health;
        [SerializeField] private RangedAttack _ranged;
        [SerializeField] private Transform _target;

        private readonly FlightArea _area = new FlightArea();
        private readonly BossMinions _minions = new BossMinions();
        private readonly WaitForFixedUpdate _nextStep = new WaitForFixedUpdate();
        private Rigidbody _body;
        private CapsuleCollider _capsule;
        private LayerMask _playerMask;
        private Bounds _room;
        private bool _hasRoom;
        private bool _hovering;
        private bool _riding;
        private bool _facesLane;
        private Vector3 _velocity;
        private Vector3 _rideDirection = Vector3.right;
        private float _nextTrailX;

        public event Action<Vector3> TelegraphStarted;
        public event Action TelegraphEnded;
        public event Action<Health> Summoned;

        public event Action<Lane> LaneShown;
        public event Action RideStarted;

        /// <summary>The ride through the lane is over (or was interrupted).</summary>
        public event Action LaneEnded;

        public string DisplayName => _config.DisplayName;

        /// <summary>Out of the room, between two passes: can't be seen or hit.</summary>
        public bool IsOutside { get; private set; }

        public Vector3 AimDirection => _facesLane ? _rideDirection
            : _target != null ? PlanarMath.Direction(transform.position, _target.position, Vector3.forward) : Vector3.forward;

        public Vector3 AimPoint => _target != null ? _target.position : transform.position;

        private bool SecondPhase => _health.Current <= _health.Max * _config.SecondPhaseAt;
        private float SpeedUp => SecondPhase ? _config.SecondPhaseSpeedUp : 1f;

        public void SetTarget(Transform target) => _target = target;

        public void SetBounds(Bounds playArea)
        {
            _room = playArea;
            _hasRoom = true;
            _area.Set(playArea);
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
            LaneEnded?.Invoke();
            _body.linearVelocity = Vector3.zero;
        }

        private void FixedUpdate()
        {
            if (_hovering)
                _velocity = HoverVelocity();
            _body.linearVelocity = _velocity;
            if (_riding)
                HitPlayer();
        }

        private IEnumerator Fight()
        {
            while (_target == null || !_hasRoom)
                yield return _nextStep;

            yield return Hover(_config.StartDelay);
            while (true)
            {
                yield return Ride();
                yield return Hover(_config.HoverDuration);
                yield return Fan();
                yield return Hover(_config.HoverDuration);
                yield return Ride();
                yield return Hover(_config.HoverDuration);
                if (_minions.AnyAlive || _config.MinionPrefab == null)
                    yield return Fan();
                else
                    yield return Summon();
                yield return Hover(_config.HoverDuration);
            }
        }

        private IEnumerator Hover(float duration)
        {
            _hovering = true;
            yield return Wait(duration);
            _hovering = false;
            _velocity = Vector3.zero;
        }

        private Vector3 HoverVelocity()
        {
            Vector3 toTarget = PlanarMath.Flatten(_target.position - _body.position);
            float error = toTarget.magnitude - _config.HoverDistance;
            Vector3 velocity = Mathf.Abs(error) > HoverSlack ? toTarget.normalized * (Mathf.Sign(error) * _config.MoveSpeed) : Vector3.zero;
            return _area.Limit(_body.position, velocity);
        }

        // ---------- Ride ----------

        private IEnumerator Ride()
        {
            yield return Align();

            // Out of the room, on the player's side, so the first ride is already an attack.
            float side = _target.position.x >= _body.position.x ? 1f : -1f;
            yield return RideLane(_body.position, side, OutsideX(side));

            int passes = _config.Passes + (SecondPhase ? _config.SecondPhaseExtraPasses : 0);
            for (int pass = 1; pass <= passes; pass++)
            {
                SetOutside(true);
                yield return Wait(_config.OutsideDuration);

                float z = Mathf.Clamp(_target.position.z, _room.min.z + _config.LaneHalfWidth, _room.max.z - _config.LaneHalfWidth);
                var start = new Vector3(OutsideX(-side), _body.position.y, z);
                _body.position = start;
                transform.position = start;
                float end = pass < passes ? OutsideX(side) : _room.center.x + UnityEngine.Random.Range(-StopSpread, StopSpread);
                yield return RideLane(start, side, end);
            }

            yield return Wait(_config.RecoverDuration);
        }

        private IEnumerator Align()
        {
            float end = Time.time + _config.AlignDuration;
            while (Time.time < end)
            {
                float offset = _target.position.z - _body.position.z;
                if (Mathf.Abs(offset) < AlignTolerance)
                    break;
                _velocity = _area.Limit(_body.position, Vector3.forward * (Mathf.Sign(offset) * _config.AlignSpeed));
                yield return _nextStep;
            }
            _velocity = Vector3.zero;
        }

        private IEnumerator RideLane(Vector3 start, float side, float endX)
        {
            float warning = _config.LaneWarningDuration / SpeedUp;
            Vector3 end = start;
            end.x = endX;
            _rideDirection = Vector3.right * side;
            _facesLane = true;
            LaneShown?.Invoke(new Lane(InsideRoom(start), InsideRoom(end), 2f * _config.LaneHalfWidth, warning));
            TelegraphStarted?.Invoke(_rideDirection);
            yield return Wait(warning);
            TelegraphEnded?.Invoke();

            SetOutside(false);
            SetRiding(true);
            RideStarted?.Invoke();
            bool dropsShots = SecondPhase;
            _nextTrailX = start.x;
            while ((endX - _body.position.x) * side > 0f)
            {
                _velocity = _rideDirection * (_config.RideSpeed * SpeedUp);
                if (dropsShots)
                    DropShots(side);
                yield return _nextStep;
            }
            _velocity = Vector3.zero;
            SetRiding(false);
            _facesLane = false;
            LaneEnded?.Invoke();
        }

        private void DropShots(float side)
        {
            if ((_body.position.x - _nextTrailX) * side < 0f)
                return;
            _nextTrailX = _body.position.x + side * _config.TrailSpacing;
            if (_body.position.x < _room.min.x || _body.position.x > _room.max.x)
                return;
            _ranged.FireOnce(Vector3.forward);
            _ranged.FireOnce(Vector3.back);
        }

        // Its own hit test: colliding for real would stop it against a player who stands at a wall.
        private void HitPlayer()
        {
            Vector3 centre = _body.position + _capsule.center;
            int count = Physics.OverlapSphereNonAlloc(centre, _config.LaneHalfWidth, HitBuffer, _playerMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                IDamageable player = HitBuffer[i].GetComponentInParent<IDamageable>();
                if (player == null || player.Team == _health.Team)
                    continue;
                // Out of the lane, not along it.
                float away = HitBuffer[i].transform.position.z >= _body.position.z ? 1f : -1f;
                player.TryTakeDamage(new DamageInfo(_config.ContactDamage, Vector3.forward * away, _config.ContactKnockbackForce, gameObject));
            }
        }

        private void SetRiding(bool riding)
        {
            _riding = riding;
            _body.excludeLayers = riding ? PhysicsLayers.ObstacleMask | (int)_playerMask : PhysicsLayers.ObstacleMask;
        }

        private void SetOutside(bool outside)
        {
            IsOutside = outside;
            _capsule.enabled = !outside;
        }

        private float OutsideX(float side) => side > 0f ? _room.max.x + OutsideDistance : _room.min.x - OutsideDistance;

        private Vector3 InsideRoom(Vector3 point)
        {
            point.x = Mathf.Clamp(point.x, _room.min.x, _room.max.x);
            return point;
        }

        // ---------- Other attacks ----------

        private IEnumerator Fan()
        {
            yield return Warn(_config.FanWarningDuration);
            for (int volley = 0; volley < _config.FanVolleys; volley++)
            {
                Vector3 direction = AimDirection;
                for (int i = 0; i < _config.FanProjectiles; i++)
                {
                    float angle = (i - (_config.FanProjectiles - 1) * 0.5f) * _config.FanSpread;
                    _ranged.FireOnce(Quaternion.Euler(0f, angle, 0f) * direction);
                }
                yield return Wait(_config.FanInterval);
            }
        }

        private IEnumerator Summon()
        {
            yield return Warn(_config.FanWarningDuration);
            for (int i = 0; i < _config.MinionCount; i++)
            {
                Vector3 offset = Quaternion.Euler(0f, 90f + i * 360f / _config.MinionCount, 0f) * Vector3.forward * MinionSpawnDistance;
                Vector3 position = transform.position + offset;
                position.x = Mathf.Clamp(position.x, _room.min.x + 1f, _room.max.x - 1f);
                position.z = Mathf.Clamp(position.z, _room.min.z + 1f, _room.max.z - 1f);
                Health minion = _minions.Spawn(_config.MinionPrefab, position, transform.parent, _target, _room);
                if (minion != null)
                    Summoned?.Invoke(minion);
            }
        }

        private IEnumerator Warn(float duration)
        {
            TelegraphStarted?.Invoke(AimDirection);
            yield return Wait(duration);
            TelegraphEnded?.Invoke();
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
