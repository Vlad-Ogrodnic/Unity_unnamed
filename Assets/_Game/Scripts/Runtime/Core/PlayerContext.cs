using Game.Player;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// What an interactable may access on the player.
    /// </summary>
    public sealed class PlayerContext
    {
        public GameObject Player { get; }
        public Health Health { get; }
        public PlayerInventory Inventory { get; }
        public PlayerItems Items { get; }
        public PlayerUpgrades Upgrades { get; }

        public PlayerContext(GameObject player)
        {
            Player = player;
            Health = player.GetComponent<Health>();
            Inventory = player.GetComponent<PlayerInventory>();
            Items = player.GetComponent<PlayerItems>();
            Upgrades = player.GetComponent<PlayerUpgrades>();
        }
    }
}
