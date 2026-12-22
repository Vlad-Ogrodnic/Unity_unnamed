using System;
using Game.Core;

namespace Game.Enemies
{
    /// <summary>An enemy that leaves other enemies behind. The room isn't cleared until those are dead too.</summary>
    public interface IEnemySpawner
    {
        event Action<Health> Spawned;
    }
}
