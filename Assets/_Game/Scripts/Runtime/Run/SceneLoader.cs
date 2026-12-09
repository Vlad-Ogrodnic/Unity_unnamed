using Game.Core;
using UnityEngine.SceneManagement;

namespace Game.Run
{
    /// <summary>Scene changes from menus. Always releases frozen game time first.</summary>
    public static class SceneLoader
    {
        public static void ReloadCurrent()
        {
            GameTime.Reset();
            Scene scene = SceneManager.GetActiveScene();
            if (scene.buildIndex >= 0)
            {
                SceneManager.LoadScene(scene.buildIndex);
                return;
            }
#if UNITY_EDITOR
            // Sandbox scenes aren't in the build list; load them by path in the editor.
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#endif
        }

        public static void Load(string sceneName)
        {
            GameTime.Reset();
            SceneManager.LoadScene(sceneName);
        }
    }
}
