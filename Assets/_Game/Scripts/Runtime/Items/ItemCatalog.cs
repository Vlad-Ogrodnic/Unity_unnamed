using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Items
{
    /// <summary>Every passive item that can appear in a run.</summary>
    [CreateAssetMenu(menuName = "Game/Item Catalog", fileName = "ItemCatalog")]
    public sealed class ItemCatalog : ScriptableObject
    {
        [SerializeField] private ItemDefinition[] _items = Array.Empty<ItemDefinition>();

        public IReadOnlyList<ItemDefinition> Items => _items;

        /// <summary>
        /// Up to <paramref name="count"/> different random items, never one the player already owns
        /// (GDD ch. 7: an item appears once per run). Fewer when the pool runs out.
        /// </summary>
        public static List<ItemDefinition> PickOffer(IReadOnlyList<ItemDefinition> pool, IReadOnlyCollection<ItemDefinition> owned, int count, System.Random random)
        {
            var available = new List<ItemDefinition>();
            foreach (ItemDefinition item in pool)
            {
                if (item != null && !Contains(owned, item) && !available.Contains(item))
                    available.Add(item);
            }

            var offer = new List<ItemDefinition>();
            while (offer.Count < count && available.Count > 0)
            {
                int index = random.Next(available.Count);
                offer.Add(available[index]);
                available.RemoveAt(index);
            }
            return offer;
        }

        private static bool Contains(IReadOnlyCollection<ItemDefinition> items, ItemDefinition wanted)
        {
            foreach (ItemDefinition item in items)
            {
                if (item == wanted)
                    return true;
            }
            return false;
        }
    }
}
