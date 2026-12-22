using Game.Run;
using UnityEngine;
using UnityEngine.Serialization;

namespace Game.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [Header("Menu Panels")]
        [SerializeField, FormerlySerializedAs("mainMenuPanel")] private GameObject _mainMenuPanel;
        [SerializeField, FormerlySerializedAs("loadGamePanel")] private GameObject _loadGamePanel;
        [SerializeField, FormerlySerializedAs("settingsPanel")] private GameObject _settingsPanel;

        [SerializeField] private LoadGameScreen _loadGame;

        [Tooltip("Scene loaded by Tutorial. Must be in the build list.")]
        [SerializeField] private string _tutorialScene = "Tutorial";

        private void Start()
        {
            ShowMainMenu();
        }

        public void ShowMainMenu()
        {
            _mainMenuPanel.SetActive(true);
            _loadGamePanel.SetActive(false);
            _settingsPanel.SetActive(false);
        }

        public void ShowLoadGame()
        {
            _mainMenuPanel.SetActive(false);
            _loadGamePanel.SetActive(true);
            _settingsPanel.SetActive(false);
        }

        public void ShowSettings()
        {
            _mainMenuPanel.SetActive(false);
            _loadGamePanel.SetActive(false);
            _settingsPanel.SetActive(true);
        }

        /// <summary>A new run. With every save slot used, the player first picks the one to replace.</summary>
        public void PlayGame()
        {
            if (_loadGame.TryStartNewRun())
                return;
            ShowLoadGame();
            _loadGame.AskWhichToReplace();
        }

        public void PlayTutorial() => SceneLoader.Load(_tutorialScene);

        public void QuitGame() => Application.Quit();
    }
}
