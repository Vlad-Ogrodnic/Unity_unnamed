using System.Collections.Generic;
using Game.Combat;
using Game.Dungeon;
using Game.Rooms;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>Crate pieces when a destructible obstacle of the current floor breaks. One per scene.</summary>
    public sealed class ObstacleEffects : MonoBehaviour
    {
        [SerializeField] private EffectBank _bank;
        [SerializeField] private FloorBuilder _floor;
        [SerializeField] private Color _color = Color.white;

        private readonly List<DestructibleObstacle> _obstacles = new List<DestructibleObstacle>();
        private readonly List<DestructibleObstacle> _inRoom = new List<DestructibleObstacle>();

        private void OnEnable() => _floor.FloorBuilt += OnFloorBuilt;

        private void OnDisable()
        {
            _floor.FloorBuilt -= OnFloorBuilt;
            Unsubscribe();
        }

        private void OnFloorBuilt(FloorLayout layout, IReadOnlyList<Room> rooms)
        {
            Unsubscribe();
            foreach (Room room in rooms)
            {
                room.GetComponentsInChildren(true, _inRoom);
                _obstacles.AddRange(_inRoom);
            }
            foreach (DestructibleObstacle obstacle in _obstacles)
                obstacle.Broken += OnBroken;
        }

        private void Unsubscribe()
        {
            foreach (DestructibleObstacle obstacle in _obstacles)
            {
                if (obstacle != null)
                    obstacle.Broken -= OnBroken;
            }
            _obstacles.Clear();
        }

        private void OnBroken(Vector3 position) => _bank.Play(EffectId.ObstacleBreak, position, Vector3.up, _color);
    }
}
