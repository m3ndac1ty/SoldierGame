using System;
using UnityEngine;
using SoldierGame.Core;
using SoldierGame.Combat;
using SoldierGame.Squad;

namespace SoldierGame.Enemies
{
    /// <summary>
    /// End-of-level boss. Sits at the finish line with a large health pool and its
    /// own health bar. Once activated it periodically attacks the (now stationary)
    /// squad, creating a race: kill the boss before it wears the squad down. Its
    /// defeat triggers the win state with a satisfying explosion and screen shake.
    /// </summary>
    [RequireComponent(typeof(Damageable))]
    public class Boss : MonoBehaviour
    {
        [SerializeField] private float _attackInterval = 1.6f;
        [SerializeField] private int _attackDamage = 4;

        private Damageable _damageable;
        private SquadController _squad;
        private bool _active;
        private float _attackTimer;

        /// <summary>Bind a health bar to this: (current, max).</summary>
        public event Action<float, float> OnHealthChanged;
        public event Action OnDefeated;

        public Damageable Damageable => _damageable;

        public static Boss Build(Transform parent, float health, SquadController squad,
            float attackInterval = 1.6f, int attackDamage = 4)
        {
            var root = new GameObject("Boss");
            if (parent != null) root.transform.SetParent(parent, false);

            var body = PrimitiveFactory.Create(PrimitiveType.Cube, "Body", ColorPalette.Boss, root.transform);
            body.transform.localScale = new Vector3(3.5f, 3.5f, 3.0f);
            body.transform.localPosition = new Vector3(0f, 1.75f, 0f);

            // Menacing "eyes" so it reads as a boss and not just a cube.
            for (int side = -1; side <= 1; side += 2)
            {
                var eye = PrimitiveFactory.CreateGlow(PrimitiveType.Sphere, "Eye", ColorPalette.GateBad, 4f, root.transform);
                eye.transform.localScale = Vector3.one * 0.6f;
                eye.transform.localPosition = new Vector3(side * 0.8f, 2.6f, -1.5f);
            }

            var box = root.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0f, 1.75f, 0f);
            box.size = new Vector3(3.5f, 3.5f, 3.0f);

            var boss = root.AddComponent<Boss>();
            boss._squad = squad;
            boss._attackInterval = attackInterval;
            boss._attackDamage = attackDamage;

            boss._damageable = root.GetComponent<Damageable>();
            boss._damageable.Init(health);
            boss._damageable.OnHealthChanged += boss.HandleHealthChanged;
            boss._damageable.OnDied += boss.HandleDied;

            return boss;
        }

        /// <summary>Called by the level when the squad arrives at the boss.</summary>
        public void Activate()
        {
            _active = true;
            _attackTimer = _attackInterval;
            // Push an initial full bar to listeners.
            OnHealthChanged?.Invoke(_damageable.Health, _damageable.MaxHealth);
        }

        private void Update()
        {
            if (!_active || !_damageable.IsAlive) return;
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;

            _attackTimer -= Time.deltaTime;
            if (_attackTimer <= 0f)
            {
                _attackTimer = _attackInterval;
                if (_squad != null && _squad.Count > 0)
                {
                    _squad.DamageSquad(_attackDamage);
                    EffectsManager.Instance?.SpawnExplosion(_squad.HeadPosition(), 1.2f, 0.15f);
                }
            }
        }

        private void HandleHealthChanged(float health, float max)
        {
            OnHealthChanged?.Invoke(health, max);
        }

        private void HandleDied()
        {
            EffectsManager.Instance?.HitStop(0.14f, 0.05f);
            EffectsManager.Instance?.SpawnExplosion(transform.position + Vector3.up * 1.75f, 5f, 0.8f);
            EffectsManager.Instance?.SpawnBurst(transform.position + Vector3.up * 1.75f, ColorPalette.Boss, 40, 3f);
            OnDefeated?.Invoke();
            GameManager.Instance?.Win();
            Destroy(gameObject, 0.1f);
        }
    }
}
