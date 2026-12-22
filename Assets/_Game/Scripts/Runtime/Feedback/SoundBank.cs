using System;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>
    /// The clips and mix of every sound effect. It is also the channel between whoever makes a sound and the
    /// scene's <see cref="SoundPlayer"/>: enemies and pickups appear at runtime, but their prefabs can refer to
    /// this asset. Without a SoundPlayer in the scene nothing is heard.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Sound Bank", fileName = "SoundBank")]
    public sealed class SoundBank : ScriptableObject
    {
        [Serializable]
        public sealed class Sound
        {
            [SerializeField] private SoundId _id;

            [Tooltip("One of these is picked at random each time.")]
            [SerializeField] private AudioClip[] _clips = Array.Empty<AudioClip>();

            [SerializeField, Range(0f, 1f)] private float _volume = 1f;

            [Tooltip("Random pitch change up or down: 0.1 = between 90% and 110%.")]
            [SerializeField, Range(0f, 0.5f)] private float _pitchVariation;

            [Tooltip("Real seconds before it can be heard again, so many hits at once don't add up.")]
            [SerializeField, Min(0.01f)] private float _minInterval = 0.05f;

            public SoundId Id => _id;
            public AudioClip[] Clips => _clips;
            public float Volume => _volume;
            public float PitchVariation => _pitchVariation;
            public float MinInterval => _minInterval;
        }

        [SerializeField] private Sound[] _sounds = Array.Empty<Sound>();

        /// <summary>For the scene's <see cref="SoundPlayer"/>.</summary>
        public event Action<SoundId> Requested;

        public void Play(SoundId id) => Requested?.Invoke(id);

        /// <summary>The sound's settings, or null if the bank doesn't have it.</summary>
        public Sound Find(SoundId id)
        {
            foreach (Sound sound in _sounds)
            {
                if (sound.Id == id)
                    return sound;
            }
            return null;
        }
    }
}
