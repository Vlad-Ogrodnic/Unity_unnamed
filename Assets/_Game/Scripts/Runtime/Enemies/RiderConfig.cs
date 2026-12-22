using UnityEngine;

namespace Game.Enemies
{
    /// <summary>The Rider boss (GDD ch. 6). MoveSpeed is how fast it floats between attacks.</summary>
    [CreateAssetMenu(menuName = "Game/Enemy Config (Rider)", fileName = "EnemyConfig_Rider")]
    public sealed class RiderConfig : EnemyConfig
    {
        [SerializeField] private string _displayName = "Rider";

        [Header("Rhythm")]
        [Tooltip("Seconds before the first attack, so the player can take in the room.")]
        [SerializeField, Min(0f)] private float _startDelay = 1.5f;

        [Tooltip("Seconds it floats around between two attacks.")]
        [SerializeField, Min(0f)] private float _hoverDuration = 1.6f;

        [Tooltip("Distance it keeps from the player while it floats.")]
        [SerializeField, Min(0f)] private float _hoverDistance = 5f;

        [Header("Ride (out through one side of the room, in through the other)")]
        [SerializeField, Min(1f)] private float _rideSpeed = 17f;

        [Tooltip("Times it crosses the whole room after it left. On the last one it stops inside.")]
        [SerializeField, Min(1)] private int _passes = 2;

        [Tooltip("Seconds between choosing its lane and riding through it: only a sound and, inside the room, a blink announce it.")]
        [SerializeField, Min(0f)] private float _laneWarningDuration = 0.8f;

        [Tooltip("Longest time it moves in line with the player before riding out.")]
        [SerializeField, Min(0f)] private float _alignDuration = 0.7f;
        [SerializeField, Min(0f)] private float _alignSpeed = 6f;

        [Tooltip("Half the width of the lane: a player closer to its middle is hit.")]
        [SerializeField, Min(0.1f)] private float _laneHalfWidth = 0.8f;

        [Tooltip("Seconds out of sight before it chooses the next lane.")]
        [SerializeField, Min(0f)] private float _outsideDuration = 0.35f;

        [Tooltip("Seconds it stands still after the last pass: the best moment to hit it.")]
        [SerializeField, Min(0f)] private float _recoverDuration = 1.5f;

        [Header("Fan of projectiles")]
        [SerializeField, Min(0f)] private float _fanWarningDuration = 0.5f;
        [SerializeField, Min(1)] private int _fanVolleys = 3;
        [SerializeField, Min(0.05f)] private float _fanInterval = 0.5f;
        [SerializeField, Min(1)] private int _fanProjectiles = 5;

        [Tooltip("Degrees between two projectiles of a fan.")]
        [SerializeField, Min(0f)] private float _fanSpread = 16f;

        [Header("Summon (only while none of the previous ones is alive)")]
        [SerializeField] private GameObject _minionPrefab;
        [SerializeField, Min(0)] private int _minionCount = 2;

        [Header("Second phase")]
        [Tooltip("Health fraction at which the second phase starts.")]
        [SerializeField, Range(0f, 1f)] private float _secondPhaseAt = 0.5f;

        [Tooltip("In the second phase the ride is this many times faster and its warnings shorter.")]
        [SerializeField, Min(1f)] private float _secondPhaseSpeedUp = 1.15f;

        [SerializeField, Min(0)] private int _secondPhaseExtraPasses = 1;

        [Tooltip("Second phase: metres between the shots it drops to both sides while it rides.")]
        [SerializeField, Min(0.5f)] private float _trailSpacing = 3f;

        public string DisplayName => _displayName;
        public float StartDelay => _startDelay;
        public float HoverDuration => _hoverDuration;
        public float HoverDistance => _hoverDistance;
        public float RideSpeed => _rideSpeed;
        public int Passes => _passes;
        public float LaneWarningDuration => _laneWarningDuration;
        public float AlignDuration => _alignDuration;
        public float AlignSpeed => _alignSpeed;
        public float LaneHalfWidth => _laneHalfWidth;
        public float OutsideDuration => _outsideDuration;
        public float RecoverDuration => _recoverDuration;
        public float FanWarningDuration => _fanWarningDuration;
        public int FanVolleys => _fanVolleys;
        public float FanInterval => _fanInterval;
        public int FanProjectiles => _fanProjectiles;
        public float FanSpread => _fanSpread;
        public GameObject MinionPrefab => _minionPrefab;
        public int MinionCount => _minionCount;
        public float SecondPhaseAt => _secondPhaseAt;
        public float SecondPhaseSpeedUp => _secondPhaseSpeedUp;
        public int SecondPhaseExtraPasses => _secondPhaseExtraPasses;
        public float TrailSpacing => _trailSpacing;
    }
}
