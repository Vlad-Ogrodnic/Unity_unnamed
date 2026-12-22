using UnityEngine;

namespace Game.Enemies
{
    /// <summary>The Tower boss (GDD ch. 6). A little less HP than the Warden, because it can only be hurt part of the time. Projectile and laser values are in its attack configs.</summary>
    [CreateAssetMenu(menuName = "Game/Enemy Config (Tower)", fileName = "EnemyConfig_Tower")]
    public sealed class TowerConfig : EnemyConfig
    {
        [SerializeField] private string _displayName = "Tower";

        [Header("Armour (it only takes damage while open)")]
        [Tooltip("Seconds closed, including the blink at the end.")]
        [SerializeField, Min(0f)] private float _closedDuration = 5f;

        [Tooltip("Seconds of blinking at the end of the closed time.")]
        [SerializeField, Min(0f)] private float _openWarningDuration = 0.8f;

        [SerializeField, Min(0f)] private float _openDuration = 2.5f;

        [Tooltip("Melee damage is multiplied by this while open (GDD: double).")]
        [SerializeField, Min(1)] private int _openMeleeMultiplier = 2;

        [Header("Rhythm")]
        [Tooltip("Seconds before the first attack, so the player can take in the room.")]
        [SerializeField, Min(0f)] private float _startDelay = 1.2f;

        [Tooltip("Seconds between two attack patterns.")]
        [SerializeField, Min(0f)] private float _pauseDuration = 0.9f;

        [Header("Spiral")]
        [Tooltip("Projectiles per step, evenly spread around the boss.")]
        [SerializeField, Min(1)] private int _spiralArms = 3;

        [Tooltip("Degrees the arms turn between two steps. Higher = wider gaps between the projectiles of an arm.")]
        [SerializeField, Range(1f, 60f)] private float _spiralStepDegrees = 17f;

        [SerializeField, Min(0.02f)] private float _spiralInterval = 0.15f;
        [SerializeField, Min(1)] private int _spiralSteps = 20;

        [Header("Aimed burst")]
        [SerializeField, Min(1)] private int _burstShots = 5;
        [SerializeField, Min(0.02f)] private float _burstInterval = 0.14f;

        [Header("Lasers")]
        [Tooltip("Lines per volley, evenly spread; the first one points at the player.")]
        [SerializeField, Min(1)] private int _laserLines = 4;

        [SerializeField, Min(1)] private int _laserVolleys = 2;

        [Header("Summon (only while none of the previous ones is alive)")]
        [SerializeField] private GameObject _minionPrefab;
        [SerializeField, Min(1)] private int _minMinions = 1;
        [SerializeField, Min(1)] private int _maxMinions = 2;

        [Header("Second phase")]
        [Tooltip("Health fraction at which the second phase starts (GDD: half).")]
        [SerializeField, Range(0f, 1f)] private float _secondPhaseAt = 0.5f;

        [Tooltip("In the second phase, pauses, shot intervals and the laser warning are divided by this. 1 = no second phase.")]
        [SerializeField, Min(1f)] private float _secondPhaseSpeedUp = 1.15f;

        public string DisplayName => _displayName;
        public float ClosedDuration => _closedDuration;
        public float OpenWarningDuration => _openWarningDuration;
        public float OpenDuration => _openDuration;
        public int OpenMeleeMultiplier => _openMeleeMultiplier;
        public float StartDelay => _startDelay;
        public float PauseDuration => _pauseDuration;
        public int SpiralArms => _spiralArms;
        public float SpiralStepDegrees => _spiralStepDegrees;
        public float SpiralInterval => _spiralInterval;
        public int SpiralSteps => _spiralSteps;
        public int BurstShots => _burstShots;
        public float BurstInterval => _burstInterval;
        public int LaserLines => _laserLines;
        public int LaserVolleys => _laserVolleys;
        public GameObject MinionPrefab => _minionPrefab;
        public int MinMinions => _minMinions;
        public int MaxMinions => _maxMinions;
        public float SecondPhaseAt => _secondPhaseAt;
        public float SecondPhaseSpeedUp => _secondPhaseSpeedUp;
    }
}
