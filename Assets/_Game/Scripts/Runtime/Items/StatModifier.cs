using System;
using UnityEngine;

namespace Game.Items
{
    /// <summary>One change to one stat, e.g. "+20% ranged damage" or "+1 max HP".</summary>
    [Serializable]
    public struct StatModifier
    {
        public enum ModifierKind
        {
            /// <summary>Added to the base value.</summary>
            Flat,

            /// <summary>Percent of the base value; 20 = +20%, -25 = -25%.</summary>
            Percent
        }

        [SerializeField] private StatType _stat;
        [SerializeField] private ModifierKind _kind;
        [SerializeField] private float _value;

        public StatType Stat => _stat;
        public ModifierKind Kind => _kind;
        public float Value => _value;

        public StatModifier(StatType stat, ModifierKind kind, float value)
        {
            _stat = stat;
            _kind = kind;
            _value = value;
        }
    }
}
