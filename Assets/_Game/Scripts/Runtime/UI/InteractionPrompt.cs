using Game.Core;
using Game.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Shows the current interactable's prompt and the Interact key (e.g. "Climb (F)") above it on screen (GDD ch. 3).
    /// Simple placeholder; the HUD work may restyle it.
    /// </summary>
    public sealed class InteractionPrompt : MonoBehaviour
    {
        [SerializeField] private PlayerInteractor _interactor;
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private Camera _camera;
        [SerializeField] private Text _label;

        private RectTransform _labelRect;
        private RectTransform _canvasRect;
        private string _shownPrompt;

        private void Awake()
        {
            _labelRect = _label.rectTransform;
            _canvasRect = (RectTransform)_label.canvas.transform;
            _label.enabled = false;
        }

        private void LateUpdate()
        {
            IInteractable current = _interactor.Current;
            _label.enabled = current != null;
            if (current == null)
                return;

            // Rebuild the text only when it changes, to avoid allocating every frame.
            string prompt = current.Prompt;
            if (prompt != _shownPrompt)
            {
                _shownPrompt = prompt;
                _label.text = $"{prompt} ({_input.InteractKeyName})";
            }

            Vector2 screen = _camera.WorldToScreenPoint(current.PromptPosition);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRect, screen, null, out Vector2 local);
            _labelRect.anchoredPosition = local;
        }
    }
}
