using UnityEngine;

namespace Game.Combat
{
    /// <summary>Thrown bomb values (GDD ch. 7, Bombe). Stock limits are in the PlayerConfig.</summary>
    [CreateAssetMenu(menuName = "Game/Bomb Config", fileName = "BombConfig")]
    public sealed class BombConfig : ScriptableObject
    {
        [SerializeField] private Bomb _bombPrefab;

        [Header("Throw")]
        [Tooltip("Farthest landing point from the player, in m.")]
        [SerializeField, Min(0f)] private float _maxThrowDistance = 8f;

        [Tooltip("Seconds in the air, whatever the distance, so enemies can react (GDD: about 1).")]
        [SerializeField, Min(0.05f)] private float _flightTime = 1f;

        [Tooltip("Height the bomb leaves the player at, in m.")]
        [SerializeField, Min(0f)] private float _throwHeight = 0.8f;

        [Tooltip("How far the arc rises above a straight line, in m. Walls are 1.5 m high.")]
        [SerializeField, Min(0f)] private float _arcHeight = 2.5f;

        [Tooltip("The bomb lands at least this far from the room's walls, in m.")]
        [SerializeField, Min(0f)] private float _wallMargin = 0.3f;

        [Header("Explosion")]
        [Tooltip("In m. The landing circle shows exactly this radius.")]
        [SerializeField, Min(0.1f)] private float _explosionRadius = 2.2f;

        [Tooltip("Damage to enemies, in tenths like all enemy damage. Kills any normal enemy.")]
        [SerializeField, Min(0)] private int _enemyDamage = 60;

        [Tooltip("HP taken from the player (GDD: 1).")]
        [SerializeField, Min(0)] private int _playerDamage = 1;

        [Tooltip("Push away from the centre, in m/s.")]
        [SerializeField, Min(0f)] private float _knockbackForce = 12f;

        [Tooltip("Seconds the exploded bomb stays in the scene (harmless), so its visual can finish.")]
        [SerializeField, Min(0f)] private float _lingerDuration = 0.6f;

        public Bomb BombPrefab => _bombPrefab;
        public float MaxThrowDistance => _maxThrowDistance;
        public float FlightTime => _flightTime;
        public float ThrowHeight => _throwHeight;
        public float ArcHeight => _arcHeight;
        public float WallMargin => _wallMargin;
        public float ExplosionRadius => _explosionRadius;
        public int EnemyDamage => _enemyDamage;
        public int PlayerDamage => _playerDamage;
        public float KnockbackForce => _knockbackForce;
        public float LingerDuration => _lingerDuration;
    }
}
