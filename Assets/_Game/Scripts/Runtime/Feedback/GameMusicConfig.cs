using UnityEngine;

namespace Game.Feedback
{
    /// <summary>The music of a run and its fades. All times are real seconds.</summary>
    [CreateAssetMenu(menuName = "Game/Game Music Config", fileName = "GameMusicConfig")]
    public sealed class GameMusicConfig : ScriptableObject
    {
        [Header("Loops")]
        [SerializeField] private AudioClip _dungeonLoop;
        [SerializeField, Range(0f, 1f)] private float _dungeonVolume = 0.35f;
        [SerializeField] private AudioClip _bossLoop;
        [SerializeField, Range(0f, 1f)] private float _bossVolume = 0.4f;

        [Header("Fades")]
        [Tooltip("Between the two loops, and from silence at the start.")]
        [SerializeField, Min(0.01f)] private float _crossfadeDuration = 1.5f;

        [Tooltip("To silence when the run ends.")]
        [SerializeField, Min(0.01f)] private float _endFadeDuration = 1.5f;

        [Tooltip("Part of the volume that is left while the game is paused.")]
        [SerializeField, Range(0f, 1f)] private float _pauseVolume = 0.4f;

        [SerializeField, Min(0.01f)] private float _pauseFadeDuration = 0.3f;

        public AudioClip DungeonLoop => _dungeonLoop;
        public float DungeonVolume => _dungeonVolume;
        public AudioClip BossLoop => _bossLoop;
        public float BossVolume => _bossVolume;
        public float CrossfadeDuration => _crossfadeDuration;
        public float EndFadeDuration => _endFadeDuration;
        public float PauseVolume => _pauseVolume;
        public float PauseFadeDuration => _pauseFadeDuration;
    }
}
