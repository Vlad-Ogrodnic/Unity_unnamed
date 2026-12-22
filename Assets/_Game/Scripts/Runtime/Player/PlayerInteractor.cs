using System;
using Game.Core;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Finds the nearest usable <see cref="IInteractable"/> in range (on the Interactable layer)
    /// and uses it when F is pressed. The prompt UI listens to <see cref="CurrentChanged"/>.
    /// </summary>
    public sealed class PlayerInteractor : MonoBehaviour
    {
        private static readonly Collider[] Buffer = new Collider[8];

        [SerializeField] private PlayerConfig _config;
        [SerializeField] private PlayerInputReader _input;

        private PlayerContext _context;
        private int _mask;

        public IInteractable Current { get; private set; }

        public event Action<IInteractable> CurrentChanged;

        private void Awake()
        {
            _context = new PlayerContext(gameObject);
            _mask = LayerMask.GetMask("Interactable");
        }

        private void OnEnable() => _input.InteractPressed += OnInteractPressed;

        private void OnDisable()
        {
            _input.InteractPressed -= OnInteractPressed;
            SetCurrent(null);
        }

        private void Update()
        {
            IInteractable best = null;
            float bestDistance = float.MaxValue;
            int count = Physics.OverlapSphereNonAlloc(transform.position, _config.InteractRange, Buffer, _mask, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                IInteractable candidate = Buffer[i].GetComponentInParent<IInteractable>();
                if (candidate == null || !candidate.CanInteract(_context))
                    continue;
                float d = (Buffer[i].transform.position - transform.position).sqrMagnitude;
                if (d < bestDistance)
                {
                    bestDistance = d;
                    best = candidate;
                }
            }
            SetCurrent(best);
        }

        private void OnInteractPressed()
        {
            if (Current != null && !GameTime.BlocksInput && Current.CanInteract(_context))
                Current.Interact(_context);
        }

        private void SetCurrent(IInteractable interactable)
        {
            if (ReferenceEquals(Current, interactable))
                return;
            Current = interactable;
            CurrentChanged?.Invoke(interactable);
        }
    }
}
