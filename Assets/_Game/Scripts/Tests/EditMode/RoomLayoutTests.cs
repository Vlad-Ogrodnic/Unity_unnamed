using System.IO;
using Game.Rooms;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class RoomLayoutTests
    {
        private static string[] LayoutFiles() =>
            Directory.GetFiles(Path.Combine(Application.dataPath, "_Game/Data/RoomLayouts"), "Room_*.txt");

        [TestCaseSource(nameof(LayoutFiles))]
        public void EveryLayout_FollowsTheRoomRules(string path)
        {
            RoomLayout layout = RoomLayout.Parse(Path.GetFileNameWithoutExtension(path), File.ReadAllText(path));
            Assert.That(RoomLayoutValidator.Validate(layout), Is.Empty);
        }

        [Test]
        public void Validator_CatchesBlockedDoorUnreachableTilesAndEnemiesAtTheDoor()
        {
            // 1x1: '#' in front of the west door, a walled-off pocket in the north-east, an enemy at the south door.
            string text = "size: 1x1\n" +
                          "..............#...\n" +
                          "..............#...\n" +
                          "..............####\n" +
                          "..................\n" +
                          "#.................\n" +
                          "..................\n" +
                          "..................\n" +
                          "..................\n" +
                          "..................\n" +
                          "........C.........\n";
            var errors = RoomLayoutValidator.Validate(RoomLayout.Parse("Bad", text));

            Assert.That(errors.Exists(e => e.Contains("door approach")), Is.True, "blocked door");
            Assert.That(errors.Exists(e => e.Contains("can't be reached")), Is.True, "unreachable pocket");
            Assert.That(errors.Exists(e => e.Contains("closer than")), Is.True, "enemy at the door");
        }

        [Test]
        public void Validator_AllowsFloorBehindDestructibles_AndDropsOutsideIt()
        {
            // The middle of the room is empty floor inside a ring of 'X'.
            RoomLayout layout = RoomLayout.Parse("Pocket", RoomWithMiddle(".."));

            Assert.That(RoomLayoutValidator.Validate(layout), Is.Empty);
            Vector2Int drop = RoomLayoutValidator.DropTile(layout);
            bool insideRing = drop.x >= 7 && drop.x <= 10 && drop.y >= 3 && drop.y <= 6;
            Assert.That(insideRing, Is.False, $"drop point {drop} is behind destructible obstacles");
        }

        [Test]
        public void Validator_CatchesEnemiesAndDoorsBehindDestructibles()
        {
            var errors = RoomLayoutValidator.Validate(RoomLayout.Parse("Enemy", RoomWithMiddle("C.")));
            Assert.That(errors.Exists(e => e.Contains("enemy") && e.Contains("without destroying")), Is.True, "sealed enemy");

            string sealedWestDoor = "size: 1x1\n" +
                                    "..................\n" +
                                    "..................\n" +
                                    "..................\n" +
                                    "XXX...............\n" +
                                    "..X...............\n" +
                                    "..X...............\n" +
                                    "XXX...............\n" +
                                    "..................\n" +
                                    "..................\n" +
                                    "..................\n";
            errors = RoomLayoutValidator.Validate(RoomLayout.Parse("Door", sealedWestDoor));
            Assert.That(errors.Exists(e => e.Contains("door") && e.Contains("without destroying")), Is.True, "sealed door");
        }

        [TestCase("", 1, 0)]
        [TestCase("floors: 2+\n", 2, 0)]
        [TestCase("floors: 1-2\n", 1, 2)]
        [TestCase("floors: 3\n", 3, 3)]
        public void FloorsLine_SaysWhereTheRoomMayAppear(string line, int first, int last)
        {
            RoomLayout layout = RoomLayout.Parse("Floors", RoomWithMiddle("..").Replace("size: 1x1\n", "size: 1x1\n" + line));

            Assert.That((layout.FirstFloor, layout.LastFloor), Is.EqualTo((first, last)));
        }

        /// <summary>A 1x1 room whose 2x2 middle is ringed by 'X'; <paramref name="tiles"/> is its upper row.</summary>
        private static string RoomWithMiddle(string tiles) =>
            "size: 1x1\n" +
            "..................\n" +
            "..................\n" +
            "..................\n" +
            ".......XXXX.......\n" +
            $".......X{tiles}X.......\n" +
            ".......X..X.......\n" +
            ".......XXXX.......\n" +
            "..................\n" +
            "..................\n" +
            "..................\n";
    }
}
