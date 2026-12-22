using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Items
{
    /// <summary>A passive item (GDD ch. 7, Items pasive). Everything it does is a list of stat modifiers.</summary>
    [CreateAssetMenu(menuName = "Game/Item", fileName = "Item")]
    public sealed class ItemDefinition : ScriptableObject
    {
        [SerializeField] private string _displayName;

        [Tooltip("What it does, in a few words, shown when the player stands next to it.")]
        [SerializeField] private string _description;

        [SerializeField] private StatModifier[] _modifiers = Array.Empty<StatModifier>();

        [Tooltip("HP restored when picked up.")]
        [SerializeField, Min(0)] private int _healOnPickup;

        [Tooltip("Potions received when picked up, as many as fit.")]
        [SerializeField, Min(0)] private int _potionsOnPickup;

        [Tooltip("Shown on its pedestal. Graphics only, about 0.7 m, tilted towards the camera.")]
        [SerializeField] private GameObject _model;

        [Tooltip("Shown in the inventory.")]
        [SerializeField] private Sprite _icon;

        [Tooltip("Colour of the placeholder on its pedestal while it has no model.")]
        [SerializeField] private Color _color = Color.white;

        public string DisplayName => _displayName;
        public string Description => _description;
        public IReadOnlyList<StatModifier> Modifiers => _modifiers;
        public int HealOnPickup => _healOnPickup;
        public int PotionsOnPickup => _potionsOnPickup;
        public GameObject Model => _model;
        public Sprite Icon => _icon;
        public Color Color => _color;
    }
}
