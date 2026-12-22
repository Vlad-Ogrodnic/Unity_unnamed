using System;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace Game.Feedback
{
    /// <summary>
    /// Shows what is requested through the <see cref="EffectBank"/>. One per scene, with one particle system per
    /// effect shared by everyone, so a burst allocates nothing and outlives the object that caused it.
    /// Runs in game time: bursts hold still during hit stop and pause.
    /// </summary>
    public sealed class EffectPlayer : MonoBehaviour
    {
        [SerializeField] private EffectBank _bank;

        // Both indexed by EffectId; null where the bank has no such effect.
        private EffectBank.Effect[] _effects;
        private ParticleSystem[] _systems;

        private void Awake()
        {
            int count = Enum.GetValues(typeof(EffectId)).Length;
            _effects = new EffectBank.Effect[count];
            _systems = new ParticleSystem[count];
            foreach (EffectBank.Effect effect in _bank.Effects)
            {
                int index = (int)effect.Id;
                if (_systems[index] != null)
                    continue;
                _effects[index] = effect;
                _systems[index] = CreateSystem(effect);
            }
        }

        private void OnEnable() => _bank.Requested += Play;

        private void OnDisable() => _bank.Requested -= Play;

        private void Play(EffectId id, Vector3 position, Vector3 direction, Color color)
        {
            EffectBank.Effect effect = _effects[(int)id];
            if (effect == null)
                return;

            ParticleSystem system = _systems[(int)id];
            Vector3 origin = position + Vector3.up * effect.Height;
            Vector3 velocity = direction * effect.DirectedSpeed;
            var piece = new ParticleSystem.EmitParams { startColor = Color.Lerp(color, Color.white, effect.Lighten) };
            for (int i = 0; i < effect.Count; i++)
            {
                piece.position = origin + Random.insideUnitSphere * effect.Radius;
                piece.velocity = velocity + Random.insideUnitSphere * effect.ScatterSpeed;
                piece.startSize = Random.Range(effect.Size.x, effect.Size.y);
                piece.startLifetime = Random.Range(effect.Lifetime.x, effect.Lifetime.y);
                piece.rotation3D = new Vector3(Random.Range(0f, 360f), Random.Range(0f, 360f), Random.Range(0f, 360f));
                piece.angularVelocity3D = Random.insideUnitSphere * effect.Spin;
                system.Emit(piece, 1);
            }
        }

        private ParticleSystem CreateSystem(EffectBank.Effect effect)
        {
            // Inactive while it is set up, so it doesn't start with the default settings.
            var holder = new GameObject(effect.Id.ToString());
            holder.SetActive(false);
            holder.transform.SetParent(transform, false);
            ParticleSystem system = holder.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            main.startRotation3D = true;
            main.gravityModifier = effect.Gravity;
            main.maxParticles = effect.MaxPieces;

            // Nothing on its own: pieces only come from Play.
            ParticleSystem.EmissionModule emission = system.emission;
            emission.enabled = false;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.enabled = false;

            ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, _bank.SizeOverLife);

            var pieces = holder.GetComponent<ParticleSystemRenderer>();
            pieces.renderMode = ParticleSystemRenderMode.Mesh;
            pieces.alignment = ParticleSystemRenderSpace.World;
            pieces.mesh = effect.Mesh;
            pieces.sharedMaterial = effect.Material;
            // Bursts are tiny, and without instancing the build needs no extra shader variants.
            pieces.enableGPUInstancing = false;
            pieces.shadowCastingMode = ShadowCastingMode.Off;
            pieces.receiveShadows = false;

            holder.SetActive(true);
            return system;
        }
    }
}
