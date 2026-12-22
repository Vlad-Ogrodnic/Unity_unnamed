using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class SettingsController : MonoBehaviour
    {
        [Header("Category Panels")]
        [SerializeField, FormerlySerializedAs("audioPanel")] private GameObject _audioPanel;
        [SerializeField, FormerlySerializedAs("graphicsPanel")] private GameObject _graphicsPanel;
        [SerializeField, FormerlySerializedAs("controlsPanel")] private GameObject _controlsPanel;

        [Header("Category Buttons")]
        [SerializeField, FormerlySerializedAs("audioButton")] private Button _audioButton;
        [SerializeField, FormerlySerializedAs("graphicsButton")] private Button _graphicsButton;
        [SerializeField, FormerlySerializedAs("controlsButton")] private Button _controlsButton;

        [Header("Category Colors")]
        [SerializeField, FormerlySerializedAs("selectedColor")] private Color _selectedColor = Color.white;
        [SerializeField, FormerlySerializedAs("unselectedColor")] private Color _unselectedColor =
            new Color(0.65f, 0.65f, 0.65f, 1f);

        private void OnEnable()
        {
            ShowAudio();
        }

        public void ShowAudio()
        {
            ShowCategory(_audioPanel, _audioButton);
        }

        public void ShowGraphics()
        {
            ShowCategory(_graphicsPanel, _graphicsButton);
        }

        public void ShowControls()
        {
            ShowCategory(_controlsPanel, _controlsButton);
        }

        private void ShowCategory(GameObject activePanel, Button activeButton)
        {
            _audioPanel.SetActive(activePanel == _audioPanel);
            _graphicsPanel.SetActive(activePanel == _graphicsPanel);
            _controlsPanel.SetActive(activePanel == _controlsPanel);

            _audioButton.image.color =
                activeButton == _audioButton ? _selectedColor : _unselectedColor;

            _graphicsButton.image.color =
                activeButton == _graphicsButton ? _selectedColor : _unselectedColor;

            _controlsButton.image.color =
                activeButton == _controlsButton ? _selectedColor : _unselectedColor;
        }
    }
}
