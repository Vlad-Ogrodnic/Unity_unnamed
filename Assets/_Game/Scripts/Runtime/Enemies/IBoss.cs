namespace Game.Enemies
{
    /// <summary>Marks an enemy as a boss, so the UI can show its name and health.</summary>
    public interface IBoss
    {
        string DisplayName { get; }
    }
}
