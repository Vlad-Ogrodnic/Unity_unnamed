using System;

namespace Game.Enemies
{
    /// <summary>An enemy that hits the floor or blows up hard enough to shake the screen.</summary>
    public interface IHeavyImpact
    {
        event Action Impacted;
    }
}
