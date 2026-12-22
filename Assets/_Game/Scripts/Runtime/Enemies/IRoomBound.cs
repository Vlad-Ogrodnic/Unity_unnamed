using UnityEngine;

namespace Game.Enemies
{
    /// <summary>An enemy that obstacles don't stop (it flies), so its room tells it where the walls are.</summary>
    public interface IRoomBound
    {
        /// <param name="playArea">The room's floor between the walls, in world space.</param>
        void SetBounds(Bounds playArea);
    }
}
