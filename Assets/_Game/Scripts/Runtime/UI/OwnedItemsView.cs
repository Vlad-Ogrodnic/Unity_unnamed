using System.Collections.Generic;
using System.Text;
using Game.Economy;
using Game.Items;
using Game.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// The pause menu's list of what the player has this run: passive items with what they do, then Forge upgrades
    /// with how often each was bought. Filled when it is shown; nothing can change while the game is paused.
    /// </summary>
    public sealed class OwnedItemsView : MonoBehaviour
    {
        [SerializeField] private PlayerItems _items;
        [SerializeField] private PlayerUpgrades _upgrades;

        [Tooltip("Left column: headings and names.")]
        [SerializeField] private Text _names;

        [Tooltip("Right column: descriptions. Same font, size and line spacing as the names, so the lines match.")]
        [SerializeField] private Text _descriptions;

        [SerializeField] private Color _headingColor = new Color(1f, 0.82f, 0.4f);

        private void OnEnable()
        {
            var names = new StringBuilder();
            var descriptions = new StringBuilder();

            AddHeading(names, descriptions, "Items");
            foreach (ItemDefinition item in _items.Owned)
                AddLine(names, descriptions, item.DisplayName, item.Description);
            if (_items.Owned.Count == 0)
                AddLine(names, descriptions, "No items yet", "");

            if (_upgrades.Purchases.Count > 0)
            {
                AddLine(names, descriptions, "", "");
                AddHeading(names, descriptions, "Forge upgrades");
                foreach (KeyValuePair<ForgeUpgrade, int> purchase in _upgrades.Purchases)
                    AddLine(names, descriptions, $"{purchase.Key.DisplayName} x{purchase.Value}", "");
            }

            _names.text = names.ToString();
            _descriptions.text = descriptions.ToString();
        }

        private void AddHeading(StringBuilder names, StringBuilder descriptions, string heading) =>
            AddLine(names, descriptions, $"<color=#{ColorUtility.ToHtmlStringRGB(_headingColor)}><b>{heading}</b></color>", "");

        private static void AddLine(StringBuilder names, StringBuilder descriptions, string name, string description)
        {
            names.Append(name).Append('\n');
            descriptions.Append(description).Append('\n');
        }
    }
}
