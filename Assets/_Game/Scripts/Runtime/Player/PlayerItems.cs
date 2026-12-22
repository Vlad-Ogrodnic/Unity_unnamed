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
        [SerializeField] private PlayerInventory _inventory;

        private readonly List<ItemDefinition> _owned = new List<ItemDefinition>();

        public event Action<ItemDefinition> Taken;

        public IReadOnlyCollection<ItemDefinition> Owned => _owned;

        public void Take(ItemDefinition item)
        {
            _owned.Add(item);
            _stats.Apply(item.Modifiers);
            // After the modifiers, so an item that raises a limit can also fill it.
            _health.Heal(item.HealOnPickup);
            for (int i = 0; i < item.PotionsOnPickup && _inventory.HasRoomForPotion; i++)
                _inventory.TryAddPotions(1);
            Taken?.Invoke(item);
        }

        /// <summary>For continuing a saved run: owned again, without what it gives only when picked up.</summary>
        public void Restore(ItemDefinition item)
        {
            _owned.Add(item);
            _stats.Apply(item.Modifiers);
        }
    }
}
