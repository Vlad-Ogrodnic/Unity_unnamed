using Game.Core;
using Game.Player;
using Game.Rooms;
using UnityEngine;

namespace Game.Economy
{
    /// <summary>Sells one Forge upgrade, any number of times (GDD ch. 7, Forge).</summary>
    public sealed class ForgeStation : MonoBehaviour, IInteractable
    {
        [SerializeField] private ForgeUpgrade _upgrade;
        [SerializeField] private Transform _promptAnchor;
        [SerializeField] private StandVisual _visual;

        private Room _room;
        private int _shownPrice = -1;

        public string Prompt { get; private set; } = string.Empty;
        public Vector3 PromptPosition => _promptAnchor.position;

        private void Awake()
        {
            _room = GetComponentInParent<Room>();
            _visual.Show(_upgrade.Model, _upgrade.Color);
            ShowPrice(_upgrade.PriceAfter(0));
        }

        private void OnEnable()
        {
            if (_room != null)
                _room.PlayerEntered += OnPlayerEntered;
        }

        private void OnDisable()
        {
            if (_room != null)
                _room.PlayerEntered -= OnPlayerEntered;
        }

        public bool CanInteract(PlayerContext player)
        {
            if (player.Upgrades == null)
                return false;

            ShowPrice(player.Upgrades.PriceOf(_upgrade));
            return true;
        }

        public void Interact(PlayerContext player)
        {
            if (player.Upgrades.TryBuy(_upgrade))
                ShowPrice(player.Upgrades.PriceOf(_upgrade));
        }

        // The price depends on what this player already bought, also in the Forges of earlier floors.
        private void OnPlayerEntered(Room _, Transform player)
        {
            if (player.TryGetComponent(out PlayerUpgrades upgrades))
                ShowPrice(upgrades.PriceOf(_upgrade));
        }

        // Rebuilds the texts only when the price changes.
        private void ShowPrice(int price)
        {
            if (price == _shownPrice)
                return;

            _shownPrice = price;
            Prompt = $"{_upgrade.DisplayName}\n{_upgrade.Description}\nBuy: {price} coins";
            _visual.SetLabel(price.ToString());
        }
    }
}
