using UnityEngine;
using UnityEngine.Serialization;

namespace Game.UI
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class MenuSoundController : MonoBehaviour
    {
        public static MenuSoundController Instance { get; private set; }

        [Header("Sound Effects")]
        [SerializeField, FormerlySerializedAs("hoverSound")] private AudioClip _hoverSound;
        [SerializeField, FormerlySerializedAs("clickSound")] private AudioClip _clickSound;

        [Header("Volume Settings")]
        [SerializeField, Range(0f, 1f), FormerlySerializedAs("hoverVolume")]
        private float _hoverVolume = 0.25f;

        [SerializeField, Range(0f, 1f), FormerlySerializedAs("clickVolume")]
        private float _clickVolume = 0.4f;

        private AudioSource _audioSource;

        private void Awake()
        {
            Instance = this;
            _audioSource = GetComponent<AudioSource>();
        }

        public void PlayHover()
        {
            if (_hoverSound != null)
                _audioSource.PlayOneShot(_hoverSound, _hoverVolume);
        }

        public void PlayClick()
        {
            if (_clickSound != null)
                _audioSource.PlayOneShot(_clickSound, _clickVolume);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}
