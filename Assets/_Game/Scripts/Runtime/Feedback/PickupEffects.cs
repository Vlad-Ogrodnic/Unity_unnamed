using Game.Items;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>A small pop when the pickup next to it is taken.</summary>
    public sealed class PickupEffects : MonoBehaviour
    {
        [SerializeField] private EffectBank _bank;
        [SerializeField] private Pickup _pickup;
        [SerializeField] private Color _color = Color.white;

        private void OnEnable() => _pickup.Taken += OnTaken;

        private void OnDisable() => _pickup.Taken -= OnTaken;

        private void OnTaken() => _bank.Play(EffectId.PickupTaken, transform.position, Vector3.up, _color);
    }
}
