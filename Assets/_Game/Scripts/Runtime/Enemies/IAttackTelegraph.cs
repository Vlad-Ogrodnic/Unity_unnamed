using System;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>An enemy that warns before attacking. Visuals (blink) listen to it.</summary>
    public interface IAttackTelegraph
    {
        /// <summary>The warning starts. Carries the locked attack direction, or zero if it attacks all around.</summary>
        event Action<Vector3> TelegraphStarted;

        /// <summary>The warning ends (the attack starts, or it was interrupted).</summary>
        event Action TelegraphEnded;
    }
}
