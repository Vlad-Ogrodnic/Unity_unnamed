using Game.Player;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>
    /// Lives inside the player's <c>Visual</c> on an object with a MeshRenderer: while a bomb is aimed,
    /// a ring on the floor shows where it lands and the real radius of the explosion.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class BombAimCircle : MonoBehaviour
    {
        private const int Segments = 48;

        [SerializeField] private BombThrower _thrower;

        [Header("Visual only")]
        [SerializeField, Min(0.01f)] private float _ringWidth = 0.12f;
        [SerializeField, Min(0f)] private float _heightAboveFloor = 0.05f;

        private MeshRenderer _renderer;
        private Mesh _mesh;

        private void Awake()
        {
            _renderer = GetComponent<MeshRenderer>();
            _renderer.enabled = false;
            _mesh = BuildRing(_thrower.ExplosionRadius, _ringWidth);
            GetComponent<MeshFilter>().sharedMesh = _mesh;
        }

        private void OnDestroy()
        {
            if (_mesh != null)
                Destroy(_mesh);
        }

        private void OnDisable() => _renderer.enabled = false;

        private void LateUpdate()
        {
            _renderer.enabled = _thrower.IsAiming;
            if (_thrower.IsAiming)
                transform.SetPositionAndRotation(_thrower.LandingPoint + Vector3.up * _heightAboveFloor, Quaternion.identity);
        }

        /// <summary>A flat ring on the local XZ plane, with its outer edge at <paramref name="radius"/>.</summary>
        private static Mesh BuildRing(float radius, float width)
        {
            float inner = Mathf.Max(0f, radius - width);
            var vertices = new Vector3[Segments * 2];
            var triangles = new int[Segments * 6];
            for (int i = 0; i < Segments; i++)
            {
                float angle = i * 2f * Mathf.PI / Segments;
                var direction = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                vertices[i * 2] = direction * inner;
                vertices[i * 2 + 1] = direction * radius;

                int next = (i + 1) % Segments;
                triangles[i * 6] = i * 2;
                triangles[i * 6 + 1] = i * 2 + 1;
                triangles[i * 6 + 2] = next * 2 + 1;
                triangles[i * 6 + 3] = i * 2;
                triangles[i * 6 + 4] = next * 2 + 1;
                triangles[i * 6 + 5] = next * 2;
            }

            var mesh = new Mesh { name = "BombAimRing", vertices = vertices, triangles = triangles };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
