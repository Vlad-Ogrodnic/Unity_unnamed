namespace Game.Player
{
    /// <summary>
    /// The controls the player can rebind (GDD ch. 3). Serialized in the menu scene, so add new values
    /// at the end. Pause stays on Esc; Dash is added when it exists.
    /// </summary>
    public enum BindableAction
    {
        MoveUp,
        MoveDown,
        MoveLeft,
        MoveRight,
        Fire,
        Melee,
        Potion,
        Bomb,
        Interact,

        /// <summary>Has no row in the Controls menu yet.</summary>
        Inventory,
    }
}
