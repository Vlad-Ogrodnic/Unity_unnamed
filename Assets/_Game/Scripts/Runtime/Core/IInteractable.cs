using UnityEngine;

namespace Game.Core
{
    /// <summary>Objects the player uses with the Interact key (choice room items, Forge).</summary>
    public interface IInteractable
    {
        /// <summary>
        /// Only the action, e.g. "Climb". The prompt UI adds the current Interact key itself, because
        /// the player can rebind it.
        /// </summary>
        string Prompt { get; }

        /// <summary>World position the prompt is shown at (above the object).</summary>
        Vector3 PromptPosition { get; }

        bool CanInteract(PlayerContext player);

        void Interact(PlayerContext player);
    }
}
