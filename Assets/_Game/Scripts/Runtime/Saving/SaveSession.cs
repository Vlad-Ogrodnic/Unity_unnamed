using UnityEngine;

namespace Game.Saving
{
    /// <summary>
    /// What the main menu tells the game scene: the slot of this run and, when continuing, its save.
    /// The slot stays the same when the player restarts. Without one (scene opened directly) nothing is saved.
    /// </summary>
    public static class SaveSession
    {
        private const int NoSlot = -1;

        private static RunSave _toContinue;

        public static int Slot { get; private set; } = NoSlot;
        public static bool HasSlot => Slot != NoSlot;

        public static void StartNew(int slot)
        {
            Slot = slot;
            _toContinue = null;
        }

        public static void Continue(int slot, RunSave save)
        {
            Slot = slot;
            _toContinue = save;
        }

        /// <summary>The save to continue, only once: a restart afterwards is a new run. Null for a new run.</summary>
        public static RunSave TakeSave()
        {
            RunSave save = _toContinue;
            _toContinue = null;
            return save;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            Slot = NoSlot;
            _toContinue = null;
        }
    }
}
