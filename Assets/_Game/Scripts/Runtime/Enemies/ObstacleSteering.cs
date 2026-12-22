using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Which way a walking enemy should go to reach its target: straight if nothing is in the way, otherwise around
    /// the obstacles. Looks at the real colliders, so broken crates open a way. One per enemy.
    /// </summary>
    public sealed class ObstacleSteering
    {
        private const float RefreshInterval = 0.2f;

        // The longest room is two cells; from one end the path never needs more tiles than this.
        private const int SearchReach = 40;

        // Rooms are built from 1 m tiles whose edges are on whole numbers.
        private const float TileHalfSize = 0.5f;
        private const float TileCheckHalfSize = 0.4f;

        // Middle of a 1 m high obstacle.
        private const float CheckHeight = 0.5f;

        // Slightly thinner than the enemy, so it can slide along a wall it touches.
        private const float Slack = 0.05f;
        private const float WaypointReached = 0.1f;

        // Enemies think one after the other on the main thread, so they can share the buffers.
        private static readonly GridPathfinder Pathfinder = new GridPathfinder(SearchReach);
        private static readonly List<Vector2Int> Path = new List<Vector2Int>();
        private static readonly Func<Vector2Int, bool> TileBlocked = IsTileBlocked;

        private readonly float _radius;
        private bool _hasWaypoint;
        private Vector3 _waypoint;
        private float _refreshTime;

        /// <param name="bodyRadius">Radius of the enemy's collider.</param>
        public ObstacleSteering(float bodyRadius)
        {
            _radius = Mathf.Max(Slack, bodyRadius - Slack);
        }

        /// <summary>Unit direction on XZ, or zero when already there.</summary>
        public Vector3 DirectionTo(Vector3 from, Vector3 target)
        {
            from.y = CheckHeight;
            target.y = CheckHeight;

            bool arrived = _hasWaypoint && (_waypoint - from).sqrMagnitude < WaypointReached * WaypointReached;
            if (arrived || Time.time >= _refreshTime)
            {
                _refreshTime = Time.time + RefreshInterval;
                _hasWaypoint = !IsClear(from, target) && TryFindWaypoint(from, target, out _waypoint);
            }
            return PlanarMath.Direction(from, _hasWaypoint ? _waypoint : target, Vector3.zero);
        }

        /// <summary>The farthest tile of the path that can be walked to in a straight line.</summary>
        private bool TryFindWaypoint(Vector3 from, Vector3 target, out Vector3 waypoint)
        {
            waypoint = target;
            if (!Pathfinder.TryFind(ToTile(from), ToTile(target), TileBlocked, Path) || Path.Count == 0)
                return false;

            waypoint = ToWorld(Path[0]);
            for (int i = 1; i < Path.Count; i++)
            {
                Vector3 next = ToWorld(Path[i]);
                if (!IsClear(from, next))
                    break;
                waypoint = next;
            }
            return true;
        }

        private bool IsClear(Vector3 from, Vector3 to)
        {
            Vector3 way = to - from;
            float distance = way.magnitude;
            return distance < Slack || !Physics.SphereCast(from, _radius, way / distance, out _, distance, PhysicsLayers.ObstacleMask, QueryTriggerInteraction.Ignore);
        }

        private static bool IsTileBlocked(Vector2Int tile) =>
            Physics.CheckBox(ToWorld(tile), Vector3.one * TileCheckHalfSize, Quaternion.identity, PhysicsLayers.ObstacleMask, QueryTriggerInteraction.Ignore);

        private static Vector2Int ToTile(Vector3 position) => new Vector2Int(Mathf.FloorToInt(position.x), Mathf.FloorToInt(position.z));

        private static Vector3 ToWorld(Vector2Int tile) => new Vector3(tile.x + TileHalfSize, CheckHeight, tile.y + TileHalfSize);
    }
}
