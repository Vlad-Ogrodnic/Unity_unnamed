using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// The Tower's armour (GDD ch. 6): closed for a while, then open for a moment, over and over.
    /// Closed blocks every hit; open lets damage through and multiplies melee.
    /// </summary>
    public sealed class TowerArmor : MonoBehaviour, IDamageModifier, IShielded
    {
        public enum ArmorState
        {
            Closed,

            /// <summary>Still closed, about to open (it blinks).</summary>
            Opening,

            Open
        }

        [SerializeField] private TowerConfig _config;

        private float _startTime;

        public ArmorState State =>
            StateAt(Time.time - _startTime, _config.ClosedDuration, _config.OpenWarningDuration, _config.OpenDuration);

        public bool IsShielded => State != ArmorState.Open;

        private void OnEnable() => _startTime = Time.time;

        public int ModifyDamage(in DamageInfo damage)
        {
            if (State != ArmorState.Open)
                return 0;
            return damage.Kind == DamageKind.Melee ? damage.Amount * _config.OpenMeleeMultiplier : damage.Amount;
        }

        /// <summary>The state <paramref name="elapsed"/> seconds after the fight started.</summary>
        public static ArmorState StateAt(float elapsed, float closedDuration, float warningDuration, float openDuration)
        {
            if (openDuration <= 0f)
                return ArmorState.Closed;

            float t = Mathf.Repeat(elapsed, closedDuration + openDuration);
            if (t >= closedDuration)
                return ArmorState.Open;
            return t >= closedDuration - warningDuration ? ArmorState.Opening : ArmorState.Closed;
        }
    }
}
