using System;
using Game.Combat;
using Game.Core;
using Game.Rooms;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Hold the Bomb key to aim, release to throw (GDD ch. 7, Bombe). The landing point follows the cursor
    /// up to the throw distance and stays inside the room the player is in. Pausing, opening the inventory, dying or being
    /// disabled cancels the aim without using a bomb. Must sit on the player's root, next to its collider.
    /// </summary>
    public sealed class BombThrower : MonoBehaviour
    {
        [SerializeField] private BombConfig _config;
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private PlayerAim _aim;
        [SerializeField] private PlayerInventory _inventory;

        // The last room walked into. Null in sandbox scenes without rooms: then only the distance limits the throw.
        private Room _room;

        /// <summary>The key was pressed with no bombs left (for a visual hint).</summary>
        public event Action ThrowDenied;

        public event Action BombThrown;

        /// <summary>One of the thrown bombs went off (for hit stop / shake).</summary>
        public event Action BombExploded;

        public bool IsAiming { get; private set; }
        public float ExplosionRadius => _config.ExplosionRadius;

        /// <summary>Where a bomb thrown now would land, on the floor.</summary>
        public Vector3 LandingPoint
        {
            get
            {
                Vector3 origin = transform.position;
                Vector3 point = origin + Vector3.ClampMagnitude(PlanarMath.Flatten(_aim.AimPoint - origin), _config.MaxThrowDistance);
                if (_room == null)
                    return point;

                Bounds area = _room.PlayArea;
                float margin = _config.WallMargin;
                point.x = Mathf.Clamp(point.x, area.min.x + margin, area.max.x - margin);
                point.z = Mathf.Clamp(point.z, area.min.z + margin, area.max.z - margin);
                return point;
            }
        }

        private void OnEnable()
        {
            _input.BombPressed += OnBombPressed;
            _input.BombReleased += OnBombReleased;
            _input.PausePressed += CancelAim;
            _input.InventoryPressed += CancelAim;
        }

        private void OnDisable()
        {
            _input.BombPressed -= OnBombPressed;
            _input.BombReleased -= OnBombReleased;
            _input.PausePressed -= CancelAim;
            _input.InventoryPressed -= CancelAim;
            CancelAim();
        }

        // Rooms never overlap and their triggers cover only the floor between the walls, so the last one entered is the current one.
        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Room room))
                _room = room;
        }

        private void OnBombPressed()
        {
            if (GameTime.BlocksInput)
                return;

            if (_inventory.Bombs <= 0)
            {
                ThrowDenied?.Invoke();
                return;
            }
            IsAiming = true;
        }

        private void OnBombReleased()
        {
            bool wasAiming = IsAiming;
            IsAiming = false;
            if (wasAiming && !GameTime.BlocksInput && _inventory.TryConsumeBomb())
                Throw(LandingPoint);
        }

        private void CancelAim() => IsAiming = false;

        private void Throw(Vector3 landingPoint)
        {
            // Child of the room, so a bomb still in the air disappears together with the floor.
            Transform parent = _room != null ? _room.transform : null;
            Bomb bomb = Instantiate(_config.BombPrefab, transform.position, Quaternion.identity, parent);
            bomb.Exploded += OnBombExploded;
            bomb.Launch(transform.position, landingPoint, _config, gameObject);
            BombThrown?.Invoke();
        }

        private void OnBombExploded() => BombExploded?.Invoke();
    }
}
