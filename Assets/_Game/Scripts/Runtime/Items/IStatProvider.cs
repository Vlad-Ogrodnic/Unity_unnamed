using UnityEngine;

namespace Game.Items
{
    /// <summary>
    /// Turns a base value from a config into the current one. The player's <c>PlayerStats</c> implements it;
    /// attacks without a provider (enemies) use their config as it is.
    /// </summary>
    public interface IStatProvider
    {
        float Evaluate(StatType stat, float baseValue);
    }

    public static class StatProviderExtensions
    {
        /// <summary>The current value, or the base value when there is no provider.</summary>
        public static float EvaluateOr(this IStatProvider stats, StatType stat, float baseValue) =>
            stats != null ? stats.Evaluate(stat, baseValue) : baseValue;

        public static int EvaluateIntOr(this IStatProvider stats, StatType stat, int baseValue) =>
            stats != null ? Mathf.RoundToInt(stats.Evaluate(stat, baseValue)) : baseValue;
    }
}
