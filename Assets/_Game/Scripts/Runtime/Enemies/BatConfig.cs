using UnityEngine;

namespace Game.Enemies
{
    /// <summary>Bat: weak, flies over obstacles in a wavy line.</summary>
    [CreateAssetMenu(menuName = "Game/Enemy Config (Bat)", fileName = "EnemyConfig_Bat")]
    public sealed class BatConfig : EnemyConfig
    {
        [Tooltip("How far its way turns to each side of the straight line, in degrees.")]
        [SerializeField, Range(0f, 90f)] private float _weaveAngle = 50f;

        [Tooltip("Seconds for one full weave, left and right.")]
        [SerializeField, Min(0.1f)] private float _weavePeriod = 1.1f;

        public float WeaveAngle => _weaveAngle;
        public float WeavePeriod => _weavePeriod;
    }
}
