using System;
using System.Collections.Generic;
using Game.Core;
using Game.Economy;
using UnityEngine;

namespace Game.Player
{
    /// <summary>Forge purchases of this run: pays, applies the upgrade and remembers how often each was bought.</summary>
    public sealed class PlayerUpgrades : MonoBehaviour
    {
        public enum DenyReason
        {
            NotEnoughCoins,
            PotionsFull
        }

        [SerializeField] private PlayerStats _stats;
        [SerializeField] private PlayerInventory _inventory;
        [SerializeField] private Health _health;

        private readonly Dictionary<ForgeUpgrade, int> _purchases = new Dictionary<ForgeUpgrade, int>();

        public event Action Purchased;

        /// <summary>A purchase that didn't happen, for a visual hint.</summary>
        public event Action<DenyReason> PurchaseDenied;

        /// <summary>Upgrades bought this run and how many times each.</summary>
        public IReadOnlyDictionary<ForgeUpgrade, int> Purchases => _purchases;

        public int PriceOf(ForgeUpgrade upgrade) => upgrade.PriceAfter(TimesBought(upgrade));

        public bool TryBuy(ForgeUpgrade upgrade)
        {
            if (upgrade.Potions > 0 && _inventory.Potions + upgrade.Potions > _inventory.MaxPotions)
            {
                PurchaseDenied?.Invoke(DenyReason.PotionsFull);
                return false;
            }
            if (!_inventory.TrySpendCoins(PriceOf(upgrade)))
            {
                PurchaseDenied?.Invoke(DenyReason.NotEnoughCoins);
                return false;
            }

            _purchases[upgrade] = TimesBought(upgrade) + 1;
            _stats.Apply(upgrade.Modifiers);
            // After the modifiers, so +1 max HP can fill the new HP.
            _health.Heal(upgrade.HealAmount);
            _inventory.TryAddPotions(upgrade.Potions);
            Purchased?.Invoke();
            return true;
        }

        /// <summary>For continuing a saved run: bought again, without paying and without what it gives at once.</summary>
        public void Restore(ForgeUpgrade upgrade, int times)
        {
            _purchases[upgrade] = TimesBought(upgrade) + times;
            for (int i = 0; i < times; i++)
                _stats.Apply(upgrade.Modifiers);
        }

        private int TimesBought(ForgeUpgrade upgrade) => _purchases.TryGetValue(upgrade, out int times) ? times : 0;
    }
}
