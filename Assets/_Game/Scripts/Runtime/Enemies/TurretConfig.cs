using UnityEngine;

namespace Game.Enemies
{
    /// <summary>Turret: stands still and fires warned bursts at the player. Move speed and knockback duration are unused.</summary>
    [CreateAssetMenu(menuName = "Game/Enemy Config (Turret)", fileName = "EnemyConfig_Turret")]
    public sealed class TurretConfig : EnemyConfig
    {
        [Tooltip("Seconds after waking up before the first warning.")]
        [SerializeField, Min(0f)] private float _startDelay = 1f;

        [Tooltip("Starts a burst only while the player is within this distance (m).")]
        [SerializeField, Min(0f)] private float _fireDistance = 12f;

        [Tooltip("Seconds of blinking before a burst. The direction is locked when it starts.")]
        [SerializeField, Min(0f)] private float _warningDuration = 0.6f;

        [Tooltip("Projectiles per burst.")]
        [SerializeField, Min(1)] private int _burstShots = 3;

        [Tooltip("Seconds between the projectiles of a burst.")]
        [SerializeField, Min(0f)] private float _burstInterval = 0.15f;

        [Tooltip("Seconds between the end of a burst and the next warning.")]
        [SerializeField, Min(0f)] private float _pauseDuration = 1.6f;

        public float StartDelay => _startDelay;
        public float FireDistance => _fireDistance;
        public float WarningDuration => _warningDuration;
        public int BurstShots => _burstShots;
        public float BurstInterval => _burstInterval;
        public float PauseDuration => _pauseDuration;
    }
}
