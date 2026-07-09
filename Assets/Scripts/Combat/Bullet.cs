using System;
using UnityEngine;
using SoldierGame.Core;

namespace SoldierGame.Combat
{
    /// <summary>
    /// A pooled forward-travelling projectile. Moves in +Z, applies damage to the
    /// first <see cref="IDamageable"/> it overlaps, then despawns. Uses a kinematic
    /// trigger rigidbody so collisions are cheap (no real physics resolution).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class Bullet : MonoBehaviour
    {
        private float _speed;
        private float _damage;
        private float _maxDistance;
        private float _travelled;
        private Action<Bullet> _onDespawn;
        private Rigidbody _rb;
        private TrailRenderer _trail;

        /// <summary>Builds the runtime object (mesh, collider, rigidbody). Call once.</summary>
        public static Bullet Build()
        {
            var go = PrimitiveFactory.CreateGlow(PrimitiveType.Sphere, "Bullet", ColorPalette.Bullet, 4f);
            go.transform.localScale = Vector3.one * 0.28f;

            // Glowing tracer trail.
            var trail = go.AddComponent<TrailRenderer>();
            trail.time = 0.12f;
            trail.startWidth = 0.22f;
            trail.endWidth = 0f;
            trail.numCapVertices = 2;
            trail.material = MaterialCache.GetEmissive(ColorPalette.Bullet, 3f);
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            trail.receiveShadows = false;

            var col = go.AddComponent<SphereCollider>();
            col.isTrigger = true;
            // Radius is in local space and the bullet is scaled to 0.22, so use a
            // large local radius to get a generous ~0.45u world hit radius. This
            // stops fast bullets tunnelling through targets between physics steps.
            col.radius = 2.0f;

            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            return go.AddComponent<Bullet>();
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _trail = GetComponent<TrailRenderer>();
        }

        public void Fire(Vector3 origin, float speed, float damage, float maxDistance, Action<Bullet> onDespawn)
        {
            transform.position = origin;
            // Clear the trail so a reused bullet doesn't streak from its last spot.
            if (_trail != null) _trail.Clear();
            _speed = speed;
            _damage = damage;
            _maxDistance = maxDistance;
            _travelled = 0f;
            _onDespawn = onDespawn;
        }

        private void FixedUpdate()
        {
            float step = _speed * Time.fixedDeltaTime;
            _rb.MovePosition(transform.position + Vector3.forward * step);
            _travelled += step;
            if (_travelled >= _maxDistance)
                Despawn();
        }

        private void OnTriggerEnter(Collider other)
        {
            // Only care about things that can be hurt; ignore gates, road, squad, etc.
            var target = other.GetComponentInParent<IDamageable>();
            if (target == null || !target.IsAlive) return;

            target.TakeDamage(_damage);
            EffectsManager.Instance?.SpawnHit(transform.position);
            AudioManager.Instance?.PlayHit();
            Despawn();
        }

        private void Despawn()
        {
            var cb = _onDespawn;
            _onDespawn = null;
            cb?.Invoke(this);
        }
    }
}
