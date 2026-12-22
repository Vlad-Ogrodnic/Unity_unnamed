using Game.Core;
using Game.Player;
using Game.Run;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Esc pauses (GDD ch. 10): Resume / Main menu. The rest of the panel fills itself when it is shown:
    /// <see cref="PauseVolumeSliders"/> and <see cref="OwnedItemsView"/>.
    /// </summary>
    public sealed class PauseMenu : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private RunManager _run;
        [SerializeField] private RunConfig _config;
        [SerializeField] private InventoryScreen _inventory;
        [SerializeField] private GameObject _panel;
        [SerializeField] private Button _resume;
        [SerializeField] private Button _mainMenu;

        public bool IsPaused { get; private set; }

        private void Awake()
        {
            _panel.SetActive(false);
            _resume.onClick.AddListener(() => SetPaused(false));
            _mainMenu.onClick.AddListener(() => SceneLoader.Load(_config.MainMenuScene));
            _mainMenu.gameObject.SetActive(!string.IsNullOrEmpty(_config.MainMenuScene));
        }

        private void OnEnable() => _input.PausePressed += OnPausePressed;

        private void OnDisable()
        {
            _input.PausePressed -= OnPausePressed;
            if (IsPaused)
                SetPaused(false);
        }

        private void OnPausePressed()
        {
            if (_run != null && _run.HasEnded)
                return;
            // Esc closes the inventory first.
            if (_inventory.Close())
                return;
            SetPaused(!IsPaused);
        }

        private void SetPaused(bool paused)
        {
            IsPaused = paused;
            _panel.SetActive(paused);
            if (paused)
                GameTime.Freeze(this);
            else
                GameTime.Release(this);
        }
    }
}
