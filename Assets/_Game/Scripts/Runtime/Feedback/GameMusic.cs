using System.Collections.Generic;
using Game.Core;
using Game.Dungeon;
using Game.Enemies;
using Game.Rooms;
using Game.Run;
using Game.UI;
using UnityEngine;
using UnityEngine.Audio;

namespace Game.Feedback
{
    /// <summary>
    /// The dungeon loop; crossfades to the boss loop while a boss is fought, plays softly in pause and fades
    /// out when the run ends. One per scene. Uses real time, so it isn't affected by frozen game time.
    /// </summary>
    public sealed class GameMusic : MonoBehaviour
    {
        private enum Track
        {
            None,
            Dungeon,
            Boss
        }

        // A long frame (building a floor) must not skip a whole fade.
        private const float MaxStep = 0.1f;

        [SerializeField] private GameMusicConfig _config;
        [SerializeField] private AudioMixerGroup _output;
        [SerializeField] private FloorBuilder _floor;
        [SerializeField] private RunManager _run;
        [SerializeField] private PauseMenu _pause;

        private AudioSource _dungeonSource;
        private AudioSource _bossSource;
        private float _dungeonFade;
        private float _bossFade;
        private float _pauseLevel = 1f;
        private Track _track = Track.Dungeon;
        private Room _bossRoom;
        private Health _boss;

        private void Awake()
        {
            _dungeonSource = CreateSource(_config.DungeonLoop);
            _bossSource = CreateSource(_config.BossLoop);
        }

        private void OnEnable()
        {
            _floor.FloorBuilt += OnFloorBuilt;
            _run.RunEnded += OnRunEnded;
            // Keeps running, silent, under the boss loop.
            _dungeonSource.Play();
        }

        private void OnDisable()
        {
            _floor.FloorBuilt -= OnFloorBuilt;
            _run.RunEnded -= OnRunEnded;
            Unhook();
        }

        private void Update()
        {
            float step = Mathf.Min(Time.unscaledDeltaTime, MaxStep);
            float fadeStep = step / (_track == Track.None ? _config.EndFadeDuration : _config.CrossfadeDuration);
            _dungeonFade = Mathf.MoveTowards(_dungeonFade, _track == Track.Dungeon ? 1f : 0f, fadeStep);
            _bossFade = Mathf.MoveTowards(_bossFade, _track == Track.Boss ? 1f : 0f, fadeStep);
            _pauseLevel = Mathf.MoveTowards(_pauseLevel, _pause.IsPaused ? _config.PauseVolume : 1f, step / _config.PauseFadeDuration);

            _dungeonSource.volume = _config.DungeonVolume * Loudness(_dungeonFade) * _pauseLevel;
            _bossSource.volume = _config.BossVolume * Loudness(_bossFade) * _pauseLevel;
            if (_bossFade <= 0f && _bossSource.isPlaying)
                _bossSource.Stop();
        }

        // Equal power, so the music doesn't dip halfway through a crossfade.
        private static float Loudness(float fade) => Mathf.Sin(fade * Mathf.PI * 0.5f);

        private AudioSource CreateSource(AudioClip clip)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.outputAudioMixerGroup = _output;
            source.clip = clip;
            source.loop = true;
            source.volume = 0f;
            source.priority = 0; // The last to be dropped when too much plays at once.
            return source;
        }

        private void OnFloorBuilt(FloorLayout layout, IReadOnlyList<Room> rooms)
        {
            Unhook();
            if (!_run.HasEnded)
                _track = Track.Dungeon;

            for (int i = 0; i < layout.Rooms.Count; i++)
            {
                if (layout.Rooms[i].Type != RoomType.Boss)
                    continue;
                foreach (Health enemy in rooms[i].Enemies)
                {
                    if (!enemy.TryGetComponent(out IBoss _))
                        continue;
                    _bossRoom = rooms[i];
                    _boss = enemy;
                }
            }
            if (_boss == null)
                return;
            _bossRoom.FightStarted += OnBossFightStarted;
            _boss.Died += OnBossDied;
        }

        private void OnBossFightStarted(Room _)
        {
            if (_run.HasEnded)
                return;
            _track = Track.Boss;
            _bossSource.Play();
        }

        private void OnBossDied()
        {
            if (!_run.HasEnded)
                _track = Track.Dungeon;
        }

        private void OnRunEnded(bool _) => _track = Track.None;

        private void Unhook()
        {
            if (_bossRoom != null)
                _bossRoom.FightStarted -= OnBossFightStarted;
            if (_boss != null)
                _boss.Died -= OnBossDied;
            _bossRoom = null;
            _boss = null;
        }
    }
}
