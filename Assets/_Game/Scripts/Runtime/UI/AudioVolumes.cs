using UnityEngine;
using UnityEngine.Audio;

namespace Game.UI
{
    /// <summary>The volumes saved by the audio settings and how they are set on the mixer, for the menu and the game scenes.</summary>
    public static class AudioVolumes
    {
        public const string MasterKey = "Audio.MasterVolume";
        public const string MusicKey = "Audio.MusicVolume";
        public const string SfxKey = "Audio.SfxVolume";

        private const string MasterParameter = "MasterVolume";
        private const string MusicParameter = "MusicVolume";
        private const string SfxParameter = "SfxVolume";
        private const float MinimumDecibels = -80f;

        /// <summary>A saved volume from 0 to 1; full if never saved.</summary>
        public static float Saved(string key) => PlayerPrefs.GetFloat(key, 1f);

        /// <summary>Sets the saved volumes on the mixer. Not before Start: a mixer ignores values set while its scene loads.</summary>
        public static void ApplySaved(AudioMixer mixer)
        {
            SetMaster(mixer, Saved(MasterKey));
            SetMusic(mixer, Saved(MusicKey));
            SetSfx(mixer, Saved(SfxKey));
        }

        public static void SetMaster(AudioMixer mixer, float volume) => Set(mixer, MasterParameter, volume);
        public static void SetMusic(AudioMixer mixer, float volume) => Set(mixer, MusicParameter, volume);
        public static void SetSfx(AudioMixer mixer, float volume) => Set(mixer, SfxParameter, volume);

        private static void Set(AudioMixer mixer, string parameter, float volume)
        {
            // The UI stores a linear gain. The mixer expects decibels.
            float decibels = volume > 0f ? 20f * Mathf.Log10(volume) : MinimumDecibels;
            mixer.SetFloat(parameter, Mathf.Max(MinimumDecibels, decibels));
        }
    }
}
