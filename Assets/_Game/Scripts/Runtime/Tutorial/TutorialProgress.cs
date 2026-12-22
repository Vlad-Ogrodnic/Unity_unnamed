using System.Collections.Generic;

namespace Game.Tutorial
{
    /// <summary>
    /// How far the player is in one lesson, as plain logic. Goals count in any order: one reached before
    /// its text came up is not asked for again.
    /// </summary>
    public sealed class TutorialProgress
    {
        private readonly IReadOnlyList<TutorialGoal> _goals;
        private readonly HashSet<TutorialGoal> _achieved = new HashSet<TutorialGoal>();
        private float _shownFor;

        /// <summary>The text on screen. Stays on the last one.</summary>
        public int StepIndex { get; private set; }

        /// <summary>Everything the lesson asks for was done, even if texts are still left to read.</summary>
        public bool IsLessonDone { get; private set; }

        /// <param name="goals">The goal of every step, in order.</param>
        public TutorialProgress(IReadOnlyList<TutorialGoal> goals)
        {
            _goals = goals;
            IsLessonDone = AllAchieved();
        }

        /// <summary>Returns true the first time a goal is reached.</summary>
        public bool Achieve(TutorialGoal goal)
        {
            if (!_achieved.Add(goal))
                return false;

            IsLessonDone = AllAchieved();
            SkipAchieved();
            return true;
        }

        public void Tick(float deltaTime, float readDuration)
        {
            if (StepIndex >= _goals.Count - 1 || _goals[StepIndex] != TutorialGoal.Read)
                return;

            _shownFor += deltaTime;
            if (_shownFor < readDuration)
                return;
            Next();
            SkipAchieved();
        }

        private void SkipAchieved()
        {
            while (StepIndex < _goals.Count - 1 && _achieved.Contains(_goals[StepIndex]))
                Next();
        }

        private void Next()
        {
            StepIndex++;
            _shownFor = 0f;
        }

        private bool AllAchieved()
        {
            foreach (TutorialGoal goal in _goals)
            {
                if (goal != TutorialGoal.Read && !_achieved.Contains(goal))
                    return false;
            }
            return true;
        }
    }
}
