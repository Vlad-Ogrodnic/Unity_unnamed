using Game.Enemies;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>
    /// On the Forgemaster's Visual: raises the arm before an attack and brings it down, shows the hammer either in
    /// the hand or in flight, and sets more of the body on fire with every phase.
    /// </summary>
    public sealed class ForgemasterVisual : MonoBehaviour
    {
        [SerializeField] private ForgemasterBehaviour _boss;

        [Tooltip("Turns around its X axis; holds the hammer.")]
        [SerializeField] private Transform _arm;
        [SerializeField] private GameObject _heldHammer;

        [Tooltip("In flight. Spins.")]
        [SerializeField] private Transform _thrownHammer;
        [SerializeField] private GameObject _secondPhaseParts;
        [SerializeField] private GameObject _thirdPhaseParts;

        [SerializeField] private float _raisedAngle = -140f;
        [SerializeField, Min(0f)] private float _raiseSpeed = 420f;
        [SerializeField, Min(0f)] private float _swingSpeed = 1400f;
        [SerializeField, Min(0f)] private float _spinSpeed = 1100f;

        private float _angle;
        private bool _raising;

        private void OnEnable()
        {
            _boss.TelegraphStarted += OnTelegraphStarted;
            _boss.TelegraphEnded += OnTelegraphEnded;
        }

        private void OnDisable()
        {
            _boss.TelegraphStarted -= OnTelegraphStarted;
            _boss.TelegraphEnded -= OnTelegraphEnded;
        }

        private void OnTelegraphStarted(Vector3 _) => _raising = true;

        private void OnTelegraphEnded() => _raising = false;

        private void Update()
        {
            _angle = Mathf.MoveTowards(_angle, _raising ? _raisedAngle : 0f, (_raising ? _raiseSpeed : _swingSpeed) * Time.deltaTime);
            _arm.localRotation = Quaternion.Euler(_angle, 0f, 0f);

            _heldHammer.SetActive(_boss.HasHammer);
            _thrownHammer.gameObject.SetActive(!_boss.HasHammer);
            _thrownHammer.Rotate(0f, _spinSpeed * Time.deltaTime, 0f, Space.World);

            _secondPhaseParts.SetActive(_boss.Phase >= 2);
            _thirdPhaseParts.SetActive(_boss.Phase >= 3);
        }
    }
}
