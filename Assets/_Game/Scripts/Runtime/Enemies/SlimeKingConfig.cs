using UnityEngine;

namespace Game.Enemies
{
    /// <summary>The Slime King boss (GDD ch. 6). MoveSpeed is its speed during a small hop.</summary>
    [CreateAssetMenu(menuName = "Game/Enemy Config (Slime King)", fileName = "EnemyConfig_SlimeKing")]
    public sealed class SlimeKingConfig : EnemyConfig
    {
        [SerializeField] private string _displayName = "Slime King";

        [Tooltip("Seconds before the first attack, so the player can take in the room.")]
        [SerializeField, Min(0f)] private float _startDelay = 1.5f;

        [Header("Small hops")]
        [SerializeField, Min(1)] private int _hops = 3;
        [SerializeField, Min(0.1f)] private float _hopDuration = 0.55f;
        [SerializeField, Min(0f)] private float _hopRest = 0.45f;

        [Tooltip("Projectiles in the ring fired by the last hop.")]
        [SerializeField, Min(1)] private int _hopRing = 8;

        [Header("Big jump (up and out of reach, then down on the player)")]
        [SerializeField, Min(0f)] private float _jumpWarningDuration = 0.6f;
        [SerializeField, Min(0.05f)] private float _riseDuration = 0.35f;

        [Tooltip("Seconds in the air while its shadow follows the player.")]
        [SerializeField, Min(0f)] private float _followDuration = 1.1f;

        [Tooltip("Speed of the shadow. Faster than the player, so only the last moment counts.")]
        [SerializeField, Min(0f)] private float _followSpeed = 9f;

        [Tooltip("Seconds the shadow stands still before it lands there: the time to step out.")]
        [SerializeField, Min(0.05f)] private float _fallDuration = 0.6f;

        [SerializeField, Min(0.1f)] private float _landingRadius = 1.9f;
        [SerializeField, Min(1)] private int _landingRing = 14;

        [Tooltip("Seconds it stays flat after landing: the best moment to hit it.")]
        [SerializeField, Min(0f)] private float _recoverDuration = 1.6f;

        [Header("Second phase")]
        [Tooltip("Health fraction at which the second phase starts: it spits out minions once and jumps twice in a row.")]
        [SerializeField, Range(0f, 1f)] private float _secondPhaseAt = 0.5f;
        [SerializeField] private GameObject _minionPrefab;
        [SerializeField, Min(0)] private int _minionCount = 2;
        [SerializeField, Min(1)] private int _secondPhaseJumps = 2;

        public string DisplayName => _displayName;
        public float StartDelay => _startDelay;
        public int Hops => _hops;
        public float HopDuration => _hopDuration;
        public float HopRest => _hopRest;
        public int HopRing => _hopRing;
        public float JumpWarningDuration => _jumpWarningDuration;
        public float RiseDuration => _riseDuration;
        public float FollowDuration => _followDuration;
        public float FollowSpeed => _followSpeed;
        public float FallDuration => _fallDuration;
        public float LandingRadius => _landingRadius;
        public int LandingRing => _landingRing;
        public float RecoverDuration => _recoverDuration;
        public float SecondPhaseAt => _secondPhaseAt;
        public GameObject MinionPrefab => _minionPrefab;
        public int MinionCount => _minionCount;
        public int SecondPhaseJumps => _secondPhaseJumps;
    }
}
