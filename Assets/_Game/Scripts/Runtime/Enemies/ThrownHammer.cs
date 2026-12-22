using System;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// The Forgemaster's hammer in flight: straight out, spins in place for a moment, then back to its owner
    /// wherever they are by then. Hurts the player all the way. A child of the boss that keeps its own place.
    /// </summary>
    public sealed class ThrownHammer : MonoBehaviour
    {
        private enum Leg
        {
            None,
            Out,
            Spin,
            Back
        }

        private const float CatchDistance = 0.6f;

        [SerializeField, Min(0.1f)] private float _radius = 0.75f;
        [SerializeField, Min(0)] private int _damage = 2;
        [SerializeField, Min(0f)] private float _knockbackForce = 9f;

        private Transform _owner;
        private Leg _leg;
        private Vector3 _position;
        private Vector3 _velocity;
        private Vector3 _end;
        private float _speed;
        private float _spinDuration;
        private float _spinEnd;

        /// <summary>It reached the far end. Its position is up to date.</summary>
        public event Action Turned;

        public bool IsFlying => _leg != Leg.None;

        public void Throw(Transform owner, Vector3 end, float speed, float spinDuration)
        {
            _owner = owner;
            _position = owner.position;
            _end = end;
            _speed = speed;
            _spinDuration = spinDuration;
            _leg = Leg.Out;
        }

        private void OnDisable()
        {
            _leg = Leg.None;
            _velocity = Vector3.zero;
        }

        private void FixedUpdate()
        {
            if (_leg == Leg.None)
                return;

            if (_leg == Leg.Spin)
            {
                _velocity = Vector3.zero;
                if (Time.time >= _spinEnd)
                    _leg = Leg.Back;
            }
            else
            {
                Vector3 toGoal = PlanarMath.Flatten((_leg == Leg.Out ? _end : _owner.position) - _position);
                _velocity = toGoal.normalized * _speed;
                bool arrived = toGoal.magnitude <= Mathf.Max(_speed * Time.fixedDeltaTime, _leg == Leg.Back ? CatchDistance : 0f);
                _position += arrived ? toGoal : _velocity * Time.fixedDeltaTime;
                if (arrived)
                    Arrive();
            }
            if (_leg != Leg.None)
                PlayerHit.InCircle(_position, _radius, _damage, _knockbackForce, _owner.gameObject);
        }

        private void Arrive()
        {
            _velocity = Vector3.zero;
            if (_leg == Leg.Back)
            {
                _leg = Leg.None;
                return;
            }
            _leg = Leg.Spin;
            _spinEnd = Time.time + _spinDuration;
            transform.position = _position;
            Turned?.Invoke();
        }

        // Smooth between physics steps, and not dragged along by the boss it is a child of.
        private void LateUpdate()
        {
            if (_leg != Leg.None)
                transform.position = _position + _velocity * (Time.time - Time.fixedTime);
        }
    }
}
