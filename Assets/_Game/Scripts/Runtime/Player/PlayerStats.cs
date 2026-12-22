using System;
using System.Collections.Generic;
using Game.Core;
using Game.Items;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// The player's current values: base values from the configs plus everything taken this run
    /// (items, Forge upgrades). Lasts as long as the player object, so a restart starts clean.
    /// </summary>
    [DefaultExecutionOrder(-60)]
    public sealed class PlayerStats : MonoBehaviour, IStatProvider
    {
        [SerializeField] private PlayerConfig _config;
        [SerializeField] private Health _health;

        private readonly StatSheet _sheet = new StatSheet();

        public event Action Changed;

        public float Evaluate(StatType stat, float baseValue) => _sheet.Evaluate(stat, baseValue);

        public void Apply(IReadOnlyList<StatModifier> modifiers)
        {
            _sheet.Add(modifiers);

            int maxHealth = Mathf.Max(1, this.EvaluateIntOr(StatType.MaxHealth, _config.MaxHealth));
            if (maxHealth != _health.Max)
                _health.SetMax(maxHealth);
            Changed?.Invoke();
        }
    }
}
