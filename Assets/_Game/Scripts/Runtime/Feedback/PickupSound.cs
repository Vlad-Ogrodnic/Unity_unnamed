using Game.Items;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>Plays a sound when the pickup next to it is taken.</summary>
    public sealed class PickupSound : MonoBehaviour
    {
        [SerializeField] private SoundBank _bank;
        [SerializeField] private Pickup _pickup;
        [SerializeField] private SoundId _sound = SoundId.PickupItem;

        private void OnEnable() => _pickup.Taken += OnTaken;

        private void OnDisable() => _pickup.Taken -= OnTaken;

        private void OnTaken() => _bank.Play(_sound);
    }
}
