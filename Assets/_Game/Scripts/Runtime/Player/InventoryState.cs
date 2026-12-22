using System;

namespace Game.Player
{
    /// <summary>What the player carries, as plain logic. Starts empty (GDD ch. 2, Resurse).</summary>
    public sealed class InventoryState
    {
        public int Potions { get; private set; }
        public int MaxPotions { get; private set; }
        public int Coins { get; private set; }

        public InventoryState(int maxPotions)
        {
            if (maxPotions < 0)
                throw new ArgumentOutOfRangeException(nameof(maxPotions));
            MaxPotions = maxPotions;
        }

        public bool HasRoomForPotion => Potions < MaxPotions;

        /// <summary>Adds potions only if all of them fit; otherwise nothing changes (the pickup stays on the floor).</summary>
        public bool TryAddPotions(int amount)
        {
            if (amount <= 0 || Potions + amount > MaxPotions)
                return false;

            Potions += amount;
            return true;
        }

        /// <summary>For items that raise the limit. Potions already carried are never lost.</summary>
        public void SetMaxPotions(int maxPotions) => MaxPotions = Math.Max(0, maxPotions);

        public void AddCoins(int amount)
        {
            if (amount > 0)
                Coins += amount;
        }

        /// <summary>Pays the whole price or nothing.</summary>
        public bool TrySpendCoins(int price)
        {
            if (price < 0 || Coins < price)
                return false;

            Coins -= price;
            return true;
        }

        public bool TryConsumePotion()
        {
            if (Potions <= 0)
                return false;

            Potions--;
            return true;
        }
    }
}
