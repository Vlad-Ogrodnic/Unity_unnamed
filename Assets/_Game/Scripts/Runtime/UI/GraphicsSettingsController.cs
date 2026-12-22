using System.Collections.Generic;
using Game.Feedback;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>Graphics settings. Like the audio settings, Apply saves the choices and Back drops them.</summary>
    [DisallowMultipleComponent]
    public sealed class GraphicsSettingsController : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown _resolutionDropdown;
        [SerializeField] private Toggle _fullscreenToggle;
        [SerializeField] private Toggle _vSyncToggle;

        [Tooltip("Damage numbers over enemies.")]
        [SerializeField] private Toggle _damageNumbersToggle;

        private readonly List<Vector2Int> _resolutions = new List<Vector2Int>();

        private void Start() => RestoreSavedGraphics();

        public void Apply()
        {
            DisplaySettings.Save(_resolutions[_resolutionDropdown.value], _fullscreenToggle.isOn, _vSyncToggle.isOn);
            FeedbackSettings.ShowDamageNumbers = _damageNumbersToggle.isOn;
        }

        public void RestoreSavedGraphics()
        {
            RefreshResolutions();
            _fullscreenToggle.isOn = DisplaySettings.Fullscreen;
            _vSyncToggle.isOn = DisplaySettings.VSync;
            _damageNumbersToggle.isOn = FeedbackSettings.ShowDamageNumbers;
        }

        private void RefreshResolutions()
        {
            // The current size is always listed: a window (or the Editor's Game view) can have a size the
            // monitor doesn't report. The same size appears once per refresh rate in Screen.resolutions.
            Vector2Int current = DisplaySettings.Resolution;
            _resolutions.Clear();
            _resolutions.Add(current);
            foreach (Resolution supported in Screen.resolutions)
            {
                var size = new Vector2Int(supported.width, supported.height);
                if (!_resolutions.Contains(size))
                    _resolutions.Add(size);
            }
            _resolutions.Sort((a, b) => a.x != b.x ? b.x.CompareTo(a.x) : b.y.CompareTo(a.y));

            var options = new List<string>(_resolutions.Count);
            foreach (Vector2Int size in _resolutions)
                options.Add($"{size.x} x {size.y}");
            _resolutionDropdown.ClearOptions();
            _resolutionDropdown.AddOptions(options);
            _resolutionDropdown.SetValueWithoutNotify(_resolutions.IndexOf(current));
        }
    }
}
