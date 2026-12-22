using System;
using Game.Combat;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Never moves (kinematic body, no knockback). Pause (turns towards the target) → Warning (stops turning
    /// and blinks; direction locked at the start so the player can sidestep) → Burst along that direction → Pause.
    /// </summary>
    public sealed class TurretBehaviour : MonoBehaviour, IEnemyBehaviour, IAimProvider, IAttackTelegraph
    {
        private enum State
        {
            Pause,
            Warning,
            Burst
        }

        [SerializeField] private TurretConfig _config;
        [SerializeField] private RangedAttack _ranged;
        [SerializeField] private Transform _target;

        private State _state = State.Pause;
        private float _stateEndTime;
        private int _shotsLeft;
        private Vector3 _lockedDirection = Vector3.forward;

        public event Action<Vector3> TelegraphStarted;
        public event Action TelegraphEnded;

        /// <summary>The locked direction from the warning until the burst ends, else towards the target.</summary>
        public Vector3 AimDirection => _state != State.Pause || _target == null
            ? _lockedDirection
            : PlanarMath.Direction(transform.position, _target.position, _lockedDirection);

        public Vector3 AimPoint => _target != null ? _target.position : transform.position + _lockedDirection;

        public void SetTarget(Transform target) => _target = target;

        private void OnEnable() => Enter(State.Pause, _config.StartDelay);

        private void OnDisable()
        {
            if (_state == State.Warning)
                TelegraphEnded?.Invoke();
        }

        private void FixedUpdate()
        {
            if (Time.time < _stateEndTime)
                return;

            switch (_state)
            {
                case State.Pause:
                    if (!TargetInRange())
                        break;
                    _lockedDirection = AimDirection;
                    Enter(State.Warning, _config.WarningDuration);
                    break;
                case State.Warning:
                    _shotsLeft = _config.BurstShots;
                    Enter(State.Burst, 0f);
                    break;
                case State.Burst:
                    _ranged.FireOnce(_lockedDirection);
                    _shotsLeft--;
                    if (_shotsLeft > 0)
                        _stateEndTime = Time.time + _config.BurstInterval;
                    else
                        Enter(State.Pause, _config.PauseDuration);
                    break;
            }
        }

        private bool TargetInRange()
        {
            if (_target == null)
                return false;
            Vector3 offset = PlanarMath.Flatten(_target.position - transform.position);
            return offset.sqrMagnitude <= _config.FireDistance * _config.FireDistance;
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
    }
}
