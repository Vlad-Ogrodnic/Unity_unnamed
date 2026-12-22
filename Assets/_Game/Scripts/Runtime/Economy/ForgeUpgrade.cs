using System;
using System.Collections.Generic;
using Game.Items;
using UnityEngine;

namespace Game.Economy
{
    /// <summary>
    /// Something the Forge sells for coins (GDD ch. 7, Forge). Can be bought any number of times
    /// in a run; every purchase raises its price.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Forge Upgrade", fileName = "ForgeUpgrade")]
    public sealed class ForgeUpgrade : ScriptableObject
    {
        [SerializeField] private string _displayName;
        [SerializeField] private string _description;
        [SerializeField] private StatModifier[] _modifiers = Array.Empty<StatModifier>();

        [Tooltip("HP restored when bought.")]
        [SerializeField, Min(0)] private int _healAmount;

        [Tooltip("Potions given. Can't be bought while they don't fit.")]
        [SerializeField, Min(0)] private int _potions;

        [Tooltip("Price of the first purchase, in coins.")]
        [SerializeField, Min(0)] private int _basePrice = 10;

        [Tooltip("Added to the price after every purchase of this upgrade.")]
        [SerializeField, Min(0)] private int _priceStep = 5;

        [Tooltip("Shown on its stand. Graphics only, about 0.7 m, tilted towards the camera.")]
        [SerializeField] private GameObject _model;

        [Tooltip("Shown in the inventory.")]
        [SerializeField] private Sprite _icon;

        [Tooltip("Colour of the placeholder on its stand while it has no model.")]
        [SerializeField] private Color _color = Color.white;

        public string DisplayName => _displayName;
        public string Description => _description;
        public IReadOnlyList<StatModifier> Modifiers => _modifiers;
        public int HealAmount => _healAmount;
        public int Potions => _potions;
        public GameObject Model => _model;
        public Sprite Icon => _icon;
        public Color Color => _color;

        public int PriceAfter(int purchases) => _basePrice + _priceStep * purchases;
    }
}
