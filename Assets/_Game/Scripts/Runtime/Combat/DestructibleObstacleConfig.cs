using UnityEngine;

namespace Game.Combat
{
    /// <summary>What a destroyed obstacle may leave behind (GDD ch. 8, Obstacole).</summary>
    [CreateAssetMenu(menuName = "Game/Destructible Obstacle Config", fileName = "DestructibleObstacleConfig")]
    public sealed class DestructibleObstacleConfig : ScriptableObject
    {
        [Tooltip("Chance (0-1) that one obstacle leaves something: a potion, a bomb or coins, equally likely.")]
        [SerializeField, Range(0f, 1f)] private float _dropChance = 0.05f;

        [SerializeField] private GameObject _potionPickupPrefab;
        [SerializeField] private GameObject _bombPickupPrefab;
        [SerializeField] private GameObject _coinPickupPrefab;

        [Tooltip("Coins in a coin drop, from X to Y (both included).")]
        [SerializeField] private Vector2Int _coins = new Vector2Int(2, 4);

        /// <summary>The pickup to leave and how much is in it; null most of the time.</summary>
        public GameObject RollDrop(out int amount)
        {
            amount = 1;
            if (Random.value >= _dropChance)
                return null;

            switch (Random.Range(0, 3))
            {
                case 0:
                    return _potionPickupPrefab;
                case 1:
                    return _bombPickupPrefab;
                default:
                    amount = Random.Range(_coins.x, _coins.y + 1);
                    return _coinPickupPrefab;
            }
        }
    }
}
