using System;
using UnityEngine;

namespace SoldierGame.Combat
{
    /// <summary>
    /// Reusable health component. Barrel, Enemy and Boss all build on this so the
    /// damage/death bookkeeping lives in one place.
    /// </summary>
    public class Damageable : MonoBehaviour, IDamageable
    {
        [SerializeField] private float _maxHealth = 100f;
        private float _health;
        private bool _dead;

        public float MaxHealth => _maxHealth;
        public float Health => _health;
        public bool IsAlive => !_dead && _health > 0f;
        public Vector3 Position => transform.position;

        /// <summary>Fired after each hit with (currentHealth, maxHealth).</summary>
        public event Action<float, float> OnHealthChanged;

        /// <summary>Fired once when health reaches zero.</summary>
        public event Action OnDied;

        public void Init(float maxHealth)
        {
            _maxHealth = Mathf.Max(1f, maxHealth);
            _health = _maxHealth;
            _dead = false;
        }

        public float TakeDamage(float amount)
        {
            if (_dead || amount <= 0f) return 0f;

            float applied = Mathf.Min(_health, amount);
            _health -= applied;
            OnHealthChanged?.Invoke(_health, _maxHealth);

            if (_health <= 0f)
            {
                _health = 0f;
                _dead = true;
                OnDied?.Invoke();
            }
            return applied;
        }
    }
}
