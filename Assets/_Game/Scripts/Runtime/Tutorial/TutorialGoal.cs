namespace Game.Tutorial
{
    /// <summary>What moves a tutorial text on. Stored by number in the config: only add at the end.</summary>
    public enum TutorialGoal
    {
        /// <summary>Nothing to do: the text stays for the reading time. Never keeps a door closed.</summary>
        Read,
        Moved,
        Fired,
        MeleeSwung,
        RoomCleared,
        PotionDrunk,
        BombThrown,
        ObstacleBroken,
        ItemTaken,
        UpgradeBought
    }
}
