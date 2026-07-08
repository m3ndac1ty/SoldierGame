using System.Collections.Generic;
using UnityEngine;
using SoldierGame.Core;
using SoldierGame.Combat;

namespace SoldierGame.Squad
{
    /// <summary>
    /// Fires bullets forward on a fixed cadence from the squad's soldiers. Bullets
    /// are pooled. To keep performance sane for huge squads, only a capped number of
    /// muzzles fire per volley (front rows), while damage still scales with count.
    /// </summary>
    public class AutoShooter : MonoBehaviour
    {
        [Header("Tuning (driven by upgrades at runtime)")]
        public float fireRate = 6f;          // volleys per second
        public float damagePerBullet = 5f;
        public float bulletSpeed = 40f;
        public float bulletRange = 60f;
        public int maxBulletsPerVolley = 12;

        private SquadController _squad;
        private ObjectPool<Bullet> _pool;
        private float _cooldown;
        private readonly List<Vector3> _muzzles = new List<Vector3>();

        public void Init(SquadController squad)
        {
            _squad = squad;
            // Build the pool once; subsequent runs reuse it.
            if (_pool != null) return;
            var poolParent = new GameObject("BulletPool").transform;
            _pool = new ObjectPool<Bullet>(Bullet.Build, prewarm: 32, parent: poolParent);
        }

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
            if (_squad == null || _squad.Count <= 0) return;

            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f) return;

            _cooldown = 1f / Mathf.Max(0.01f, fireRate);
            FireVolley();
        }

        private void FireVolley()
        {
            _squad.GetFrontMuzzles(maxBulletsPerVolley, _muzzles);
            if (_muzzles.Count == 0) return;

            foreach (var origin in _muzzles)
            {
                var bullet = _pool.Get();
                bullet.Fire(origin, bulletSpeed, damagePerBullet, bulletRange, ReturnBullet);
            }

            AudioManager.Instance?.PlayShoot();
        }

        private void ReturnBullet(Bullet b) => _pool.Release(b);
    }
}
