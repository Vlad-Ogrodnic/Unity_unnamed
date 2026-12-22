using UnityEngine;

namespace Game.Feedback
{
    /// <summary>Visual only: turns a model inside <c>Visual</c> at a constant speed around the vertical axis.</summary>
    public sealed class SpinMotion : MonoBehaviour
    {
        [Tooltip("Degrees per second; negative = the other way.")]
        [SerializeField] private float _degreesPerSecond = 60f;

        // Scaled time, so the model holds still while the game is frozen.
        private void Update()
        {
            transform.Rotate(0f, _degreesPerSecond * Time.deltaTime, 0f, Space.World);
        }
    }
}
