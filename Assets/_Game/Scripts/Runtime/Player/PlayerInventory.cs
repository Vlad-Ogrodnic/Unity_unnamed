using System;
using Game.Items;
using UnityEngine;

namespace Game.Player
{
    /// <summary>The player's consumables and coins. UI and feedback listen to <see cref="Changed"/>.</summary>
    public sealed class PlayerInventory : MonoBehaviour
    {
        [SerializeField] private PlayerConfig _config;
        [SerializeField] private PlayerStats _stats;

        private InventoryState _state;

        public event Action Changed;

        public int Potions => _state.Potions;
        public int MaxPotions => _state.MaxPotions;
        public int Bombs => _state.Bombs;
        public int MaxBombs => _state.MaxBombs;
        public int Coins => _state.Coins;
        public bool HasRoomForPotion => _state.HasRoomForPotion;

        private void Awake()
        {
            _state = new InventoryState(_config.MaxPotions, _config.MaxBombs, _config.StartingBombs);
        }

        private void OnEnable()
        {
            if (_stats != null)
                _stats.Changed += OnStatsChanged;
        }

        private void OnDisable()
        {
            if (_stats != null)
                _stats.Changed -= OnStatsChanged;
        }

        private void OnStatsChanged()
        {
            int max = _stats.EvaluateIntOr(StatType.MaxPotions, _config.MaxPotions);
            if (max == _state.MaxPotions)
                return;

            _state.SetMaxPotions(max);
            Changed?.Invoke();
        }

        /// <summary>For continuing a saved run, after what raises the limits.</summary>
        public void Restore(int coins, int potions, int bombs)
        {
            _state.Restore(coins, potions, bombs);
            Changed?.Invoke();
        }

        public void AddCoins(int amount)
        {
            _state.AddCoins(amount);
            Changed?.Invoke();
        }

        public bool TrySpendCoins(int price)
        {
            if (!_state.TrySpendCoins(price))
                return false;

            Changed?.Invoke();
            return true;
        }

        public bool TryAddPotions(int amount)
        {
            if (!_state.TryAddPotions(amount))
                return false;

            Changed?.Invoke();
            return true;
        }

        public bool TryConsumePotion()
        {
            if (!_state.TryConsumePotion())
                return false;

            Changed?.Invoke();
            return true;
        }

        public bool TryAddBombs(int amount)
        {
            if (!_state.TryAddBombs(amount))
                return false;

            Changed?.Invoke();
            return true;
        }

        public bool TryConsumeBomb()
        {
            if (!_state.TryConsumeBomb())
                return false;

            Changed?.Invoke();
            return true;
        }
    }
}
