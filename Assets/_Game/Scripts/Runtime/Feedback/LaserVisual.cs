using System.Collections.Generic;
using Game.Combat;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>
    /// Lives inside the <c>Visual</c> of something with a <see cref="LaserAttack"/>: flat lines on the floor
    /// while the lasers are announced, raised bright beams while they hit. As wide and long as the real hit.
    /// </summary>
    public sealed class LaserVisual : MonoBehaviour
    {
        private const float FloorHeight = 0.04f;

        [SerializeField] private LaserAttack _laser;

        [Tooltip("Child with a unit cube mesh and its renderer turned off; copied once per line.")]
        [SerializeField] private MeshRenderer _lineTemplate;

        [SerializeField] private Material _telegraphMaterial;
        [SerializeField] private Material _activeMaterial;

        [Tooltip("Thickness of the lines while they hit (visual only).")]
        [SerializeField, Min(0.01f)] private float _beamThickness = 0.3f;

        private readonly List<MeshRenderer> _lines = new List<MeshRenderer>();

        private void OnEnable()
        {
            _laser.PhaseChanged += OnPhaseChanged;
            OnPhaseChanged(_laser.Phase);
        }

        private void OnDisable() => _laser.PhaseChanged -= OnPhaseChanged;

        private void OnPhaseChanged(LaserAttack.LaserPhase phase)
        {
            int count = phase == LaserAttack.LaserPhase.Idle ? 0 : _laser.Lines.Count;
            while (_lines.Count < count)
                _lines.Add(Instantiate(_lineTemplate, transform));

            for (int i = 0; i < _lines.Count; i++)
            {
                // Toggles the renderer, not the object: this also runs while the whole boss is being deactivated.
                _lines[i].enabled = i < count;
                if (i < count)
                    Place(_lines[i], _laser.Lines[i], phase == LaserAttack.LaserPhase.Active);
            }
        }

        private void Place(MeshRenderer view, LaserAttack.Line line, bool active)
        {
            Vector3 centre = line.Centre;
            if (!active)
                centre.y = transform.position.y + FloorHeight;
            view.transform.SetPositionAndRotation(centre, Quaternion.LookRotation(line.Direction, Vector3.up));
            view.transform.localScale = new Vector3(_laser.Width, active ? _beamThickness : 0.01f, line.Length);
            view.sharedMaterial = active ? _activeMaterial : _telegraphMaterial;
        }
    }
}
