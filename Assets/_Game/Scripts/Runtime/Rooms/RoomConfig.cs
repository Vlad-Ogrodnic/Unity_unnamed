using UnityEngine;

namespace Game.Rooms
{
    /// <summary>What a cleared room may drop (GDD ch. 2, Bucla unui room). Bigger rooms give more.</summary>
    [CreateAssetMenu(menuName = "Game/Room Config", fileName = "RoomConfig")]
    public sealed class RoomConfig : ScriptableObject
    {
        [Tooltip("Chance (0-1) that a cleared 1x1 combat room drops a potion.")]
        [SerializeField, Range(0f, 1f)] private float _potionDropChance = 0.35f;

        [Tooltip("Added to the potion chance for every cell beyond the first (a 2x2 room has 3 extra cells).")]
        [SerializeField, Range(0f, 1f)] private float _potionChancePerExtraCell = 0.1f;

        [SerializeField] private GameObject _potionPickupPrefab;

        [Tooltip("Chance (0-1) that a cleared 1x1 combat room drops a bomb, independent of the potion.")]
        [SerializeField, Range(0f, 1f)] private float _bombDropChance = 0.25f;

        [Tooltip("Added to the bomb chance for every cell beyond the first.")]
        [SerializeField, Range(0f, 1f)] private float _bombChancePerExtraCell = 0.05f;

        [SerializeField] private GameObject _bombPickupPrefab;

        [Tooltip("Chance (0-1) that a cleared combat room drops coins.")]
        [SerializeField, Range(0f, 1f)] private float _coinDropChance = 0.75f;

        [Tooltip("Coins per cell of the room, from X to Y (both included).")]
        [SerializeField] private Vector2Int _coinsPerCell = new Vector2Int(3, 5);

        [SerializeField] private GameObject _coinPickupPrefab;

        [Tooltip("Coins in a pile placed in the room's layout ('o').")]
        [SerializeField, Min(1)] private int _placedCoins = 3;

        public int PlacedCoins => _placedCoins;
        public GameObject PotionPickupPrefab => _potionPickupPrefab;
        public GameObject BombPickupPrefab => _bombPickupPrefab;
        public GameObject CoinPickupPrefab => _coinPickupPrefab;

        public bool RollPotion(int cells) => Random.value < _potionDropChance + _potionChancePerExtraCell * (cells - 1);

        public bool RollBomb(int cells) => Random.value < _bombDropChance + _bombChancePerExtraCell * (cells - 1);

        /// <summary>How many coins a cleared room drops; often 0.</summary>
        public int RollCoins(int cells)
        {
            if (Random.value >= _coinDropChance)
                return 0;

            int coins = 0;
            for (int i = 0; i < cells; i++)
                coins += Random.Range(_coinsPerCell.x, _coinsPerCell.y + 1);
            return coins;
        }
    }
}
