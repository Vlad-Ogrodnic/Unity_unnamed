using System.Collections.Generic;
using UnityEngine;

namespace Game.Rooms
{
    /// <summary>
    /// Rules every room layout must follow so any door can be used and entering is fair:
    /// door approaches are clear, enemies don't start next to a door, no floor is walled off, and nothing
    /// the player needs (doors, enemies, the drop point) is behind destructible obstacles.
    /// </summary>
    public static class RoomLayoutValidator
    {
        /// <summary>Tiles in front of a door (straight in) that must be plain floor.</summary>
        public const int DoorApproachDepth = 2;

        /// <summary>Enemies must start at least this many tiles (Chebyshev) from any door tile.</summary>
        public const int EnemyDoorDistance = 3;

        public static List<string> Validate(RoomLayout layout)
        {
            var errors = new List<string>();
            Vector2Int size = layout.Size;
            var doorTiles = new List<Vector2Int>();

            foreach (DoorSlot slot in DoorSlot.All(layout.Cells))
            {
                Vector2Int inward = -DoorSlot.Offset(slot.Side);
                foreach (Vector2Int tile in slot.InsideTiles(size))
                {
                    doorTiles.Add(tile);
                    for (int d = 0; d < DoorApproachDepth; d++)
                    {
                        Vector2Int t = tile + inward * d;
                        if (layout[t.x, t.y] != RoomTile.Floor)
                            errors.Add($"{layout.Name}: door approach blocked at {Describe(layout, t)} ({slot.Side} door of cell {slot.Cell}).");
                    }
                }
            }

            for (int x = 0; x < size.x; x++)
            {
                for (int z = 0; z < size.y; z++)
                {
                    RoomTile tile = layout[x, z];
                    if (IsEnemy(tile))
                    {
                        foreach (Vector2Int door in doorTiles)
                        {
                            if (Mathf.Max(Mathf.Abs(door.x - x), Mathf.Abs(door.y - z)) < EnemyDoorDistance)
                            {
                                errors.Add($"{layout.Name}: enemy at {Describe(layout, new Vector2Int(x, z))} is closer than {EnemyDoorDistance} tiles to a door.");
                                break;
                            }
                        }
                    }
                }
            }

            CheckReachability(layout, doorTiles, errors);
            return errors;
        }

        public static bool IsEnemy(RoomTile tile) =>
            tile == RoomTile.Chaser || tile == RoomTile.Shooter || tile == RoomTile.Charger
            || tile == RoomTile.Turret || tile == RoomTile.Spinner
            || tile == RoomTile.Bat || tile == RoomTile.Wisp || tile == RoomTile.Slime || tile == RoomTile.Bomber
            || tile == RoomTile.Warden || tile == RoomTile.Tower || tile == RoomTile.Rider || tile == RoomTile.Forgemaster;

        /// <summary>
        /// Where drops and stairs appear: the floor tile nearest to the room's middle that can be
        /// reached from the doors without destroying anything.
        /// </summary>
        public static Vector2Int DropTile(RoomLayout layout)
        {
            Vector2Int size = layout.Size;
            bool[,] reachable = Flood(layout, FirstDoorTile(layout), false);
            Vector2 centre = new Vector2(size.x, size.y) * 0.5f;
            Vector2Int best = Vector2Int.zero;
            float bestDistance = float.MaxValue;
            for (int x = 0; x < size.x; x++)
            {
                for (int z = 0; z < size.y; z++)
                {
                    if (!reachable[x, z])
                        continue;
                    float distance = (new Vector2(x + 0.5f, z + 0.5f) - centre).sqrMagnitude;
                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        best = new Vector2Int(x, z);
                    }
                }
            }
            return best;
        }

        private static Vector2Int FirstDoorTile(RoomLayout layout)
        {
            foreach (DoorSlot slot in DoorSlot.All(layout.Cells))
            {
                foreach (Vector2Int tile in slot.InsideTiles(layout.Size))
                    return tile;
            }
            return Vector2Int.zero;
        }

        private static bool IsWalkable(RoomTile tile) => tile != RoomTile.Obstacle && tile != RoomTile.Destructible;

        /// <summary>
        /// Doors and enemies must be reachable with every destructible obstacle still standing. Other floor
        /// may be sealed by destructible obstacles, but never by solid ones.
        /// </summary>
        private static void CheckReachability(RoomLayout layout, List<Vector2Int> doorTiles, List<string> errors)
        {
            bool[,] intact = Flood(layout, doorTiles[0], false);
            bool[,] broken = Flood(layout, doorTiles[0], true);

            foreach (Vector2Int door in doorTiles)
            {
                // A blocked door tile is already reported as a blocked approach.
                if (IsWalkable(layout[door.x, door.y]) && broken[door.x, door.y] && !intact[door.x, door.y])
                    errors.Add($"{layout.Name}: door at {Describe(layout, door)} can't be reached without destroying obstacles.");
            }

            bool sealedReported = false;
            for (int x = 0; x < layout.Size.x; x++)
            {
                for (int z = 0; z < layout.Size.y; z++)
                {
                    RoomTile tile = layout[x, z];
                    if (!IsWalkable(tile) || intact[x, z])
                        continue;

                    if (!broken[x, z])
                    {
                        // One is enough: the rest of the pocket has the same cause.
                        if (!sealedReported)
                            errors.Add($"{layout.Name}: tile at {Describe(layout, new Vector2Int(x, z))} can't be reached from the doors.");
                        sealedReported = true;
                    }
                    else if (IsEnemy(tile))
                        errors.Add($"{layout.Name}: enemy at {Describe(layout, new Vector2Int(x, z))} can't be reached without destroying obstacles.");
                }
            }
        }

        /// <summary>Tiles connected to <paramref name="start"/>, optionally as if all destructible obstacles were gone.</summary>
        private static bool[,] Flood(RoomLayout layout, Vector2Int start, bool throughDestructible)
        {
            Vector2Int size = layout.Size;
            var seen = new bool[size.x, size.y];
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(start);
            seen[start.x, start.y] = true;
            Vector2Int[] steps = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            while (queue.Count > 0)
            {
                Vector2Int t = queue.Dequeue();
                foreach (Vector2Int step in steps)
                {
                    Vector2Int n = t + step;
                    if (!layout.InBounds(n.x, n.y) || seen[n.x, n.y])
                        continue;
                    RoomTile tile = layout[n.x, n.y];
                    if (!IsWalkable(tile) && !(throughDestructible && tile == RoomTile.Destructible))
                        continue;
                    seen[n.x, n.y] = true;
                    queue.Enqueue(n);
                }
            }
            return seen;
        }

        /// <summary>Position as the designer sees it in the text: row 1 = top line, column 1 = first character.</summary>
        private static string Describe(RoomLayout layout, Vector2Int tile) =>
            $"row {layout.Size.y - tile.y}, column {tile.x + 1}";
    }
}
