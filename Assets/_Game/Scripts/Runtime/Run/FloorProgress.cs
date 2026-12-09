namespace Game.Run
{
    /// <summary>
    /// When a floor is done (GDD ch. 2): the boss is beaten, or every combat room is cleared.
    /// Plain logic; <see cref="RunManager"/> feeds it room events.
    /// </summary>
    public sealed class FloorProgress
    {
        private readonly int _combatRooms;
        private int _clearedCombatRooms;

        public bool IsComplete { get; private set; }

        public FloorProgress(int combatRooms)
        {
            _combatRooms = combatRooms;
        }

        /// <summary>Returns true only on the clear that completes the floor.</summary>
        public bool CombatRoomCleared()
        {
            _clearedCombatRooms++;
            return Complete(_clearedCombatRooms >= _combatRooms);
        }

        /// <summary>Returns true only if this completes the floor.</summary>
        public bool BossDefeated() => Complete(true);

        private bool Complete(bool condition)
        {
            if (IsComplete || !condition)
                return false;
            IsComplete = true;
            return true;
        }
    }
}
