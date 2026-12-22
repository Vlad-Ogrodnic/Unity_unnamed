using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>For attacks without a collider of their own: hurts the player if they stand in a circle.</summary>
    public static class PlayerHit
    {
        private static readonly Collider[] Buffer = new Collider[4];
        private static int _playerMask;

        public static void InCircle(Vector3 centre, float radius, int damage, float knockback, GameObject source)
        {
            // Not in a static initializer: Unity doesn't allow asking for layers there.
            if (_playerMask == 0)
                _playerMask = LayerMask.GetMask("Player");
            int count = Physics.OverlapSphereNonAlloc(centre, radius, Buffer, _playerMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                IDamageable player = Buffer[i].GetComponentInParent<IDamageable>();
                if (player == null || player.Team != Team.Player)
                    continue;
                Vector3 away = PlanarMath.Direction(centre, Buffer[i].transform.position, Vector3.back);
                player.TryTakeDamage(new DamageInfo(damage, away, knockback, source));
            }
        }
    }
}
