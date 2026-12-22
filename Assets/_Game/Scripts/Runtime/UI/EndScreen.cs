using Game.Core;
using Game.Run;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// End of the run (GDD ch. 10): "Victory" or "You died", the floor reached, Restart / Main menu.
    /// Works with a <see cref="RunManager"/>, or only with the player's Health in test scenes.
    /// </summary>
    public sealed class EndScreen : MonoBehaviour
    {
        [Tooltip("Optional: gives victory and the floor reached.")]
        [SerializeField] private RunManager _run;

        [Tooltip("Used when there is no RunManager (sandbox scenes): shows the screen on death.")]
        [SerializeField] private Health _player;

        [SerializeField] private RunConfig _config;
        [SerializeField] private GameObject _panel;
        [SerializeField] private Text _title;
        [SerializeField] private Text _details;
        [SerializeField] private Button _restart;
        [SerializeField] private Button _mainMenu;

        [SerializeField] private string _victoryTitle = "Victory";

        [Tooltip("Shows the floor reached. Off in the tutorial, which has no floors.")]
        [SerializeField] private bool _showFloorReached = true;

        private void Awake()
        {
            _panel.SetActive(false);
            _restart.onClick.AddListener(SceneLoader.ReloadCurrent);
            _mainMenu.onClick.AddListener(() => SceneLoader.Load(_config.MainMenuScene));
            _mainMenu.gameObject.SetActive(_config != null && !string.IsNullOrEmpty(_config.MainMenuScene));
        }

        private void OnEnable()
        {
            if (_run != null)
                _run.RunEnded += Show;
            else if (_player != null)
                _player.Died += OnPlayerDied;
        }

        private void OnDisable()
        {
            if (_run != null)
                _run.RunEnded -= Show;
            if (_player != null)
                _player.Died -= OnPlayerDied;
        }

        private void OnPlayerDied() => Show(false);

        private void Show(bool victory)
        {
            _title.text = victory ? _victoryTitle : "You died";
            _details.text = _run != null && _showFloorReached ? $"Floor reached: {_run.CurrentFloor} / {_run.FloorCount}" : "";
            _panel.SetActive(true);
            GameTime.Freeze(this);
        }
    }
}
