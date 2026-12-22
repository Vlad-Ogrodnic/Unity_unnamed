using Game.Combat;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>Bomber: runs at the player and blows itself up.</summary>
    [CreateAssetMenu(menuName = "Game/Enemy Config (Bomber)", fileName = "EnemyConfig_Bomber")]
    public sealed class BomberConfig : EnemyConfig
    {
        [Tooltip("Lights its fuse when the player is this close, in m.")]
        [SerializeField, Min(0f)] private float _fuseDistance = 1.7f;

        [Tooltip("Seconds it stands and blinks before it explodes.")]
        [SerializeField, Min(0f)] private float _fuseDuration = 0.8f;

        [Tooltip("The explosion: radius, damage, push. The flight values should be 0.")]
        [SerializeField] private BombConfig _blast;

        public float FuseDistance => _fuseDistance;
        public float FuseDuration => _fuseDuration;
        public BombConfig Blast => _blast;
    }
}
