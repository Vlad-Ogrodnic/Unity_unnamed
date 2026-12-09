using System;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>An enemy that warns before charging. Visuals (blink, arrow) listen to it.</summary>
    public interface IChargeTelegraph
    {
        /// <summary>The warning starts. Carries the locked charge direction.</summary>
        event Action<Vector3> TelegraphStarted;

        /// <summary>The warning ends (the charge starts, or it was interrupted).</summary>
        event Action TelegraphEnded;
    }
}
