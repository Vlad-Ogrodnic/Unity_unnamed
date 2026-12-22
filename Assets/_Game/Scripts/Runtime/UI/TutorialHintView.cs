using System;
using System.Text;
using Game.Player;
using Game.Tutorial;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>Shows the tutorial's current text, with the player's own keys in place of {Fire}, {Move} etc.</summary>
    public sealed class TutorialHintView : MonoBehaviour
    {
        private static readonly BindableAction[] MoveKeys =
        {
            BindableAction.MoveUp, BindableAction.MoveLeft, BindableAction.MoveDown, BindableAction.MoveRight
        };

        [SerializeField] private TutorialDirector _director;
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private GameObject _panel;
        [SerializeField] private Text _label;

        private void Awake() => _panel.SetActive(false);

        private void OnEnable() => _director.HintChanged += Show;

        private void OnDisable() => _director.HintChanged -= Show;

        private void Show(string hint)
        {
            _panel.SetActive(!string.IsNullOrEmpty(hint));
            _label.text = WithKeys(hint);
        }

        private string WithKeys(string hint)
        {
            var text = new StringBuilder(hint);
            text.Replace("{Move}", $"<b>{string.Join(" ", Array.ConvertAll(MoveKeys, _input.GetKeyName))}</b>");
            foreach (BindableAction action in Enum.GetValues(typeof(BindableAction)))
                text.Replace($"{{{action}}}", $"<b>{_input.GetKeyName(action)}</b>");
            return text.ToString();
        }
    }
}
