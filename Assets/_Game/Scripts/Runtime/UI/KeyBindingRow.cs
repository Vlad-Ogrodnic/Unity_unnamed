using System;
using Game.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>One line of the Controls settings: a button showing the key of one action.</summary>
    [DisallowMultipleComponent]
    public sealed class KeyBindingRow : MonoBehaviour
    {
        [SerializeField] private BindableAction _action;
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _keyLabel;

        public BindableAction Action => _action;

        public event Action<KeyBindingRow> Clicked;

        private void Awake() => _button.onClick.AddListener(() => Clicked?.Invoke(this));

        public void ShowKey(string keyName) => _keyLabel.text = keyName.ToUpperInvariant();

        public void ShowWaiting() => _keyLabel.text = "PRESS A KEY...";
    }
}
