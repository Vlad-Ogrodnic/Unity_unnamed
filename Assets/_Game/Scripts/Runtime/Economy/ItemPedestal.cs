using System;
using Game.Core;
using Game.Items;
using UnityEngine;

namespace Game.Economy
{
    /// <summary>One item on offer in a choice room. Hidden while it has no item.</summary>
    public sealed class ItemPedestal : MonoBehaviour, IInteractable
    {
        [SerializeField] private Transform _promptAnchor;

        [Tooltip("Placeholder tinted with the item's colour.")]
        [SerializeField] private Renderer _itemRenderer;

        private ItemDefinition _item;

        /// <summary>The player took the item from this pedestal.</summary>
        public event Action<ItemPedestal> Taken;

        public string Prompt { get; private set; } = string.Empty;
        public Vector3 PromptPosition => _promptAnchor.position;

        /// <summary>Puts an item on the pedestal, or hides the pedestal if there is none.</summary>
        public void Show(ItemDefinition item)
        {
            _item = item;
            gameObject.SetActive(item != null);
            if (item == null)
                return;

            Prompt = $"{item.DisplayName}\n{item.Description}\nTake";
            _itemRenderer.material.color = item.Color;
        }

        public bool CanInteract(PlayerContext player) => _item != null && player.Items != null;

        public void Interact(PlayerContext player)
        {
            ItemDefinition item = _item;
            _item = null;
            player.Items.Take(item);
            Taken?.Invoke(this);
        }
    }
}
