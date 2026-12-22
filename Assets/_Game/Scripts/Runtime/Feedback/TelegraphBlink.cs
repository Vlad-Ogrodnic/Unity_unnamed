using Game.Enemies;
using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Feedback
{
    /// <summary>Lives on an enemy's <c>Visual</c>: blinks white while the enemy warns before an attack.</summary>
    public sealed class TelegraphBlink : MonoBehaviour
    {
        [Tooltip("Component implementing IAttackTelegraph (the enemy's behaviour).")]
        [FormerlySerializedAs("_charger")]
        [SerializeField] private MonoBehaviour _source;

        private IAttackTelegraph _telegraph;
        [SerializeField] private FeedbackConfig _config;
        [Tooltip("Renderers to affect. Empty = every renderer under this object.")]
        [SerializeField] private Renderer[] _renderers = System.Array.Empty<Renderer>();

        private RendererFlash _flash;
        private bool _blinking;
        private float _startTime;

        private void Awake()
        {
            _telegraph = (IAttackTelegraph)_source;
            _flash = new RendererFlash(TargetRenderers(), _config.HitFlashMaterial);
        }

        private void OnEnable()
        {
            _telegraph.TelegraphStarted += OnStarted;
            _telegraph.TelegraphEnded += OnEnded;
        }

        private void OnDisable()
        {
            _telegraph.TelegraphStarted -= OnStarted;
            _telegraph.TelegraphEnded -= OnEnded;
            OnEnded();
        }

        private void Update()
        {
            if (!_blinking)
                return;

            float interval = _config.TelegraphBlinkInterval;
            _flash.Set(Mathf.Repeat(Time.time - _startTime, 2f * interval) < interval);
        }

        private void OnStarted(Vector3 _)
        {
            _blinking = true;
            _startTime = Time.time;
        }

        private void OnEnded()
        {
            _blinking = false;
            _flash.Set(false);
        }

        private Renderer[] TargetRenderers() =>
            _renderers != null && _renderers.Length > 0 ? _renderers : GetComponentsInChildren<Renderer>(true);
    }
}
