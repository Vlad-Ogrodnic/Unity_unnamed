using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>One row of the inventory screen: an icon, a name and what it does.</summary>
    public sealed class InventoryEntry : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private Text _name;
        [SerializeField] private Text _description;

        /// <summary>Without an icon it shows a square of <paramref name="color"/>.</summary>
        public void Show(Sprite icon, Color color, string title, string description)
        {
            _icon.sprite = icon;
            _icon.color = icon != null ? Color.white : color;
            _name.text = title;
            _description.text = description;
        }
    }
}
