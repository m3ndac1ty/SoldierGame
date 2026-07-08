using UnityEngine;
using SoldierGame.Core;
using SoldierGame.Combat;
using SoldierGame.Squad;
using SoldierGame.UI;

namespace SoldierGame.Enemies
{
    /// <summary>
    /// A stationary hostile with a health number. Soldiers shoot it down; if the
    /// squad reaches it alive, it bites a chunk out of the squad on contact. Used to
    /// build enemy "groups" by spawning several together.
    /// </summary>
    [RequireComponent(typeof(Damageable))]
    public class Enemy : MonoBehaviour
    {
        private Damageable _damageable;
        private WorldLabel _label;
        private int _contactDamage;

        public static Enemy Build(Transform parent, float health, int contactDamage = 5)
        {
            var root = new GameObject("Enemy");
            if (parent != null) root.transform.SetParent(parent, false);

            var body = PrimitiveFactory.Create(PrimitiveType.Capsule, "Body", ColorPalette.Enemy, root.transform);
            body.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);

            var box = root.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0f, 0.9f, 0f);
            box.size = new Vector3(1.2f, 1.8f, 1.2f);

            var enemy = root.AddComponent<Enemy>();
            enemy._contactDamage = contactDamage;

            enemy._damageable = root.GetComponent<Damageable>();
            enemy._damageable.Init(health);
            enemy._damageable.OnHealthChanged += enemy.HandleHealthChanged;
            enemy._damageable.OnDied += enemy.HandleDied;

            enemy._label = WorldLabel.Create(root.transform, 0.3f);
            enemy._label.transform.localPosition = new Vector3(0f, 2.1f, 0f);
            enemy._label.SetText(Mathf.CeilToInt(health).ToString());

            return enemy;
        }

        private void HandleHealthChanged(float health, float max)
        {
            _label.SetText(Mathf.CeilToInt(health).ToString());
        }

        private void HandleDied()
        {
            EffectsManager.Instance?.SpawnExplosion(transform.position + Vector3.up * 0.9f, 1.8f, 0.25f);
            Destroy(gameObject);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_damageable.IsAlive) return;
            var squad = other.GetComponentInParent<SquadController>();
            if (squad != null)
                squad.DamageSquad(_contactDamage);
        }
    }
}
