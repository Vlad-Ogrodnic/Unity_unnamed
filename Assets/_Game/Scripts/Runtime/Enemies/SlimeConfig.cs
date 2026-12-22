using UnityEngine;

namespace Game.Enemies
{
    /// <summary>Slime: moves in hops. MoveSpeed is its speed during a hop.</summary>
    [CreateAssetMenu(menuName = "Game/Enemy Config (Slime)", fileName = "EnemyConfig_Slime")]
    public sealed class SlimeConfig : EnemyConfig
    {
        [SerializeField, Min(0.05f)] private float _hopDuration = 0.45f;

        [Tooltip("Seconds it sits still between two hops.")]
        [SerializeField, Min(0f)] private float _restDuration = 0.55f;

        [Header("When it dies")]
        [Tooltip("What it splits into. Empty = it just dies.")]
        [SerializeField] private GameObject _piecePrefab;

        [SerializeField, Min(0)] private int _pieceCount = 2;

        public float HopDuration => _hopDuration;
        public float RestDuration => _restDuration;
        public GameObject PiecePrefab => _piecePrefab;
        public int PieceCount => _pieceCount;
    }
}
