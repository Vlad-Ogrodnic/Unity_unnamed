using System.Collections.Generic;
using Game.Enemies;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>Draws an <see cref="EruptionField"/>: the floor darkens until the scorch has the exact size of the spot, then flames burn on it and shrink away.</summary>
    public sealed class EruptionVisual : MonoBehaviour
    {
        private const float GlowHeight = 0.03f;
        private const float HeightStep = 0.02f;
        private const float GlowThickness = 0.01f;
        private const float ShrinkDuration = 0.3f;

        [SerializeField] private EruptionField _field;

        [Tooltip("Child 1 m wide with its renderer turned off; copied for each spot.")]
        [SerializeField] private MeshRenderer _glowTemplate;

        [Tooltip("Inactive child with the flames of a spot of 1 m radius; copied for each spot. Every flame flickers on its own.")]
        [SerializeField] private Transform _fireTemplate;

        [SerializeField] private Material _warningMaterial;
        [SerializeField] private Material _burningMaterial;
        [SerializeField, Range(0f, 0.9f)] private float _flicker = 0.3f;
        [SerializeField, Min(0f)] private float _flickerSpeed = 14f;

        private readonly List<MeshRenderer> _glows = new List<MeshRenderer>();
        private readonly List<Transform> _fires = new List<Transform>();

        // After the boss moved: the spots stay where they are.
        private void LateUpdate()
        {
            IReadOnlyList<EruptionField.Eruption> eruptions = _field.Eruptions;
            while (_glows.Count < eruptions.Count)
            {
                _glows.Add(Instantiate(_glowTemplate, transform));
                _fires.Add(Instantiate(_fireTemplate, transform));
            }
            for (int i = 0; i < _glows.Count; i++)
            {
                bool shown = i < eruptions.Count && Time.time >= eruptions[i].StartTime;
                bool burning = shown && Time.time >= eruptions[i].BurstTime;
                _glows[i].enabled = shown;
                if (_fires[i].gameObject.activeSelf != burning)
                    _fires[i].gameObject.SetActive(burning);
                if (shown)
                    Draw(eruptions[i], _glows[i], _fires[i], burning);
            }
        }

        private void Draw(EruptionField.Eruption eruption, MeshRenderer glow, Transform fire, bool burning)
        {
            float grown = burning ? 1f : Mathf.InverseLerp(eruption.StartTime, eruption.BurstTime, Time.time);
            float width = 2f * _field.Radius * grown;
            glow.sharedMaterial = burning ? _burningMaterial : _warningMaterial;
            float seed = eruption.Position.x * 5f + eruption.Position.z * 3f;
            // At slightly different heights, burning ones on top: overlapping spots would flicker otherwise.
            float height = GlowHeight + HeightStep * (Mathf.Repeat(seed, 1f) + (burning ? 1f : 0f));
            glow.transform.position = eruption.Position + Vector3.up * height;
            glow.transform.localScale = new Vector3(width, GlowThickness, width);
            if (!burning)
                return;

            float left = Mathf.Clamp01((eruption.EndTime - Time.time) / ShrinkDuration);
            // Each spot turned differently, so a row of them doesn't look stamped.
            fire.SetPositionAndRotation(eruption.Position, Quaternion.Euler(0f, seed * 40f, 0f));
            fire.localScale = Vector3.one * (_field.Radius * left);
            for (int i = 0; i < fire.childCount; i++)
            {
                float size = 1f - _flicker * (0.5f + 0.5f * Mathf.Sin(Time.time * _flickerSpeed + seed + i * 2.4f));
                fire.GetChild(i).localScale = Vector3.one * size;
            }
        }
    }
}
