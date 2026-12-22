using TMPro;
using UnityEngine;

namespace Game.Economy
{
    /// <summary>Lives on the <c>Visual</c> of a pedestal or Forge stand: shows what is on offer and its price tag.</summary>
    public sealed class StandVisual : MonoBehaviour
    {
        [Tooltip("Parent of the offered thing's model.")]
        [SerializeField] private Transform _modelAnchor;

        [Tooltip("Placeholder tinted with the offer's colour, used only when it has no model.")]
        [SerializeField] private Renderer _fallback;

        [Tooltip("The price. Empty on item pedestals: no price means free.")]
        [SerializeField] private TMP_Text _label;

        private GameObject _model;

        /// <summary>Replaces whatever was on the stand.</summary>
        public void Show(GameObject modelPrefab, Color fallbackColor)
        {
            Clear();
            bool hasModel = modelPrefab != null;
            _fallback.gameObject.SetActive(!hasModel);
            if (hasModel)
                _model = Instantiate(modelPrefab, _modelAnchor);
            else
                _fallback.material.color = fallbackColor;
        }

        public void SetLabel(string text) => _label.text = text;

        public void Clear()
        {
            if (_model != null)
                Destroy(_model);
            _model = null;
            _fallback.gameObject.SetActive(false);
        }
    }
}
