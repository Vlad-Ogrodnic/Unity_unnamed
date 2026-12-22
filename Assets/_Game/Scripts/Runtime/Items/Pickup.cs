using System;
using Game.Player;
using UnityEngine;

namespace Game.Items
{
    /// <summary>
    /// Taken automatically on touch if the player has room; otherwise it stays on the floor
    /// (GDD ch. 3, Pickups). Needs a trigger collider on the Pickup layer.
    /// </summary>
    public sealed class Pickup : MonoBehaviour
    {
        [SerializeField] private PickupKind _kind = PickupKind.Potion;
        [SerializeField, Min(1)] private int _amount = 1;

        /// <summary>The player took it; it disappears right after.</summary>
        public event Action Taken;

        public PickupKind Kind => _kind;
        public int Amount => _amount;

        // Enter and Stay can both arrive in the same physics step; give the pickup only once.
        private bool _taken;

        // Stay as well as Enter: a full player standing on it takes it as soon as there is room.
        private void OnTriggerEnter(Collider other) => TryGiveTo(other);

        private void OnTriggerStay(Collider other) => TryGiveTo(other);

        /// <summary>For drops whose size is rolled when they appear (coins).</summary>
        public void SetAmount(int amount) => _amount = Mathf.Max(1, amount);

        private void TryGiveTo(Collider other)
        {
            if (_taken)
                return;

            PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();
            if (inventory == null || !TryAdd(inventory))
                return;

            _taken = true;
            Taken?.Invoke();
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        private bool TryAdd(PlayerInventory inventory)
        {
            switch (_kind)
            {
                case PickupKind.Potion:
                    return inventory.TryAddPotions(_amount);
                case PickupKind.Coins:
                    inventory.AddCoins(_amount);
                    return true;
                case PickupKind.Bomb:
                    return inventory.TryAddBombs(_amount);
                default:
                    return false;
            }
        }
    }
}
