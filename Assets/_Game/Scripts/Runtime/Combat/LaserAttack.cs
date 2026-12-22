using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Straight lines from the attacker, evenly spread around it. First they are only announced, then they
    /// hit everything along them for a moment. Obstacles stop a line, so they are cover.
    /// Visuals listen to <see cref="PhaseChanged"/>.
    /// </summary>
    public sealed class LaserAttack : MonoBehaviour
    {
        public enum LaserPhase
        {
            Idle,
            Telegraph,
            Active
        }

        /// <summary>One line, from the attacker's centre (at the laser's height) until what stops it.</summary>
        public readonly struct Line
        {
            public readonly Vector3 Origin;
            public readonly Vector3 Direction;
            public readonly float Length;

            public Line(Vector3 origin, Vector3 direction, float length)
            {
                Origin = origin;
                Direction = direction;
                Length = length;
            }

            public Vector3 Centre => Origin + Direction * (Length * 0.5f);
        }

        private static readonly Collider[] OverlapBuffer = new Collider[8];

        [SerializeField] private LaserAttackConfig _config;

        [Tooltip("The attacker's own Health: gives its team.")]
        [SerializeField] private Health _owner;

        private readonly List<Line> _lines = new List<Line>();
        private readonly HashSet<IDamageable> _alreadyHit = new HashSet<IDamageable>();
        private float _phaseEndTime;

        public event Action<LaserPhase> PhaseChanged;

        public LaserPhase Phase { get; private set; } = LaserPhase.Idle;
        public IReadOnlyList<Line> Lines => _lines;
        public float Width => _config.Width;

        private void OnDisable() => Enter(LaserPhase.Idle, 0f);

        /// <summary>Starts the warning; the lines hit when it ends. Ignored while a previous one is still running.</summary>
        /// <param name="firstDirection">Direction of the first line; the others are spread evenly from it.</param>
        /// <param name="speedUp">Divides the warning time.</param>
        public void Begin(Vector3 firstDirection, int lineCount, float speedUp = 1f)
        {
            firstDirection = PlanarMath.FlattenAndNormalize(firstDirection);
            if (Phase != LaserPhase.Idle || lineCount < 1 || firstDirection == Vector3.zero)
                return;

            _lines.Clear();
            Vector3 origin = transform.position + Vector3.up * _config.Height;
            for (int i = 0; i < lineCount; i++)
            {
                Vector3 direction = Quaternion.Euler(0f, i * 360f / lineCount, 0f) * firstDirection;
                _lines.Add(new Line(origin, direction, MeasureLength(origin, direction)));
            }
            _alreadyHit.Clear();
            Enter(LaserPhase.Telegraph, _config.TelegraphDuration / speedUp);
        }

        private void FixedUpdate()
        {
            switch (Phase)
            {
                case LaserPhase.Telegraph:
                    if (Time.time >= _phaseEndTime)
                        Enter(LaserPhase.Active, _config.ActiveDuration);
                    break;
                case LaserPhase.Active:
                    DamageTargets();
                    if (Time.time >= _phaseEndTime)
                        Enter(LaserPhase.Idle, 0f);
                    break;
            }
        }

        // Cast with the line's full width, so a line never reaches around the edge of cover it touches.
        private float MeasureLength(Vector3 origin, Vector3 direction)
        {
            float radius = _config.Width * 0.5f;
            return Physics.SphereCast(origin, radius, direction, out RaycastHit hit, _config.MaxLength, _config.BlockedBy, QueryTriggerInteraction.Ignore)
                ? hit.distance + radius
                : _config.MaxLength;
        }

        private void DamageTargets()
        {
            foreach (Line line in _lines)
            {
                var halfExtents = new Vector3(_config.Width * 0.5f, _config.Width * 0.5f, line.Length * 0.5f);
                int count = Physics.OverlapBoxNonAlloc(line.Centre, halfExtents, OverlapBuffer,
                    Quaternion.LookRotation(line.Direction, Vector3.up), _config.Targets, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < count; i++)
                {
                    IDamageable target = OverlapBuffer[i].GetComponentInParent<IDamageable>();
                    if (target == null || target.Team == _owner.Team || _alreadyHit.Contains(target))
                        continue;
                    if (target.TryTakeDamage(new DamageInfo(_config.Damage, line.Direction, _config.KnockbackForce, gameObject, DamageKind.Ranged)))
                        _alreadyHit.Add(target);
                }
            }
        }

        private void Enter(LaserPhase phase, float duration)
        {
            _phaseEndTime = Time.time + duration;
            if (Phase == phase)
                return;
            Phase = phase;
            PhaseChanged?.Invoke(phase);
        }
    }
}
