using System;
using Game.Core;

namespace Game.Enemies
{
    /// <summary>
    /// An enemy that calls others to help it. Unlike with <see cref="IEnemySpawner"/>, the room doesn't wait for
    /// them: they die with whoever called them.
    /// </summary>
    public interface ISummoner
    {
        event Action<Health> Summoned;
    }
}
