using System.Collections.Generic;
using System.Linq;
using Game.Items;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class ItemTests
    {
        [Test]
        public void Percentages_AddUp_OnTopOfFlatBonuses_AndNeverReachZero()
        {
            var sheet = new StatSheet();
            sheet.Add(new[]
            {
                new StatModifier(StatType.RangedDamage, StatModifier.ModifierKind.Percent, 20f),
                new StatModifier(StatType.RangedDamage, StatModifier.ModifierKind.Percent, 10f),
                new StatModifier(StatType.MaxHealth, StatModifier.ModifierKind.Flat, 1f),
                new StatModifier(StatType.MeleeCooldown, StatModifier.ModifierKind.Percent, -500f),
            });

            Assert.That(sheet.Evaluate(StatType.RangedDamage, 10f), Is.EqualTo(13f).Within(0.001f));
            Assert.That(sheet.Evaluate(StatType.MaxHealth, 6f), Is.EqualTo(7f));
            Assert.That(sheet.Evaluate(StatType.MeleeCooldown, 1f), Is.EqualTo(StatSheet.MinFactor).Within(0.001f));
        }

        [Test]
        public void Offer_HasDifferentItems_AndNeverAnOwnedOne()
        {
            List<ItemDefinition> pool = Enumerable.Range(0, 5).Select(_ => ScriptableObject.CreateInstance<ItemDefinition>()).ToList();
            try
            {
                var owned = new List<ItemDefinition> { pool[1], pool[3] };
                for (int seed = 0; seed < 30; seed++)
                {
                    List<ItemDefinition> offer = ItemCatalog.PickOffer(pool, owned, 3, new System.Random(seed));
                    Assert.That(offer, Is.EquivalentTo(new[] { pool[0], pool[2], pool[4] }));
                }
                owned.Add(pool[0]);
                Assert.That(ItemCatalog.PickOffer(pool, owned, 3, new System.Random(1)).Count, Is.EqualTo(2), "smaller offer when the pool runs out");
            }
            finally
            {
                pool.ForEach(Object.DestroyImmediate);
            }
        }

        [Test]
        public void Coins_ArePaidInFullOrNotAtAll()
        {
            var inventory = new InventoryState(3);
            inventory.AddCoins(10);

            Assert.That(inventory.TrySpendCoins(11), Is.False);
            Assert.That(inventory.Coins, Is.EqualTo(10));
            Assert.That(inventory.TrySpendCoins(10), Is.True);
            Assert.That(inventory.Coins, Is.EqualTo(0));
        }
    }
}
