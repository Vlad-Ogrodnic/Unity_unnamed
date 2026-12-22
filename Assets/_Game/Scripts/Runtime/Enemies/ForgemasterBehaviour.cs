using System;
using System.Collections;
using Game.Combat;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// The Forgemaster, the last boss (GDD ch. 6). Walks at the player and picks between four attacks, never the
    /// same one twice in a row: a hammer that comes back, a slam whose cracks burst across the floor, molten
    /// spots under the player that keep burning, and rings of projectiles with a gap that moves. Each of its
    /// three phases is faster than the one before; in the last one the floor never stops bursting.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class ForgemasterBehaviour : MonoBehaviour, IEnemyBehaviour, IAimProvider, IRoomBound, IAttackTelegraph, IBoss, IHeavyImpact
    {
        private enum Attack
        {
            Throw,
            Slam,
            Rain,
            Rings
        }

        private const int AttackCount = 4;

        // Closer than this it only stands there, instead of jittering against the player.
        private const float StopDistance = 1.6f;
        private const float WallMargin = 0.8f;

        [SerializeField] private ForgemasterConfig _config;
        [SerializeField] private Health _health;
        [SerializeField] private RangedAttack _rings;
        [SerializeField] private EruptionField _floor;
        [SerializeField] private ThrownHammer _hammer;

        [Tooltip("On the hammer: the sparks where it turns.")]
        [SerializeField] private RangedAttack _sparks;
        [SerializeField] private Transform _target;

        private readonly WaitForFixedUpdate _nextStep = new WaitForFixedUpdate();
        private Rigidbody _body;
        private Bounds _room;
        private bool _hasRoom;
        private bool _walking;
        private bool _aimIsLocked;
        private Vector3 _lockedAim;
        private Attack _last = Attack.Rings;

        public event Action<Vector3> TelegraphStarted;
        public event Action TelegraphEnded;
        public event Action Impacted;
        public event Action HammerThrown;

        public string DisplayName => _config.DisplayName;
        public bool HasHammer => !_hammer.IsFlying;

        /// <summary>1 to 3.</summary>
        public int Phase
        {
            get
            {
                float left = (float)_health.Current / _health.Max;
                return left <= _config.ThirdPhaseAt ? 3 : left <= _config.SecondPhaseAt ? 2 : 1;
            }
        }

        public Vector3 AimDirection => _aimIsLocked ? _lockedAim
            : _target != null ? PlanarMath.Direction(transform.position, _target.position, Vector3.forward) : Vector3.forward;
        public Vector3 AimPoint => _target != null ? _target.position : transform.position;

        private float SpeedUp => Mathf.Pow(_config.PhaseSpeedUp, Phase - 1);

        public void SetTarget(Transform target) => _target = target;

        public void SetBounds(Bounds playArea)
        {
            _room = playArea;
            _hasRoom = true;
        }

        private void Awake() => _body = GetComponent<Rigidbody>();

        private void OnEnable()
        {
            _hammer.Turned += OnHammerTurned;
            StartCoroutine(Fight());
            StartCoroutine(Rage());
        }

        private void OnDisable()
        {
            _hammer.Turned -= OnHammerTurned;
            StopAllCoroutines();
            _aimIsLocked = false;
            TelegraphEnded?.Invoke();
            _body.linearVelocity = Vector3.zero;
        }

        private void FixedUpdate()
        {
            bool walks = _walking && PlanarMath.Flatten(_target.position - _body.position).magnitude > StopDistance;
            _body.linearVelocity = walks ? AimDirection * (_config.MoveSpeed * SpeedUp) : Vector3.zero;
        }

        private IEnumerator Fight()
        {
            while (_target == null || !_hasRoom)
                yield return _nextStep;

            yield return Wait(_config.StartDelay);
            while (true)
            {
                _walking = true;
                yield return Wait(_config.WalkDuration / SpeedUp);
                _walking = false;

                _last = PickAttack();
                switch (_last)
                {
                    case Attack.Throw:
                        for (int i = 0; i < (Phase > 1 ? 2 : 1); i++)
                            yield return Throw();
                        break;
                    case Attack.Slam:
                        yield return Slam();
                        break;
                    case Attack.Rain:
                        yield return Rain();
                        break;
                    default:
                        yield return Rings();
                        break;
                }
            }
        }

        private Attack PickAttack() => (Attack)(((int)_last + UnityEngine.Random.Range(1, AttackCount)) % AttackCount);

        private IEnumerator Throw()
        {
            TelegraphStarted?.Invoke(AimDirection);
            yield return Wait(_config.ThrowWarning / SpeedUp);
            float distance = PlanarMath.Flatten(_target.position - _body.position).magnitude + _config.HammerOvershoot;
            _lockedAim = AimDirection;
            _aimIsLocked = true;
            yield return Wait(_config.ThrowAimLock);
            TelegraphEnded?.Invoke();

            Vector3 end = InsideRoom(_body.position + _lockedAim * distance);
            _hammer.Throw(transform, end, _config.HammerSpeed * SpeedUp, _config.HammerSpin);
            HammerThrown?.Invoke();
            _aimIsLocked = false;
            _walking = true;
            while (_hammer.IsFlying)
                yield return _nextStep;
            _walking = false;
        }

        private void OnHammerTurned()
        {
            float offset = UnityEngine.Random.value * 360f;
            for (int i = 0; i < _config.HammerSparks; i++)
                _sparks.FireOnce(Turned(Vector3.forward, offset + i * 360f / _config.HammerSparks));
        }

        private IEnumerator Slam()
        {
            yield return Warn(_config.SlamWarning);
            Impacted?.Invoke();

            int cracks = Phase > 1 ? _config.LaterCracks : _config.Cracks;
            Vector3 aim = AimDirection;
            for (int i = 0; i < cracks; i++)
                Crack(Turned(aim, (i - (cracks - 1) * 0.5f) * _config.CrackSpread));
            yield return Wait(_config.CrackWarning + _config.CrackBurn);
        }

        private void Crack(Vector3 direction)
        {
            for (int i = 1; ; i++)
            {
                Vector3 spot = _body.position + direction * (i * _config.CrackStep);
                if (!_room.Contains(new Vector3(spot.x, _room.center.y, spot.z)))
                    return;
                _floor.Add(spot, i * _config.CrackInterval, _config.CrackWarning, _config.CrackBurn);
            }
        }

        private IEnumerator Rain()
        {
            yield return Warn(_config.RainWarning);
            _walking = true;
            for (int i = 0; i < _config.RainCount; i++)
            {
                BurstUnderPlayer();
                yield return Wait(_config.RainInterval);
            }
            _walking = false;
        }

        // Alongside the attacks above.
        private IEnumerator Rage()
        {
            while (_target == null || Phase < 3)
                yield return _nextStep;
            while (true)
            {
                BurstUnderPlayer();
                yield return Wait(_config.RagePoolInterval);
            }
        }

        private void BurstUnderPlayer() => _floor.Add(InsideRoom(_target.position), 0f, _config.RainWarning, _config.RainBurn);

        private IEnumerator Rings()
        {
            yield return Warn(_config.RingWarning);
            // The gap starts at the player and always moves to the same side, so they can walk along with it.
            float turn = UnityEngine.Random.value < 0.5f ? _config.RingGapTurn : -_config.RingGapTurn;
            Vector3 gap = AimDirection;
            float step = 360f / _config.RingProjectiles;
            for (int ring = 0; ring < _config.Rings; ring++)
            {
                for (int i = 0; i < _config.RingProjectiles - _config.RingGap; i++)
                    _rings.FireOnce(Turned(gap, (_config.RingGap + 1) * 0.5f * step + i * step));
                gap = Turned(gap, turn);
                yield return Wait(_config.RingInterval / SpeedUp);
            }
        }

        private IEnumerator Warn(float duration)
        {
            TelegraphStarted?.Invoke(AimDirection);
            yield return Wait(duration / SpeedUp);
            TelegraphEnded?.Invoke();
        }

        private IEnumerator Wait(float duration)
        {
            float end = Time.time + duration;
            while (Time.time < end)
                yield return _nextStep;
        }

        private Vector3 InsideRoom(Vector3 point)
        {
            point.x = Mathf.Clamp(point.x, _room.min.x + WallMargin, _room.max.x - WallMargin);
            point.z = Mathf.Clamp(point.z, _room.min.z + WallMargin, _room.max.z - WallMargin);
            point.y = _body.position.y;
            return point;
        }

        private static Vector3 Turned(Vector3 direction, float degrees) => Quaternion.Euler(0f, degrees, 0f) * direction;
    }
}
