using System.Collections.Generic;
using Game.Combat;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>
    /// Lives inside the <c>Visual</c> of something with a <see cref="LaserAttack"/>. While the lasers are announced,
    /// a faint lane as wide as the real hit fills up from its middle; when it is full, a glowing beam with a bright
    /// core fires along it and thins out.
    /// </summary>
    public sealed class LaserVisual : MonoBehaviour
    {
        private const float LaneHeight = 0.03f;
        private const float FillHeight = 0.045f;
        private const float FlatThickness = 0.01f;

        [SerializeField] private LaserAttack _laser;

        [Tooltip("Child with a unit cube mesh and its renderer turned off; copied for the lane on the floor.")]
        [SerializeField] private MeshRenderer _laneTemplate;

        [Tooltip("Child with a 1 m thick, 1 m long tube along Z and its renderer turned off; copied for the beam.")]
        [SerializeField] private MeshRenderer _beamTemplate;

        [SerializeField] private Material _laneMaterial;
        [SerializeField] private Material _fillMaterial;
        [SerializeField] private Material _glowMaterial;
        [SerializeField] private Material _coreMaterial;

        [Tooltip("Thickness of the bright core, as a part of the beam's width.")]
        [SerializeField, Range(0.05f, 1f)] private float _coreWidth = 0.4f;

        private readonly List<View> _views = new List<View>();

        private void OnEnable()
        {
            _laser.PhaseChanged += OnPhaseChanged;
            OnPhaseChanged(_laser.Phase);
        }

        private void OnDisable() => _laser.PhaseChanged -= OnPhaseChanged;

        private void Update()
        {
            if (_laser.Phase == LaserAttack.LaserPhase.Idle)
                return;

            float progress = _laser.PhaseProgress;
            bool active = _laser.Phase == LaserAttack.LaserPhase.Active;
            // Full at first, then quickly thinner.
            float beam = active ? 1f - progress * progress : 0f;
            for (int i = 0; i < _laser.Lines.Count && i < _views.Count; i++)
            {
                View view = _views[i];
                float length = _laser.Lines[i].Length;
                view.Fill.transform.localScale = new Vector3(_laser.Width * (active ? 1f : progress), FlatThickness, length);
                view.Glow.transform.localScale = new Vector3(_laser.Width * beam, _laser.Width * beam, length);
                view.Core.transform.localScale = new Vector3(_laser.Width * _coreWidth * beam, _laser.Width * _coreWidth * beam, length);
            }
        }

        private void OnPhaseChanged(LaserAttack.LaserPhase phase)
        {
            int count = phase == LaserAttack.LaserPhase.Idle ? 0 : _laser.Lines.Count;
            while (_views.Count < count)
                _views.Add(new View(this));

            for (int i = 0; i < _views.Count; i++)
            {
                // Toggles the renderers, not the objects: this also runs while the whole boss is being deactivated.
                _views[i].Show(i < count, phase == LaserAttack.LaserPhase.Active);
                if (i < count)
                    Place(_views[i], _laser.Lines[i]);
            }
            Update();
        }

        private void Place(View view, LaserAttack.Line line)
        {
            Quaternion rotation = Quaternion.LookRotation(line.Direction, Vector3.up);
            Vector3 floor = line.Centre;
            floor.y = transform.position.y + LaneHeight;
            view.Lane.transform.SetPositionAndRotation(floor, rotation);
            view.Lane.transform.localScale = new Vector3(_laser.Width, FlatThickness, line.Length);
            floor.y = transform.position.y + FillHeight;
            view.Fill.transform.SetPositionAndRotation(floor, rotation);
            view.Glow.transform.SetPositionAndRotation(line.Centre, rotation);
            view.Core.transform.SetPositionAndRotation(line.Centre, rotation);
        }

        /// <summary>The parts of one line.</summary>
        private sealed class View
        {
            public readonly MeshRenderer Lane;
            public readonly MeshRenderer Fill;
            public readonly MeshRenderer Glow;
            public readonly MeshRenderer Core;

            public View(LaserVisual owner)
            {
                Lane = Copy(owner, owner._laneTemplate, owner._laneMaterial);
                Fill = Copy(owner, owner._laneTemplate, owner._fillMaterial);
                Glow = Copy(owner, owner._beamTemplate, owner._glowMaterial);
                Core = Copy(owner, owner._beamTemplate, owner._coreMaterial);
            }

            public void Show(bool shown, bool beam)
            {
                Lane.enabled = shown;
                Fill.enabled = shown;
                Glow.enabled = shown && beam;
                Core.enabled = shown && beam;
            }

            private static MeshRenderer Copy(LaserVisual owner, MeshRenderer template, Material material)
            {
                MeshRenderer copy = Instantiate(template, owner.transform);
                copy.sharedMaterial = material;
                return copy;
            }
        }
    }
}
