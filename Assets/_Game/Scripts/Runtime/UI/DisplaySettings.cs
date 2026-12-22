using UnityEngine;

namespace Game.UI
{
    /// <summary>
    /// Resolution, fullscreen and vsync, saved in PlayerPrefs. A build restores its own window mode at
    /// startup (Unity saves it, also after Alt+Enter), so there the screen itself is the current value.
    /// The Editor's Game view ignores these settings, so there the saved values are only remembered.
    /// </summary>
    public static class DisplaySettings
    {
        private const string WidthKey = "Graphics.Width";
        private const string HeightKey = "Graphics.Height";
        private const string FullscreenKey = "Graphics.Fullscreen";
        private const string VSyncKey = "Graphics.VSync";

        public static Vector2Int Resolution => Application.isEditor
            ? new Vector2Int(PlayerPrefs.GetInt(WidthKey, Screen.width), PlayerPrefs.GetInt(HeightKey, Screen.height))
            : new Vector2Int(Screen.width, Screen.height);

        public static bool Fullscreen => Application.isEditor
            ? PlayerPrefs.GetInt(FullscreenKey, 1) != 0
            : Screen.fullScreen;

        public static bool VSync => PlayerPrefs.GetInt(VSyncKey, QualitySettings.vSyncCount) != 0;

        public static void Save(Vector2Int resolution, bool fullscreen, bool vSync)
        {
            PlayerPrefs.SetInt(WidthKey, resolution.x);
            PlayerPrefs.SetInt(HeightKey, resolution.y);
            PlayerPrefs.SetInt(FullscreenKey, fullscreen ? 1 : 0);
            PlayerPrefs.SetInt(VSyncKey, vSync ? 1 : 0);
            PlayerPrefs.Save();

            FullScreenMode mode = fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            Screen.SetResolution(resolution.x, resolution.y, mode);
            ApplyVSync();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ApplyVSync()
        {
            // In the Editor this would write the developer's choice into ProjectSettings/QualitySettings.asset.
            if (!Application.isEditor)
                QualitySettings.vSyncCount = VSync ? 1 : 0;
        }
    }
}
