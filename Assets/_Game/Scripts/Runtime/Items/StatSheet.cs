using System;
using System.Collections.Generic;

namespace Game.Items
{
    /// <summary>
    /// All modifiers collected in a run, as plain logic. Percentages of the same stat add up
    /// (+20% and +10% = +30%), so the order in which things are picked up never matters.
    /// </summary>
    public sealed class StatSheet
    {
        /// <summary>However many reductions stack up, a value never drops below this share of its base.</summary>
        public const float MinFactor = 0.2f;

        private static readonly int StatCount = Enum.GetValues(typeof(StatType)).Length;

        private readonly float[] _flat = new float[StatCount];
        private readonly float[] _percent = new float[StatCount];

        public void Add(IReadOnlyList<StatModifier> modifiers)
        {
            for (int i = 0; i < modifiers.Count; i++)
            {
                StatModifier modifier = modifiers[i];
                float[] target = modifier.Kind == StatModifier.ModifierKind.Percent ? _percent : _flat;
                target[(int)modifier.Stat] += modifier.Value;
            }
        }

        public float Evaluate(StatType stat, float baseValue) =>
            (baseValue + _flat[(int)stat]) * Math.Max(MinFactor, 1f + _percent[(int)stat] / 100f);
    }
}
