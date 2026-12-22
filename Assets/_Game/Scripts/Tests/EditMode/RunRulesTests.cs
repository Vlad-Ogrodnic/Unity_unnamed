using Game.Core;
using Game.Run;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class RunRulesTests
    {
        [Test]
        public void Floor_CompletesWhenAllCombatRoomsAreCleared_Once()
        {
            var floor = new FloorProgress(3);
            Assert.That(floor.CombatRoomCleared(), Is.False);
            Assert.That(floor.CombatRoomCleared(), Is.False);
            Assert.That(floor.CombatRoomCleared(), Is.True);
            Assert.That(floor.BossDefeated(), Is.False, "already complete: no second stairs");
        }

        [Test]
        public void Floor_CompletesWhenTheBossIsBeaten_EvenWithRoomsLeft()
        {
            var floor = new FloorProgress(8);
            floor.CombatRoomCleared();
            Assert.That(floor.BossDefeated(), Is.True);
            Assert.That(floor.IsComplete, Is.True);
        }

        [Test]
        public void GameTime_StaysFrozenWhileAnyHolderNeedsIt()
        {
            // A play session that ended in a menu leaves its hold behind in the Editor.
            GameTime.Reset();
            var hitStop = new object();
            var endScreen = new object();
            try
            {
                GameTime.Freeze(hitStop, blocksInput: false);
                Assert.That(GameTime.BlocksInput, Is.False, "keys pressed during hit stop must count");
                GameTime.Freeze(endScreen);
                Assert.That(GameTime.BlocksInput, Is.True);
                GameTime.Release(hitStop);
                Assert.That(Time.timeScale, Is.EqualTo(0f), "hit stop ending must not un-freeze the end screen");

                GameTime.Release(endScreen);
                Assert.That(Time.timeScale, Is.EqualTo(1f));
            }
            finally
            {
                GameTime.Reset();
            }
        }
    }
}
