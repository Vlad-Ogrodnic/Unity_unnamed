using System;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>
    /// The look of every particle effect. Like the <see cref="SoundBank"/>, it is also the channel between whoever
    /// causes an effect and the scene's <see cref="EffectPlayer"/>, because enemies and projectiles appear at runtime.
    /// Without an EffectPlayer in the scene nothing is shown.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Effect Bank", fileName = "EffectBank")]
    public sealed class EffectBank : ScriptableObject
    {
        /// <summary>One burst of small meshes. The colour comes from whoever asks for it.</summary>
        [Serializable]
        public sealed class Effect
        {
            [SerializeField] private EffectId _id;
            [SerializeField] private Mesh _mesh;
            [SerializeField] private Material _material;

            [Tooltip("How far the colour goes towards white (0-1).")]
            [SerializeField, Range(0f, 1f)] private float _lighten;

            [Tooltip("Pieces per burst.")]
            [SerializeField, Min(1)] private int _count = 1;

            [Tooltip("Smallest and largest piece, in m.")]
            [SerializeField] private Vector2 _size = new Vector2(0.1f, 0.2f);

            [Tooltip("Shortest and longest life of a piece, in seconds.")]
            [SerializeField] private Vector2 _lifetime = new Vector2(0.2f, 0.4f);

            [Tooltip("Height of the burst above the given position, in m.")]
            [SerializeField] private float _height;

            [Tooltip("Pieces start at random points within this distance, in m.")]
            [SerializeField, Min(0f)] private float _radius;

            [Tooltip("Speed along the effect's direction (the shot, the surface that was hit, or up), in m/s.")]
            [SerializeField] private float _directedSpeed;

            [Tooltip("Largest random speed in any direction, added to the one above, in m/s.")]
            [SerializeField, Min(0f)] private float _scatterSpeed;

            [Tooltip("Multiplies the project's gravity. Read when the scene starts.")]
            [SerializeField] private float _gravity;

            [Tooltip("Largest tumbling speed, in degrees/s.")]
            [SerializeField, Min(0f)] private float _spin;

            [Tooltip("Pieces alive at once; more than this are not shown. Read when the scene starts.")]
            [SerializeField, Min(1)] private int _maxPieces = 100;

            public EffectId Id => _id;
            public Mesh Mesh => _mesh;
            public Material Material => _material;
            public float Lighten => _lighten;
            public int Count => _count;
            public Vector2 Size => _size;
            public Vector2 Lifetime => _lifetime;
            public float Height => _height;
            public float Radius => _radius;
            public float DirectedSpeed => _directedSpeed;
            public float ScatterSpeed => _scatterSpeed;
            public float Gravity => _gravity;
            public float Spin => _spin;
            public int MaxPieces => _maxPieces;
        }

        [Tooltip("Size of a piece over its life (both 0-1). Pieces shrink away instead of fading, so they can stay opaque.")]
        [SerializeField] private AnimationCurve _sizeOverLife = new AnimationCurve(
            new Keyframe(0f, 1f, 0f, 0f), new Keyframe(0.4f, 1f, 0f, 0f), new Keyframe(1f, 0f, 0f, 0f));

        [SerializeField] private Effect[] _effects = Array.Empty<Effect>();

        public AnimationCurve SizeOverLife => _sizeOverLife;
        public Effect[] Effects => _effects;

        /// <summary>For the scene's <see cref="EffectPlayer"/>: effect, world position, direction, colour.</summary>
        public event Action<EffectId, Vector3, Vector3, Color> Requested;

        public void Play(EffectId id, Vector3 position, Vector3 direction, Color color) =>
            Requested?.Invoke(id, position, direction, color);
    }
}
