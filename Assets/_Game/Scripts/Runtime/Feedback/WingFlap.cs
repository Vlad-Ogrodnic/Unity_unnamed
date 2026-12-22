using UnityEngine;

namespace Game.Feedback
{
    /// <summary>Beats two wings up and down. The wings turn around their own origin, so that must be at the shoulder.</summary>
    public sealed class WingFlap : MonoBehaviour
    {
        [SerializeField] private Transform _right;
        [SerializeField] private Transform _left;
        [SerializeField, Range(0f, 89f)] private float _angle = 45f;
        [SerializeField, Min(0.05f)] private float _period = 0.28f;

        private float _phase;

        private void OnEnable() => _phase = Random.value;

        private void Update()
        {
            float turn = Mathf.Sin((Time.time / _period + _phase) * 2f * Mathf.PI) * _angle;
            _right.localRotation = Quaternion.Euler(0f, 0f, turn);
            _left.localRotation = Quaternion.Euler(0f, 0f, -turn);
        }
    }
}
