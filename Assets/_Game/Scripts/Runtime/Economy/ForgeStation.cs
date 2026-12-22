using Game.Core;
using UnityEngine;

namespace Game.Economy
{
    /// <summary>Sells one Forge upgrade, any number of times (GDD ch. 7, Forge).</summary>
    public sealed class ForgeStation : MonoBehaviour, IInteractable
    {
        [SerializeField] private ForgeUpgrade _upgrade;
        [SerializeField] private Transform _promptAnchor;

        [Tooltip("Placeholder tinted with the upgrade's colour.")]
        [SerializeField] private Renderer _itemRenderer;

        private int _shownPrice = -1;

        public string Prompt { get; private set; } = string.Empty;
        public Vector3 PromptPosition => _promptAnchor.position;

        private void Awake() => _itemRenderer.material.color = _upgrade.Color;

        public bool CanInteract(PlayerContext player)
        {
            if (player.Upgrades == null)
                return false;

            // The price depends on what this player already bought; rebuild the text only when it changes.
            int price = player.Upgrades.PriceOf(_upgrade);
            if (price != _shownPrice)
            {
                _shownPrice = price;
                Prompt = $"{_upgrade.DisplayName}\n{_upgrade.Description}\nBuy: {price} coins";
            }
            return true;
        }

        public void Interact(PlayerContext player) => player.Upgrades.TryBuy(_upgrade);
    }
}
