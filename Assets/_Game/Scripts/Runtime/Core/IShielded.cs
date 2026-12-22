namespace Game.Core
{
    /// <summary>Something that at times can't be hurt at all, so the HUD can say so.</summary>
    public interface IShielded
    {
        bool IsShielded { get; }
    }
}
