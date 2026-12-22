namespace Game.Player
{
    /// <summary>Where the rebound keys are kept. Tests use one in memory.</summary>
    public interface IBindingStore
    {
        /// <summary>The saved binding-override JSON, or an empty string if nothing was saved.</summary>
        string Load();

        void Save(string json);
    }
}
