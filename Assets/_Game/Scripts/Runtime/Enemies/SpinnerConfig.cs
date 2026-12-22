using UnityEngine;

namespace Game.Enemies
{
    /// <summary>Spinner: drifts towards the player and regularly fires a warned ring of slow projectiles.</summary>
    [CreateAssetMenu(menuName = "Game/Enemy Config (Spinner)", fileName = "EnemyConfig_Spinner")]
    public sealed class SpinnerConfig : EnemyConfig
    {
        [Tooltip("Seconds after waking up before the first warning.")]
        [SerializeField, Min(0f)] private float _startDelay = 1.5f;

        [Tooltip("Seconds of drifting between a ring and the next warning.")]
        [SerializeField, Min(0f)] private float _driftDuration = 2.4f;

        [Tooltip("Seconds standing still and blinking before a ring.")]
        [SerializeField, Min(0f)] private float _warningDuration = 0.7f;

        [Tooltip("Projectiles per ring. More = narrower gaps.")]
        [SerializeField, Min(1)] private int _ringProjectiles = 10;

        public float StartDelay => _startDelay;
        public float DriftDuration => _driftDuration;
        public float WarningDuration => _warningDuration;
        public int RingProjectiles => _ringProjectiles;
    }
}
