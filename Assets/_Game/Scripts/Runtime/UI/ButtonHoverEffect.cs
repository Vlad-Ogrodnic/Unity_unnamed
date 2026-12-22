using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class ButtonHoverEffect : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerDownHandler,
        IPointerUpHandler
    {
        [Header("Animation Settings")]
        [SerializeField, FormerlySerializedAs("hoverScale")] private float _hoverScale = 1.07f;
        [SerializeField, FormerlySerializedAs("pressedScale")] private float _pressedScale = 0.96f;
        [SerializeField, FormerlySerializedAs("animationSpeed")] private float _animationSpeed = 15f;

        private Vector3 _originalScale;
        private Vector3 _targetScale;
        private bool _isHovered;
        private Button _button;

        private void Awake()
        {
            _originalScale = transform.localScale;
            _targetScale = _originalScale;

            _button = GetComponent<Button>();

            GetComponent<Image>().alphaHitTestMinimumThreshold = 0.1f;
        }

        private void Update()
        {
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                _targetScale,
                Time.unscaledDeltaTime * _animationSpeed
            );
        }

        private bool CanInteract()
        {
            return _button != null &&
                   _button.isActiveAndEnabled &&
                   _button.IsInteractable();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!CanInteract()) return;

            _isHovered = true;
            _targetScale = _originalScale * _hoverScale;

            MenuSoundController.Instance?.PlayHover();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovered = false;
            _targetScale = _originalScale;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!CanInteract()) return;
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            _targetScale = _originalScale * _pressedScale;

            MenuSoundController.Instance?.PlayClick();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            _targetScale = _isHovered && CanInteract()
                ? _originalScale * _hoverScale
                : _originalScale;
        }

        private void OnDisable()
        {
            _isHovered = false;
            _targetScale = _originalScale;
            transform.localScale = _originalScale;
        }
    }
}
