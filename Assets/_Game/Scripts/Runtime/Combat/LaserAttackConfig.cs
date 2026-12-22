using UnityEngine;

namespace Game.Combat
{
    /// <summary>Values for a laser attack: warned lines that then hit along their whole length.</summary>
    [CreateAssetMenu(menuName = "Game/Laser Attack Config", fileName = "LaserAttackConfig")]
    public sealed class LaserAttackConfig : ScriptableObject
    {
        [Tooltip("Seconds the lines are only shown on the floor before they hit.")]
        [SerializeField, Min(0f)] private float _telegraphDuration = 0.9f;

        [Tooltip("Seconds the lines deal damage.")]
        [SerializeField, Min(0f)] private float _activeDuration = 0.3f;

        [SerializeField, Min(0)] private int _damage = 1;

        [Tooltip("Push given to whoever is hit, along the line, in m/s.")]
        [SerializeField, Min(0f)] private float _knockbackForce = 3f;

        [Tooltip("Width of a line, in m. The warning on the floor has the same width as the hit.")]
        [SerializeField, Min(0.05f)] private float _width = 0.7f;

        [Tooltip("Longest line, in m, if nothing stops it.")]
        [SerializeField, Min(1f)] private float _maxLength = 25f;

        [Tooltip("Height of the line above the attacker's feet.")]
        [SerializeField, Min(0f)] private float _height = 0.5f;

        [Tooltip("Layers that stop a line (walls, pillars).")]
        [SerializeField] private LayerMask _blockedBy;

        [Tooltip("Layers a line can hurt.")]
        [SerializeField] private LayerMask _targets;

        public float TelegraphDuration => _telegraphDuration;
        public float ActiveDuration => _activeDuration;
        public int Damage => _damage;
        public float KnockbackForce => _knockbackForce;
        public float Width => _width;
        public float MaxLength => _maxLength;
        public float Height => _height;
        public LayerMask BlockedBy => _blockedBy;
        public LayerMask Targets => _targets;
    }
}
