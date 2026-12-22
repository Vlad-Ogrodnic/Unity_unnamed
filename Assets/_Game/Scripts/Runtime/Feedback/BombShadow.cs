using Game.Combat;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>Lives inside a bomb's <c>Visual</c>: stays on the floor under the flying bomb.</summary>
    public sealed class BombShadow : MonoBehaviour
    {
        [SerializeField] private Bomb _bomb;
        [SerializeField, Min(0f)] private float _heightAboveFloor = 0.03f;

        private void LateUpdate() => transform.position = _bomb.GroundPosition + Vector3.up * _heightAboveFloor;
    }
}
