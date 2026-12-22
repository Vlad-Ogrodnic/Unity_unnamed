using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace Game.UI
{
    [DisallowMultipleComponent]
    public sealed class AudioSettingsController : MonoBehaviour
    {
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
            PlayerPrefs.SetFloat(AudioVolumes.MasterKey, _masterSlider.normalizedValue);
            PlayerPrefs.SetFloat(AudioVolumes.MusicKey, _musicSlider.normalizedValue);
            PlayerPrefs.SetFloat(AudioVolumes.SfxKey, _sfxSlider.normalizedValue);
            PlayerPrefs.Save();
        }

        public void RestoreSavedVolumes()
        {
            _masterSlider.normalizedValue = AudioVolumes.Saved(AudioVolumes.MasterKey);
            _musicSlider.normalizedValue = AudioVolumes.Saved(AudioVolumes.MusicKey);
            _sfxSlider.normalizedValue = AudioVolumes.Saved(AudioVolumes.SfxKey);
            PreviewMaster(_masterSlider.value);
            PreviewMusic(_musicSlider.value);
            PreviewSfx(_sfxSlider.value);
        }

        private void PreviewMaster(float _) => AudioVolumes.SetMaster(_mixer, _masterSlider.normalizedValue);
        private void PreviewMusic(float _) => AudioVolumes.SetMusic(_mixer, _musicSlider.normalizedValue);
        private void PreviewSfx(float _) => AudioVolumes.SetSfx(_mixer, _sfxSlider.normalizedValue);
    }
}
