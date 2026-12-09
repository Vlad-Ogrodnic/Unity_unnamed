using UnityEngine;

namespace Game.Enemies
{
    /// <summary>The Warden boss (GDD ch. 6). HP about 15-20x a normal enemy.</summary>
    [CreateAssetMenu(menuName = "Game/Enemy Config (Warden)", fileName = "EnemyConfig_Warden")]
    public sealed class WardenConfig : EnemyConfig
    {
        [SerializeField] private string _displayName = "Warden";

        [Header("Charge")]
        [SerializeField, Min(0f)] private float _waitDuration = 1f;
        [SerializeField, Min(0f)] private float _telegraphDuration = 0.6f;
        [SerializeField, Min(0f)] private float _chargeSpeed = 13f;
        [SerializeField, Min(0.1f)] private float _maxChargeDuration = 2f;
        [SerializeField, Min(0f)] private float _recoverDuration = 0.8f;

        [Header("Projectile ring")]
        [Tooltip("Projectiles in one ring, evenly spread around the boss.")]
        [SerializeField, Min(1)] private int _ringProjectiles = 12;

        [Header("Second phase")]
        [Tooltip("Health fraction at which the second phase starts (GDD: half).")]
        [SerializeField, Range(0f, 1f)] private float _secondPhaseAt = 0.5f;

        [Tooltip("In the second phase, charge speed is multiplied and waits are divided by this.")]
        [SerializeField, Min(1f)] private float _secondPhaseSpeedUp = 1.4f;

        [SerializeField] private GameObject _minionPrefab;
        [SerializeField, Min(0)] private int _minionCount = 2;

        public string DisplayName => _displayName;
        public float WaitDuration => _waitDuration;
        public float TelegraphDuration => _telegraphDuration;
        public float ChargeSpeed => _chargeSpeed;
        public float MaxChargeDuration => _maxChargeDuration;
        public float RecoverDuration => _recoverDuration;
        public int RingProjectiles => _ringProjectiles;
        public float SecondPhaseAt => _secondPhaseAt;
        public float SecondPhaseSpeedUp => _secondPhaseSpeedUp;
        public GameObject MinionPrefab => _minionPrefab;
        public int MinionCount => _minionCount;
    }
}
