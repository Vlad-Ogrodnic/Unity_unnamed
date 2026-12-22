using System;
using System.Collections.Generic;
using Game.Items;
using Game.Player;
using Game.Rooms;
using UnityEngine;

namespace Game.Economy
{
    /// <summary>
    /// Offers a few items, of which the player takes one; the others disappear (GDD ch. 2).
    /// The offer is rolled on the first visit, so it never contains something the player already owns.
    /// </summary>
    [RequireComponent(typeof(Room))]
    public sealed class ChoiceRoom : MonoBehaviour
    {
        [SerializeField] private ItemCatalog _catalog;
        [SerializeField] private ItemPedestal[] _pedestals = Array.Empty<ItemPedestal>();

        private Room _room;
        private bool _offered;

        private void Awake()
        {
            _room = GetComponent<Room>();
            foreach (ItemPedestal pedestal in _pedestals)
                pedestal.Show(null);
        }

        private void OnEnable()
        {
            _room.PlayerEntered += OnPlayerEntered;
            foreach (ItemPedestal pedestal in _pedestals)
                pedestal.Taken += OnTaken;
        }

        private void OnDisable()
        {
            _room.PlayerEntered -= OnPlayerEntered;
            foreach (ItemPedestal pedestal in _pedestals)
                pedestal.Taken -= OnTaken;
        }

        private void OnPlayerEntered(Room room, Transform player)
        {
            if (_offered || !player.TryGetComponent(out PlayerItems items))
                return;

            _offered = true;
            List<ItemDefinition> offer = ItemCatalog.PickOffer(_catalog.Items, items.Owned, _pedestals.Length, new System.Random());
            for (int i = 0; i < _pedestals.Length; i++)
                _pedestals[i].Show(i < offer.Count ? offer[i] : null);
        }

        private void OnTaken(ItemPedestal _)
        {
            foreach (ItemPedestal pedestal in _pedestals)
                pedestal.Show(null);
        }
    }
}
