using UnityEngine;

namespace Game.Enemies
{
    /// <summary>The Forgemaster boss (GDD ch. 6). MoveSpeed is how fast it walks at the player between attacks.</summary>
    [CreateAssetMenu(menuName = "Game/Enemy Config (Forgemaster)", fileName = "EnemyConfig_Forgemaster")]
    public sealed class ForgemasterConfig : EnemyConfig
    {
        [SerializeField] private string _displayName = "Forgemaster";

        [Header("Rhythm")]
        [SerializeField, Min(0f)] private float _startDelay = 1.5f;

        [Tooltip("Seconds it walks at the player between two attacks.")]
        [SerializeField, Min(0f)] private float _walkDuration = 1.1f;

        [Header("Phases")]
        [Tooltip("Health fraction for the second phase: two hammer throws, more cracks.")]
        [SerializeField, Range(0f, 1f)] private float _secondPhaseAt = 0.65f;

        [Tooltip("Health fraction for the third phase: the floor also keeps bursting under the player.")]
        [SerializeField, Range(0f, 1f)] private float _thirdPhaseAt = 0.3f;

        [Tooltip("How much faster than the phase before it each phase is.")]
        [SerializeField, Min(1f)] private float _phaseSpeedUp = 1.15f;

        [Header("Hammer throw")]
        [SerializeField, Min(0f)] private float _throwWarning = 0.45f;

        [Tooltip("Seconds between choosing where to throw and throwing: the time the player has to see it and step aside. The same in every phase.")]
        [SerializeField, Min(0f)] private float _throwAimLock = 0.3f;
        [SerializeField, Min(1f)] private float _hammerSpeed = 13f;

        [Tooltip("Metres it flies past the player, unless a wall comes first.")]
        [SerializeField, Min(0f)] private float _hammerOvershoot = 3f;
        [SerializeField, Min(0f)] private float _hammerSpin = 0.4f;

        [Tooltip("Projectiles that fly off in all directions where the hammer turns.")]
        [SerializeField, Min(0)] private int _hammerSparks = 8;

        [Header("Slam (cracks that burst one after the other, away from it)")]
        [SerializeField, Min(0f)] private float _slamWarning = 0.7f;
        [SerializeField, Min(1)] private int _cracks = 3;
        [SerializeField, Min(1)] private int _laterCracks = 5;

        [Tooltip("Degrees between two cracks.")]
        [SerializeField, Min(1f)] private float _crackSpread = 32f;
        [SerializeField, Min(0.5f)] private float _crackStep = 1.5f;

        [Tooltip("Seconds between two bursts of a crack.")]
        [SerializeField, Min(0f)] private float _crackInterval = 0.09f;
        [SerializeField, Min(0f)] private float _crackWarning = 0.45f;
        [SerializeField, Min(0f)] private float _crackBurn = 0.35f;

        [Header("Molten rain (under the player's feet)")]
        [SerializeField, Min(1)] private int _rainCount = 7;
        [SerializeField, Min(0.05f)] private float _rainInterval = 0.38f;
        [SerializeField, Min(0f)] private float _rainWarning = 0.7f;

        [Tooltip("Seconds the floor stays on fire, taking space from the player.")]
        [SerializeField, Min(0f)] private float _rainBurn = 3.5f;

        [Tooltip("Third phase: seconds between the bursts that never stop.")]
        [SerializeField, Min(0.1f)] private float _ragePoolInterval = 1.5f;

        [Header("Rings with a gap that moves")]
        [SerializeField, Min(0f)] private float _ringWarning = 0.6f;
        [SerializeField, Min(1)] private int _rings = 3;
        [SerializeField, Min(0.1f)] private float _ringInterval = 0.8f;

        [Tooltip("Projectiles a full ring would have.")]
        [SerializeField, Min(4)] private int _ringProjectiles = 30;

        [Tooltip("Projectiles left out.")]
        [SerializeField, Min(1)] private int _ringGap = 5;

        [Tooltip("Degrees the gap moves from one ring to the next, all to the same side.")]
        [SerializeField, Min(0f)] private float _ringGapTurn = 40f;

        public string DisplayName => _displayName;
        public float StartDelay => _startDelay;
        public float WalkDuration => _walkDuration;
        public float SecondPhaseAt => _secondPhaseAt;
        public float ThirdPhaseAt => _thirdPhaseAt;
        public float PhaseSpeedUp => _phaseSpeedUp;
        public float ThrowWarning => _throwWarning;
        public float ThrowAimLock => _throwAimLock;
        public float HammerSpeed => _hammerSpeed;
        public float HammerOvershoot => _hammerOvershoot;
        public float HammerSpin => _hammerSpin;
        public int HammerSparks => _hammerSparks;
        public float SlamWarning => _slamWarning;
        public int Cracks => _cracks;
        public int LaterCracks => _laterCracks;
        public float CrackSpread => _crackSpread;
        public float CrackStep => _crackStep;
        public float CrackInterval => _crackInterval;
        public float CrackWarning => _crackWarning;
        public float CrackBurn => _crackBurn;
        public int RainCount => _rainCount;
        public float RainInterval => _rainInterval;
        public float RainWarning => _rainWarning;
        public float RainBurn => _rainBurn;
        public float RagePoolInterval => _ragePoolInterval;
        public float RingWarning => _ringWarning;
        public int Rings => _rings;
        public float RingInterval => _ringInterval;
        public int RingProjectiles => _ringProjectiles;
        public int RingGap => _ringGap;
        public float RingGapTurn => _ringGapTurn;
    }
}
