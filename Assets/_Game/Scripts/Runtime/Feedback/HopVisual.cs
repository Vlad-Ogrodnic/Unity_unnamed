using Game.Enemies;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>On a slime's model: lifts and stretches it during a hop, and squashes it a little at rest.</summary>
    public sealed class HopVisual : MonoBehaviour
    {
        [SerializeField] private SlimeBehaviour _slime;
        [SerializeField, Min(0f)] private float _height = 0.5f;
        [SerializeField, Range(0f, 0.5f)] private float _stretch = 0.2f;

        private Vector3 _restScale;

        private void Awake() => _restScale = transform.localScale;

        private void Update()
        {
            float t = _slime.HopProgress;
            float arc = 4f * t * (1f - t);
            // Breathes at rest, stretches in the air.
            float stretch = t > 0f ? arc * _stretch : Mathf.Sin(Time.time * 6f) * _stretch * 0.25f;
            transform.localPosition = Vector3.up * (arc * _height);
            transform.localScale = Vector3.Scale(_restScale, new Vector3(1f - stretch * 0.5f, 1f + stretch, 1f - stretch * 0.5f));
        }
    }
}
