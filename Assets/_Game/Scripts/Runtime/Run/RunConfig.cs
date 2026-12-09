using UnityEngine;

namespace Game.Run
{
    /// <summary>Run-wide values (GDD ch. 2, Structura unui run).</summary>
    [CreateAssetMenu(menuName = "Game/Run Config", fileName = "RunConfig")]
    public sealed class RunConfig : ScriptableObject
    {
        [Tooltip("Floors in a run (GDD: 3 in the MVP). Finishing the last one wins the run.")]
        [SerializeField, Min(1)] private int _floorCount = 3;

        [SerializeField] private Stairs _stairsPrefab;

        [Tooltip("Scene loaded by the 'Main menu' buttons. Empty = the buttons are hidden.")]
        [SerializeField] private string _mainMenuScene = "";

        public int FloorCount => _floorCount;
        public Stairs StairsPrefab => _stairsPrefab;
        public string MainMenuScene => _mainMenuScene;
    }
}
