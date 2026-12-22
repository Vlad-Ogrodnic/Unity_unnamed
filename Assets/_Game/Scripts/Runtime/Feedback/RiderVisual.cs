using Game.Enemies;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>On the Rider's Visual: hides it while it is outside the room.</summary>
    public sealed class RiderVisual : MonoBehaviour
    {
        [SerializeField] private RiderBehaviour _rider;
        [SerializeField] private GameObject _model;

        private Renderer[] _renderers;
        private bool _hidden;

        private void Awake() => _renderers = _model.GetComponentsInChildren<Renderer>(true);

        private void LateUpdate()
        {
            if (_hidden == _rider.IsOutside)
                return;
            // Only the renderers: the model keeps turning towards its next lane.
            _hidden = _rider.IsOutside;
            foreach (Renderer part in _renderers)
                part.enabled = !_hidden;
        }
    }
}
