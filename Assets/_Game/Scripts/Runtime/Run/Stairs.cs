using System;
using Game.Core;
using UnityEngine;

namespace Game.Run
{
    /// <summary>The way up to the next floor. Appears when the floor is done; used with the Interact key.</summary>
    public sealed class Stairs : MonoBehaviour, IInteractable
    {
        [SerializeField] private string _prompt = "Climb";
        [SerializeField] private Transform _promptAnchor;

        private bool _used;

        public event Action Used;

        public string Prompt => _prompt;
        public Vector3 PromptPosition => _promptAnchor != null ? _promptAnchor.position : transform.position;

        public bool CanInteract(PlayerContext player) => !_used;

        public void Interact(PlayerContext player)
        {
            _used = true;
            Used?.Invoke();
        }
    }
}
