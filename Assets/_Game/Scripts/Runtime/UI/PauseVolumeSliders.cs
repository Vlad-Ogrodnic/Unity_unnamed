using System;
using Game.Feedback;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// The volume sliders of the pause menu. A change is heard at once and shares its saved values with the main
    /// menu's audio settings. After the effects slider stops moving, one effect plays so its volume can be judged.
    /// </summary>
    public sealed class PauseVolumeSliders : MonoBehaviour
    {
        [Serializable]
        private sealed class Row
        {
            [SerializeField] private Slider _slider;
            [SerializeField] private Text _percentage;

            public Slider Slider => _slider;

            public void Show(float volume)
            {
                _slider.SetValueWithoutNotify(volume);
                ShowPercentage(volume);
            }

            public void ShowPercentage(float volume) => _percentage.text = $"{Mathf.RoundToInt(volume * 100f)}%";
        }

        [SerializeField] private AudioMixer _mixer;
        [SerializeField] private SoundBank _bank;

        [Header("Rows (sliders from 0 to 1)")]
        [SerializeField] private Row _master;
        [SerializeField] private Row _music;
        [SerializeField] private Row _effects;

        [Header("Effects preview")]
        [SerializeField] private SoundId _previewSound = SoundId.PickupItem;

        [Tooltip("Real seconds the effects slider must stay still before the preview plays, so dragging it isn't a stream of sounds.")]
        [SerializeField, Min(0f)] private float _previewDelay = 0.15f;

        private bool _previewPending;
        private float _previewTime;
        private bool _hasUnsavedChanges;

        private void Awake()
        {
            _master.Slider.onValueChanged.AddListener(OnMasterChanged);
            _music.Slider.onValueChanged.AddListener(OnMusicChanged);
            _effects.Slider.onValueChanged.AddListener(OnEffectsChanged);
        }

        private void OnEnable()
        {
            _master.Show(AudioVolumes.Saved(AudioVolumes.MasterKey));
            _music.Show(AudioVolumes.Saved(AudioVolumes.MusicKey));
            _effects.Show(AudioVolumes.Saved(AudioVolumes.SfxKey));
        }

        /// <summary>The menu closed or the scene is unloading: write to disk once, not on every step of a drag.</summary>
        private void OnDisable()
        {
            _previewPending = false;
            if (!_hasUnsavedChanges)
                return;
            _hasUnsavedChanges = false;
            PlayerPrefs.Save();
        }

        private void Update()
        {
            if (!_previewPending || Time.unscaledTime < _previewTime)
                return;
            _previewPending = false;
            _bank.Play(_previewSound);
        }

        private void OnMasterChanged(float volume)
        {
            AudioVolumes.SetMaster(_mixer, volume);
            Remember(_master, AudioVolumes.MasterKey, volume);
        }

        private void OnMusicChanged(float volume)
        {
            AudioVolumes.SetMusic(_mixer, volume);
            Remember(_music, AudioVolumes.MusicKey, volume);
        }

        private void OnEffectsChanged(float volume)
        {
            AudioVolumes.SetSfx(_mixer, volume);
            Remember(_effects, AudioVolumes.SfxKey, volume);
            _previewPending = true;
            _previewTime = Time.unscaledTime + _previewDelay;
        }

        private void Remember(Row row, string key, float volume)
        {
            row.ShowPercentage(volume);
            PlayerPrefs.SetFloat(key, volume);
            _hasUnsavedChanges = true;
        }
    }
}
