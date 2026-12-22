using System;

namespace Game.Player
{
    /// <summary>What the player carries, as plain logic. Starts empty except for the starting bombs (GDD ch. 2 and 7).</summary>
    public sealed class InventoryState
    {
        public int Potions { get; private set; }
        public int MaxPotions { get; private set; }
        public int Bombs { get; private set; }
        public int MaxBombs { get; }
        public int Coins { get; private set; }

        public InventoryState(int maxPotions, int maxBombs = 0, int startingBombs = 0)
        {
            if (maxPotions < 0)
                throw new ArgumentOutOfRangeException(nameof(maxPotions));
            if (maxBombs < 0)
                throw new ArgumentOutOfRangeException(nameof(maxBombs));
            MaxPotions = maxPotions;
            MaxBombs = maxBombs;
            Bombs = Math.Min(Math.Max(0, startingBombs), maxBombs);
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

        /// <summary>For continuing a saved run.</summary>
        public void Restore(int coins, int potions, int bombs)
        {
            Coins = Math.Max(0, coins);
            Potions = Math.Min(Math.Max(0, potions), MaxPotions);
            Bombs = Math.Min(Math.Max(0, bombs), MaxBombs);
        }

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

        /// <summary>Adds bombs only if all of them fit, like potions.</summary>
        public bool TryAddBombs(int amount)
        {
            if (amount <= 0 || Bombs + amount > MaxBombs)
                return false;

            Bombs += amount;
            return true;
        }

        public bool TryConsumeBomb()
        {
            if (Bombs <= 0)
                return false;

            Bombs--;
            return true;
        }
    }
}
