using UnityEngine;

namespace Game.Feedback
{
    /// <summary>
    /// Makes a pickup or item bob and sway gently, so it reads as something to take. It sways instead of
    /// spinning because the models are tilted towards the camera and only read well from that side.
    /// </summary>
    public sealed class FloatingMotion : MonoBehaviour
    {
        [Tooltip("Metres up and down from the rest position.")]
        [SerializeField, Min(0f)] private float _bobHeight = 0.05f;

        [Tooltip("Degrees to each side.")]
        [SerializeField, Range(0f, 45f)] private float _swayAngle = 10f;

        [Tooltip("Seconds for one bob; a full sway takes twice as long.")]
        [SerializeField, Min(0.1f)] private float _period = 1.6f;

        private Vector3 _restPosition;
        private Quaternion _restRotation;

        private void Awake()
        {
            _restPosition = transform.localPosition;
            _restRotation = transform.localRotation;
        }

        private void Update()
        {
            float phase = Time.time / _period * 2f * Mathf.PI;
            transform.localPosition = _restPosition + Vector3.up * (Mathf.Sin(phase) * _bobHeight);
            transform.localRotation = Quaternion.AngleAxis(Mathf.Sin(phase * 0.5f) * _swayAngle, Vector3.up) * _restRotation;
        }
    }
}
