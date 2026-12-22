using System;
using Game.UI;
using UnityEngine;
using UnityEngine.Audio;
using Random = UnityEngine.Random;

namespace Game.Feedback
{
    /// <summary>
    /// Plays what is requested through the <see cref="SoundBank"/>, on a fixed set of audio sources.
    /// One per scene. Uses real time, so it isn't affected by hit stop, the pause or the end screen.
    /// </summary>
    public sealed class SoundPlayer : MonoBehaviour
    {
        [SerializeField] private SoundBank _bank;
        [SerializeField] private AudioMixerGroup _output;

        [Tooltip("How many sounds can be heard at once. Beyond that, the oldest one is cut off.")]
        [SerializeField, Range(1, 32)] private int _voices = 16;

        private AudioSource[] _sources;
        private float[] _readyTimes;
        private int _next;

        private void Awake()
        {
            _readyTimes = new float[Enum.GetValues(typeof(SoundId)).Length];
            _sources = new AudioSource[_voices];
            for (int i = 0; i < _sources.Length; i++)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.outputAudioMixerGroup = _output;
                _sources[i] = source;
            }
        }

        private void OnEnable() => _bank.Requested += Play;

        private void OnDisable() => _bank.Requested -= Play;

        // Not in Awake: the mixer resets its values while the scene is still loading.
        private void Start() => AudioVolumes.ApplySaved(_output.audioMixer);

        private void Play(SoundId id)
        {
            float now = Time.unscaledTime;
            if (now < _readyTimes[(int)id])
                return;

            SoundBank.Sound sound = _bank.Find(id);
            if (sound == null || sound.Clips.Length == 0)
                return;

            _readyTimes[(int)id] = now + sound.MinInterval;
            AudioSource source = TakeSource();
            source.clip = sound.Clips[Random.Range(0, sound.Clips.Length)];
            source.volume = sound.Volume;
            source.pitch = 1f + Random.Range(-sound.PitchVariation, sound.PitchVariation);
            source.Play();
        }

        /// <summary>A free source, or the one that started longest ago.</summary>
        private AudioSource TakeSource()
        {
            int start = _next;
            for (int i = 0; i < _sources.Length; i++)
            {
                int index = (start + i) % _sources.Length;
                if (_sources[index].isPlaying)
                    continue;
                _next = (index + 1) % _sources.Length;
                return _sources[index];
            }
            _next = (start + 1) % _sources.Length;
            return _sources[start];
        }
    }
}
