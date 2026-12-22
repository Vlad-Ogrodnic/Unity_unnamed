using System;
using Game.Combat;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>
    /// Lives on a bomb's <c>Visual</c>: when it explodes, hides the bomb and shows a ball that grows to the
    /// real explosion radius, then vanishes. In real time, so it also plays during hit stop.
    /// </summary>
    public sealed class BombExplosionVisual : MonoBehaviour
    {
        [SerializeField] private Bomb _bomb;
        [SerializeField] private FeedbackConfig _config;

        [Tooltip("Sphere of 1 m diameter, inactive until the explosion.")]
        [SerializeField] private Transform _blast;

        [Tooltip("What disappears when the bomb goes off (body, shadow).")]
        [SerializeField] private GameObject[] _hideOnExplode = Array.Empty<GameObject>();

        private float _startTime;

        private void OnEnable() => _bomb.Exploded += OnExploded;

        private void OnDisable() => _bomb.Exploded -= OnExploded;

        private void Update()
        {
            if (!_blast.gameObject.activeSelf)
                return;

            float elapsed = Time.unscaledTime - _startTime;
            if (elapsed >= _config.ExplosionVisualDuration)
                _blast.gameObject.SetActive(false);
            else
                ShowBlast(elapsed / _config.ExplosionVisualDuration);
        }

        private void OnExploded()
        {
            foreach (GameObject part in _hideOnExplode)
                part.SetActive(false);

            _startTime = Time.unscaledTime;
            ShowBlast(0f);
            _blast.gameObject.SetActive(true);
        }

        // Fast at first, then slowing down towards the full radius.
        private void ShowBlast(float t) =>
            _blast.localScale = Vector3.one * (2f * _bomb.ExplosionRadius * (1f - (1f - t) * (1f - t)));
    }
}
