using Game.Enemies;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>On the Slime King's Visual: hops, the big jump out of the picture, the squash on landing, and the shadow that shows where it lands.</summary>
    public sealed class SlimeKingVisual : MonoBehaviour
    {
        [SerializeField] private SlimeKingBehaviour _king;
        [SerializeField] private Transform _model;

        [Tooltip("Flat disc, 1 m wide: grows to the size of the landing area while the boss is in the air.")]
        [SerializeField] private Transform _shadow;
        [SerializeField, Min(0f)] private float _hopHeight = 0.8f;

        [Tooltip("Metres it rises in the big jump: enough to leave the picture.")]
        [SerializeField, Min(0f)] private float _jumpHeight = 22f;
        [SerializeField, Range(0f, 0.5f)] private float _stretch = 0.2f;
        [SerializeField, Min(0.01f)] private float _squashDuration = 0.5f;

        private Vector3 _modelScale;
        private Vector3 _shadowScale;
        private float _landedTime = float.NegativeInfinity;

        private void Awake()
        {
            _modelScale = _model.localScale;
            _shadowScale = _shadow.localScale;
        }

        private void OnEnable() => _king.Impacted += OnLanded;

        private void OnDisable() => _king.Impacted -= OnLanded;

        private void OnLanded() => _landedTime = Time.time;

        private void Update()
        {
            float hop = 4f * _king.HopProgress * (1f - _king.HopProgress);
            _model.localPosition = Vector3.up * (hop * _hopHeight + _king.JumpHeight * _jumpHeight);

            float squash = 1f - Mathf.Clamp01((Time.time - _landedTime) / _squashDuration);
            float stretch = hop * _stretch + Mathf.Sin(Time.time * 4f) * _stretch * 0.2f - squash * 2f * _stretch;
            _model.localScale = Vector3.Scale(_modelScale, new Vector3(1f - stretch * 0.5f, 1f + stretch, 1f - stretch * 0.5f));

            float size = _king.IsAirborne ? 2f * _king.LandingRadius : _shadowScale.x;
            _shadow.localScale = new Vector3(size, _shadowScale.y, size);
        }
    }
}
