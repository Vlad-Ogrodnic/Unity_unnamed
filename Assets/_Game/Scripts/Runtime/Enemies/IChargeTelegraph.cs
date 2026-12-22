namespace Game.Enemies
{
    /// <summary>
    /// An enemy that warns before charging. The announced direction is the locked charge direction,
    /// never zero; the floor arrow points along it.
    /// </summary>
    public interface IChargeTelegraph : IAttackTelegraph
    {
    }
}
