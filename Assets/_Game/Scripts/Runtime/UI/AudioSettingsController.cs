using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace Game.UI
{
    [DisallowMultipleComponent]
    public sealed class AudioSettingsController : MonoBehaviour
    {
        private const string MasterParameter = "MasterVolume";
        private const string MusicParameter = "MusicVolume";
        private const string SfxParameter = "SfxVolume";
        private const string MasterKey = "Audio.MasterVolume";
        private const string MusicKey = "Audio.MusicVolume";
        private const string SfxKey = "Audio.SfxVolume";
        private const float MinimumDecibels = -80f;

        [SerializeField] private AudioMixer _mixer;
        [SerializeField] private Slider _masterSlider;
        [SerializeField] private Slider _musicSlider;
        [SerializeField] private Slider _sfxSlider;

        private void Start()
        {
            RestoreSavedVolumes();
            _masterSlider.onValueChanged.AddListener(PreviewMaster);
            _musicSlider.onValueChanged.AddListener(PreviewMusic);
            _sfxSlider.onValueChanged.AddListener(PreviewSfx);
        }

        private void OnDestroy()
        {
            _masterSlider.onValueChanged.RemoveListener(PreviewMaster);
            _musicSlider.onValueChanged.RemoveListener(PreviewMusic);
            _sfxSlider.onValueChanged.RemoveListener(PreviewSfx);
        }

        public void Apply()
        {
            PlayerPrefs.SetFloat(MasterKey, _masterSlider.normalizedValue);
            PlayerPrefs.SetFloat(MusicKey, _musicSlider.normalizedValue);
            PlayerPrefs.SetFloat(SfxKey, _sfxSlider.normalizedValue);
            PlayerPrefs.Save();
        }

        public void RestoreSavedVolumes()
        {
            _masterSlider.normalizedValue = PlayerPrefs.GetFloat(MasterKey, 1f);
            _musicSlider.normalizedValue = PlayerPrefs.GetFloat(MusicKey, 1f);
            _sfxSlider.normalizedValue = PlayerPrefs.GetFloat(SfxKey, 1f);
            PreviewMaster(_masterSlider.value);
            PreviewMusic(_musicSlider.value);
            PreviewSfx(_sfxSlider.value);
        }

        private void PreviewMaster(float _) => SetVolume(MasterParameter, _masterSlider.normalizedValue);
        private void PreviewMusic(float _) => SetVolume(MusicParameter, _musicSlider.normalizedValue);
        private void PreviewSfx(float _) => SetVolume(SfxParameter, _sfxSlider.normalizedValue);

        private void SetVolume(string parameter, float volume)
        {
            // The UI stores a linear gain. The mixer expects decibels.
            float decibels = volume > 0f ? 20f * Mathf.Log10(volume) : MinimumDecibels;
            _mixer.SetFloat(parameter, Mathf.Max(MinimumDecibels, decibels));
        }
    }
}
