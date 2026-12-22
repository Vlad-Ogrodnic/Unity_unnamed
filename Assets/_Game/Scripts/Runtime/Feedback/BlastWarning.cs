using Game.Enemies;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>Inside a Bomber's <c>Visual</c>: while the fuse burns, a disc on the floor shows the exact reach of the explosion.</summary>
    [RequireComponent(typeof(MeshRenderer))]
    public sealed class BlastWarning : MonoBehaviour
    {
        [SerializeField] private BomberBehaviour _bomber;

        private MeshRenderer _renderer;

        private void Awake()
        {
            _renderer = GetComponent<MeshRenderer>();
            _renderer.enabled = false;
        }

        private void OnEnable()
        {
            _bomber.TelegraphStarted += OnStarted;
            _bomber.TelegraphEnded += OnEnded;
        }

        private void OnDisable()
        {
            _bomber.TelegraphStarted -= OnStarted;
            _bomber.TelegraphEnded -= OnEnded;
            _renderer.enabled = false;
        }

        private void OnStarted(Vector3 _)
        {
            float diameter = _bomber.BlastRadius * 2f;
            transform.localScale = new Vector3(diameter, transform.localScale.y, diameter);
            _renderer.enabled = true;
        }

        private void OnEnded() => _renderer.enabled = false;
    }
}
