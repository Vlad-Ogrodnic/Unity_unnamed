using Game.Tutorial;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class TutorialProgressTests
    {
        private const float ReadTime = 5f;

        [Test]
        public void GoalReachedEarly_CompletesTheLessonAndSkipsItsText()
        {
            // The player buys something while the first text is still being read: the door must not stay shut.
            var progress = new TutorialProgress(new[] { TutorialGoal.Read, TutorialGoal.UpgradeBought, TutorialGoal.Read });
            Assert.That(progress.IsLessonDone, Is.False);

            progress.Achieve(TutorialGoal.UpgradeBought);
            Assert.That(progress.IsLessonDone, Is.True);
            Assert.That(progress.StepIndex, Is.EqualTo(0), "the first text is still being read");

            progress.Tick(ReadTime, ReadTime);
            Assert.That(progress.StepIndex, Is.EqualTo(2));
        }

        [Test]
        public void LessonIsDone_OnlyWhenEveryActionWasDone()
        {
            var progress = new TutorialProgress(new[] { TutorialGoal.BombThrown, TutorialGoal.ObstacleBroken });

            progress.Achieve(TutorialGoal.BombThrown);
            Assert.That(progress.IsLessonDone, Is.False);
            Assert.That(progress.StepIndex, Is.EqualTo(1));

            progress.Achieve(TutorialGoal.ObstacleBroken);
            Assert.That(progress.IsLessonDone, Is.True);
        }
    }
}
