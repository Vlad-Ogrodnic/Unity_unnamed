using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Slider))]
    public sealed class SliderPercentageLabel : MonoBehaviour
    {
        [SerializeField] private TMP_Text _label;

        private Slider _slider;

        private void Awake() => _slider = GetComponent<Slider>();

        private void OnEnable()
        {
            _slider.onValueChanged.AddListener(RefreshLabel);
            RefreshLabel(_slider.value);
        }

        private void OnDisable() => _slider.onValueChanged.RemoveListener(RefreshLabel);

        private void RefreshLabel(float value)
        {
            int percentage = Mathf.RoundToInt(Mathf.InverseLerp(_slider.minValue, _slider.maxValue, value) * 100f);
            _label.SetText("{0}%", percentage);
        }
    }
}
