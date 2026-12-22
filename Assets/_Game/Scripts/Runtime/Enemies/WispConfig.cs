using UnityEngine;

namespace Game.Enemies
{
    /// <summary>Wisp: flies in circles around the player and fires small fans of slow projectiles.</summary>
    [CreateAssetMenu(menuName = "Game/Enemy Config (Wisp)", fileName = "EnemyConfig_Wisp")]
    public sealed class WispConfig : EnemyConfig
    {
        [Tooltip("Distance from the player it circles at, in m.")]
        [SerializeField, Min(0f)] private float _orbitDistance = 5f;

        [Tooltip("Seconds of flying before the first warning.")]
        [SerializeField, Min(0f)] private float _startDelay = 1.2f;

        [Tooltip("Seconds of flying between two attacks.")]
        [SerializeField, Min(0f)] private float _flyDuration = 2f;

        [Tooltip("Seconds it hangs still and blinks before it fires. The direction is locked when this starts.")]
        [SerializeField, Min(0f)] private float _warningDuration = 0.5f;

        [Tooltip("Projectiles in one fan, centred on the locked direction.")]
        [SerializeField, Min(1)] private int _fanProjectiles = 3;

        [Tooltip("Degrees between two projectiles of the fan.")]
        [SerializeField, Min(0f)] private float _fanSpread = 22f;

        public float OrbitDistance => _orbitDistance;
        public float StartDelay => _startDelay;
        public float FlyDuration => _flyDuration;
        public float WarningDuration => _warningDuration;
        public int FanProjectiles => _fanProjectiles;
        public float FanSpread => _fanSpread;
    }
}
