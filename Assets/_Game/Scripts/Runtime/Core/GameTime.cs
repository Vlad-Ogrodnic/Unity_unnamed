using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// The one place that stops game time. Several things can freeze it at once (hit stop, pause
    /// menu, end screen); time runs again only when none of them holds it. Avoids one system
    /// un-freezing time that another still needs frozen.
    /// </summary>
    public static class GameTime
    {
        private static readonly HashSet<object> Holders = new HashSet<object>();

        // The holders that also stop the player's input: menus, but not a hit stop of a few frames.
        private static readonly HashSet<object> InputBlockers = new HashSet<object>();

        /// <summary>A menu holds the time. False during hit stop, so quick key presses aren't lost.</summary>
        public static bool BlocksInput => InputBlockers.Count > 0;

        public static void Freeze(object holder, bool blocksInput = true)
        {
            Holders.Add(holder);
            if (blocksInput)
                InputBlockers.Add(holder);
            Apply();
        }

        public static void Release(object holder)
        {
            Holders.Remove(holder);
            InputBlockers.Remove(holder);
            Apply();
        }

        /// <summary>Drops every hold, e.g. before loading a new scene.</summary>
        public static void Reset()
        {
            ResetOnPlay();
            Apply();
        }

        private static void Apply() => Time.timeScale = Holders.Count > 0 ? 0f : 1f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            Holders.Clear();
            InputBlockers.Clear();
        }
    }
}
