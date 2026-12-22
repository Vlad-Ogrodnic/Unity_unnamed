using Game.Enemies;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>On the Rider's Visual: hides it while it is outside the room, and shows its lane on the floor, filling up from the side it comes from.</summary>
    public sealed class RiderVisual : MonoBehaviour
    {
        private const float LaneHeight = 0.03f;
        private const float FillHeight = 0.04f;
        private const float Thickness = 0.01f;

        [SerializeField] private RiderBehaviour _rider;
        [SerializeField] private GameObject _model;

        [Tooltip("Unit cubes, off at first: the whole lane, and the part that fills up during the warning.")]
        [SerializeField] private MeshRenderer _lane;
        [SerializeField] private MeshRenderer _fill;

        private Renderer[] _renderers;
        private bool _hidden;
        private RiderBehaviour.Lane _shown;
        private float _startTime;

        private void Awake()
        {
            _renderers = _model.GetComponentsInChildren<Renderer>(true);
            ShowLane(false);
        }

        private void OnEnable()
        {
            _rider.LaneShown += OnLaneShown;
            _rider.LaneEnded += OnLaneEnded;
        }

        private void OnDisable()
        {
            _rider.LaneShown -= OnLaneShown;
            _rider.LaneEnded -= OnLaneEnded;
        }

        // After the rider moved: the lane is its child but stays where it was announced.
        private void LateUpdate()
        {
            if (_hidden != _rider.IsOutside)
            {
                // Only the renderers: the model keeps turning towards its next lane.
                _hidden = _rider.IsOutside;
                foreach (Renderer part in _renderers)
                    part.enabled = !_hidden;
            }
            if (!_lane.enabled)
                return;
            float filled = _shown.WarningDuration > 0f ? Mathf.Clamp01((Time.time - _startTime) / _shown.WarningDuration) : 1f;
            Place(_lane.transform, _shown.End, LaneHeight);
            Place(_fill.transform, Vector3.Lerp(_shown.Start, _shown.End, filled), FillHeight);
        }

        private void Place(Transform strip, Vector3 end, float height)
        {
            Vector3 centre = (_shown.Start + end) * 0.5f;
            centre.y = transform.position.y + height;
            strip.SetPositionAndRotation(centre, Quaternion.identity);
            strip.localScale = new Vector3(Mathf.Abs(end.x - _shown.Start.x), Thickness, _shown.Width);
        }

        private void OnLaneShown(RiderBehaviour.Lane lane)
        {
            _shown = lane;
            _startTime = Time.time;
            ShowLane(true);
        }

        private void OnLaneEnded() => ShowLane(false);

        private void ShowLane(bool shown)
        {
            _lane.enabled = shown;
            _fill.enabled = shown;
        }
    }
}
