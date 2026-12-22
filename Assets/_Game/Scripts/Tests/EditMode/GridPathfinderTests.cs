using System.Collections.Generic;
using Game.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class GridPathfinderTests
    {
        private readonly List<Vector2Int> _path = new List<Vector2Int>();

        [Test]
        public void WalksOutOfAPocketWithoutCuttingCorners()
        {
            // The goal is right behind the back wall of a U, so walking straight at it gets stuck.
            var blocked = new HashSet<Vector2Int>
            {
                new Vector2Int(1, -1), new Vector2Int(1, 0), new Vector2Int(1, 1),
                new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
            };
            var goal = new Vector2Int(3, 0);

            Assert.IsTrue(new GridPathfinder(8).TryFind(Vector2Int.zero, goal, blocked.Contains, _path));

            Assert.AreEqual(goal, _path[_path.Count - 1]);
            Vector2Int previous = Vector2Int.zero;
            foreach (Vector2Int tile in _path)
            {
                Assert.IsFalse(blocked.Contains(tile), $"Walks into {tile}");
                Assert.LessOrEqual(Mathf.Max(Mathf.Abs(tile.x - previous.x), Mathf.Abs(tile.y - previous.y)), 1, "Skips a tile");
                Assert.IsFalse(blocked.Contains(new Vector2Int(tile.x, previous.y)) || blocked.Contains(new Vector2Int(previous.x, tile.y)), $"Cuts a corner at {tile}");
                previous = tile;
            }
        }

        [Test]
        public void FindsNoWayToAWalledOffGoal()
        {
            var goal = new Vector2Int(4, 0);
            bool Blocked(Vector2Int tile) => tile.x == 2;

            Assert.IsFalse(new GridPathfinder(6).TryFind(Vector2Int.zero, goal, Blocked, _path));
            Assert.IsEmpty(_path);
        }
    }
}
