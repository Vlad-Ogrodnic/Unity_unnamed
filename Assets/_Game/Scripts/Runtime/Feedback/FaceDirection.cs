using System;
using Game.Core;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>
    /// Visual only: turns this object (a model inside <c>Visual</c>) smoothly towards where its character aims.
    /// Put it on a child of <c>Visual</c>, never on <c>Visual</c> itself: floor indicators live there and turn on their own.
    /// </summary>
    public sealed class FaceDirection : MonoBehaviour
    {
        [Tooltip("Component implementing IAimProvider (PlayerAim or an enemy's behaviour).")]
        [SerializeField] private MonoBehaviour _aimSource;

        [Tooltip("Degrees per second (visual only; attacks use the real aim).")]
        [SerializeField, Min(0f)] private float _turnSpeed = 720f;

        private IAimProvider _aim;

        private void Awake()
        {
            _aim = _aimSource as IAimProvider;
            if (_aim == null)
                throw new InvalidOperationException($"{name}: FaceDirection needs an aim source that implements IAimProvider.");
        }

        // After aim and movement. Scaled time, so the model holds still while the game is frozen.
        private void LateUpdate()
        {
            Quaternion target = Quaternion.LookRotation(_aim.AimDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, _turnSpeed * Time.deltaTime);
        }
    }
}
