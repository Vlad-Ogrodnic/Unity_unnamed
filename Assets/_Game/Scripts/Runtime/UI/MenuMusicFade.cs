using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

namespace Game.UI
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class MenuMusicFade : MonoBehaviour
    {
        [Header("Fade Settings")]
        [SerializeField, FormerlySerializedAs("fadeDuration")] private float _fadeDuration = 3f;

        private AudioSource _audioSource;

        private void Start()
        {
            _audioSource = GetComponent<AudioSource>();

            float targetVolume = _audioSource.volume;

            _audioSource.volume = 0f;
            _audioSource.Play();

            StartCoroutine(FadeIn(targetVolume));
        }

        private IEnumerator FadeIn(float targetVolume)
        {
            float elapsedTime = 0f;

            while (elapsedTime < _fadeDuration)
            {
                elapsedTime += Time.unscaledDeltaTime;

                _audioSource.volume = Mathf.Lerp(
                    0f,
                    targetVolume,
                    elapsedTime / _fadeDuration
                );

                yield return null;
            }

            _audioSource.volume = targetVolume;
        }
    }
}
