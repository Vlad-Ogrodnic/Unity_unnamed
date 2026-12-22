using System;
using System.Collections.Generic;
using Game.Core;
using Game.Items;
using UnityEngine;

namespace Game.Player
{
    /// <summary>The passive items taken this run. Taking one applies its modifiers for the rest of the run.</summary>
    public sealed class PlayerItems : MonoBehaviour
    {
        [SerializeField] private PlayerStats _stats;
        [SerializeField] private Health _health;

        private readonly List<ItemDefinition> _owned = new List<ItemDefinition>();

        public event Action<ItemDefinition> Taken;

        public IReadOnlyCollection<ItemDefinition> Owned => _owned;

        public void Take(ItemDefinition item)
        {
            _owned.Add(item);
            _stats.Apply(item.Modifiers);
            // After the modifiers, so an item that raises max HP can fill the new HP.
            _health.Heal(item.HealOnPickup);
            Taken?.Invoke(item);
        }
    }
}
