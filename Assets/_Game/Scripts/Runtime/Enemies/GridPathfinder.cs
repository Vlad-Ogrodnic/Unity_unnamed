using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Shortest way between two tiles, around blocked ones (breadth-first, 8 directions, never across a blocked
    /// corner). Looks only at tiles within a fixed distance of the start. Reuses its buffers.
    /// </summary>
    public sealed class GridPathfinder
    {
        // Straight steps first, so they win over diagonals when both are equally short.
        private static readonly Vector2Int[] Steps =
        {
            new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1),
            new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
        };

        private enum Tile : byte
        {
            Unknown,
            Free,
            Blocked
        }

        private readonly int _reach;
        private readonly int _size;
        private readonly Tile[] _tiles;
        private readonly bool[] _visited;
        private readonly Vector2Int[] _next;
        private readonly Queue<Vector2Int> _queue = new Queue<Vector2Int>();

        /// <param name="reach">How many tiles from the start, on each axis, a path may go.</param>
        public GridPathfinder(int reach)
        {
            _reach = reach;
            _size = reach * 2 + 1;
            _tiles = new Tile[_size * _size];
            _visited = new bool[_size * _size];
            _next = new Vector2Int[_size * _size];
        }

        /// <summary>Fills <paramref name="path"/> with the tiles after the start, up to the goal. The start and the goal always count as free.</summary>
        public bool TryFind(Vector2Int start, Vector2Int goal, Func<Vector2Int, bool> isBlocked, List<Vector2Int> path)
        {
            path.Clear();
            if (!IsInReach(start, goal))
                return false;

            Array.Clear(_tiles, 0, _tiles.Length);
            Array.Clear(_visited, 0, _visited.Length);
            _queue.Clear();
            _tiles[Index(start, start)] = Tile.Free;
            _tiles[Index(start, goal)] = Tile.Free;
            _visited[Index(start, goal)] = true;
            _queue.Enqueue(goal);

            // From the goal back, so each tile knows its next one towards the goal.
            while (_queue.Count > 0)
            {
                Vector2Int tile = _queue.Dequeue();
                if (tile == start)
                {
                    while (tile != goal)
                    {
                        tile = _next[Index(start, tile)];
                        path.Add(tile);
                    }
                    return true;
                }

                foreach (Vector2Int step in Steps)
                {
                    Vector2Int neighbour = tile + step;
                    if (!IsInReach(start, neighbour) || _visited[Index(start, neighbour)] || !IsFree(start, neighbour, isBlocked))
                        continue;
                    bool diagonal = step.x != 0 && step.y != 0;
                    if (diagonal && (!IsFree(start, new Vector2Int(neighbour.x, tile.y), isBlocked) || !IsFree(start, new Vector2Int(tile.x, neighbour.y), isBlocked)))
                        continue;

                    _visited[Index(start, neighbour)] = true;
                    _next[Index(start, neighbour)] = tile;
                    _queue.Enqueue(neighbour);
                }
            }
            return false;
        }

        private bool IsFree(Vector2Int start, Vector2Int tile, Func<Vector2Int, bool> isBlocked)
        {
            int index = Index(start, tile);
            if (_tiles[index] == Tile.Unknown)
                _tiles[index] = isBlocked(tile) ? Tile.Blocked : Tile.Free;
            return _tiles[index] == Tile.Free;
        }

        private bool IsInReach(Vector2Int start, Vector2Int tile) =>
            Mathf.Abs(tile.x - start.x) <= _reach && Mathf.Abs(tile.y - start.y) <= _reach;

        private int Index(Vector2Int start, Vector2Int tile) =>
            (tile.y - start.y + _reach) * _size + tile.x - start.x + _reach;
    }
}
