using Game.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Controls settings (GDD ch. 10): click a row, press the new key. Like the audio settings, changes
    /// (also "Reset to defaults") are kept by Apply and dropped by Back.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ControlsSettingsController : MonoBehaviour
    {
        [SerializeField] private KeyBindingRow[] _rows;
        [SerializeField] private Button _resetButton;

        [Tooltip("Invisible full screen image over the menu. Catches mouse clicks while a new key is awaited.")]
        [SerializeField] private GameObject _clickBlocker;

        private InputBindings _bindings;
        private bool _waitingForKey;

        private void Awake()
        {
            _bindings = new InputBindings();
            _clickBlocker.SetActive(false);
            _resetButton.onClick.AddListener(ResetToDefaults);
            foreach (KeyBindingRow row in _rows)
                row.Clicked += OnRowClicked;
        }

        private void Start() => RefreshRows();

        private void OnDestroy() => _bindings?.Dispose();

        private void Update()
        {
            if (!_waitingForKey || _bindings.IsRebinding)
                return;

            _waitingForKey = false;
            _clickBlocker.SetActive(false);
            RefreshRows();
        }

        public void Apply() => _bindings.Save();

        public void RestoreSavedBindings()
        {
            _bindings.RestoreSaved();
            RefreshRows();
        }

        private void ResetToDefaults()
        {
            _bindings.ResetToDefaults();
            RefreshRows();
        }

        private void OnRowClicked(KeyBindingRow row)
        {
            if (_waitingForKey)
                return;

            _waitingForKey = true;
            _clickBlocker.SetActive(true);
            // Otherwise binding Space or Enter would also press the selected button.
            EventSystem.current.SetSelectedGameObject(null);
            row.ShowWaiting();
            _bindings.StartRebind(row.Action);
        }

        private void RefreshRows()
        {
            foreach (KeyBindingRow row in _rows)
                row.ShowKey(_bindings.GetKeyName(row.Action));
        }
    }
}
