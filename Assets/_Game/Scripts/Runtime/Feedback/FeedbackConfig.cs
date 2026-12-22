using UnityEngine;

namespace Game.Feedback
{
    /// <summary>Hit feedback values (GDD ch. 4, Hit feedback).</summary>
    [CreateAssetMenu(menuName = "Game/Feedback Config", fileName = "FeedbackConfig")]
    public sealed class FeedbackConfig : ScriptableObject
    {
        [Header("Flashes")]
        [Tooltip("Material shown for a moment on whatever gets hit (plain white). Also used for telegraph blinking.")]
        [SerializeField] private Material _hitFlashMaterial;

        [SerializeField, Min(0f)] private float _hitFlashDuration = 0.08f;

        [Tooltip("Seconds between on/off toggles while blinking during i-frames.")]
        [SerializeField, Min(0.01f)] private float _invulnerabilityBlinkInterval = 0.1f;

        [Tooltip("Seconds between on/off toggles while an enemy telegraphs an attack.")]
        [SerializeField, Min(0.01f)] private float _telegraphBlinkInterval = 0.08f;

        [Header("Melee")]
        [Tooltip("How long the swing arc stays visible, in real seconds.")]
        [SerializeField, Min(0f)] private float _meleeSwingDuration = 0.1f;

        [Header("Hit stop and screen shake (melee hits)")]
        [Tooltip("Game pause on a melee hit, in real seconds (a few frames).")]
        [SerializeField, Min(0f)] private float _hitStopDuration = 0.05f;

        [Tooltip("Largest camera offset during a shake, in m.")]
        [SerializeField, Min(0f)] private float _screenShakeStrength = 0.12f;

        [SerializeField, Min(0f)] private float _screenShakeDuration = 0.15f;

        [Header("Bomb explosion")]
        [Tooltip("Game pause on an explosion, in real seconds.")]
        [SerializeField, Min(0f)] private float _explosionHitStopDuration = 0.08f;

        [SerializeField, Min(0f)] private float _explosionShakeStrength = 0.3f;
        [SerializeField, Min(0f)] private float _explosionShakeDuration = 0.3f;

        [Tooltip("Real seconds the blast takes to grow to its full radius. Keep it below the bomb's Linger Duration.")]
        [SerializeField, Min(0.01f)] private float _explosionVisualDuration = 0.25f;

        [Header("Denied action (e.g. potion at full HP)")]
        [SerializeField, Min(0f)] private float _deniedShakeDuration = 0.25f;

        [Tooltip("Side-to-side wiggle of the character's visual, in m.")]
        [SerializeField, Min(0f)] private float _deniedShakeAmplitude = 0.08f;

        [Header("Player hurt (red screen edges)")]
        [Tooltip("Its alpha is not used; see the two below.")]
        [SerializeField] private Color _hurtColor = new Color(0.8f, 0.05f, 0.05f);

        [Tooltip("Opacity at the very edge right after a hit (0-1).")]
        [SerializeField, Range(0f, 1f)] private float _hurtAlpha = 0.45f;

        [Tooltip("Real seconds until it is gone.")]
        [SerializeField, Min(0.01f)] private float _hurtDuration = 0.45f;

        [Tooltip("At this much HP or less the edges pulse.")]
        [SerializeField, Min(0)] private int _lowHealth = 1;

        [Tooltip("Strongest opacity of the low HP pulse (0-1).")]
        [SerializeField, Range(0f, 1f)] private float _lowHealthAlpha = 0.2f;

        [Tooltip("Seconds per pulse.")]
        [SerializeField, Min(0.1f)] private float _lowHealthPulsePeriod = 2f;

        [Header("Damage numbers over enemies")]
        [SerializeField] private Color _damageNumberColor = new Color(1f, 0.92f, 0.6f);

        [Tooltip("Height of the text, about, in m.")]
        [SerializeField, Min(0.01f)] private float _damageNumberSize = 0.55f;

        [Tooltip("Seconds a number stays.")]
        [SerializeField, Min(0.05f)] private float _damageNumberDuration = 0.6f;

        [Tooltip("Where it starts, in m above the enemy's feet.")]
        [SerializeField, Min(0f)] private float _damageNumberHeight = 1.5f;

        [Tooltip("How far up the screen it moves, in m.")]
        [SerializeField, Min(0f)] private float _damageNumberRise = 0.9f;

        [Tooltip("Random offset to either side, in m.")]
        [SerializeField, Min(0f)] private float _damageNumberSpread = 0.35f;

        [Tooltip("Most numbers at the same time. The oldest is reused.")]
        [SerializeField, Min(1)] private int _damageNumberCount = 32;

        public Material HitFlashMaterial => _hitFlashMaterial;
        public float HitFlashDuration => _hitFlashDuration;
        public float InvulnerabilityBlinkInterval => _invulnerabilityBlinkInterval;
        public float TelegraphBlinkInterval => _telegraphBlinkInterval;
        public float MeleeSwingDuration => _meleeSwingDuration;
        public float HitStopDuration => _hitStopDuration;
        public float ScreenShakeStrength => _screenShakeStrength;
        public float ScreenShakeDuration => _screenShakeDuration;
        public float ExplosionHitStopDuration => _explosionHitStopDuration;
        public float ExplosionShakeStrength => _explosionShakeStrength;
        public float ExplosionShakeDuration => _explosionShakeDuration;
        public float ExplosionVisualDuration => _explosionVisualDuration;
        public float DeniedShakeDuration => _deniedShakeDuration;
        public float DeniedShakeAmplitude => _deniedShakeAmplitude;
        public Color HurtColor => _hurtColor;
        public float HurtAlpha => _hurtAlpha;
        public float HurtDuration => _hurtDuration;
        public int LowHealth => _lowHealth;
        public float LowHealthAlpha => _lowHealthAlpha;
        public float LowHealthPulsePeriod => _lowHealthPulsePeriod;
        public Color DamageNumberColor => _damageNumberColor;
        public float DamageNumberSize => _damageNumberSize;
        public float DamageNumberDuration => _damageNumberDuration;
        public float DamageNumberHeight => _damageNumberHeight;
        public float DamageNumberRise => _damageNumberRise;
        public float DamageNumberSpread => _damageNumberSpread;
        public int DamageNumberCount => _damageNumberCount;
    }
}
