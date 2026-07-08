using UnityEngine;
using SoldierGame.Core;
using SoldierGame.Combat;
using SoldierGame.Squad;
using SoldierGame.UI;

namespace SoldierGame.Enemies
{
    /// <summary>
    /// A numbered destructible obstacle. Bullets whittle its number down; at zero it
    /// explodes. It can optionally reward soldiers (a barrel "full of reinforcements")
    /// and damages the squad if they ram it while it is still standing.
    /// </summary>
    [RequireComponent(typeof(Damageable))]
    public class Barrel : MonoBehaviour
    {
        private Damageable _damageable;
        private WorldLabel _label;
        private SquadController _squad;
        private int _rewardSoldiers;
        private int _ramDamage;

        public static Barrel Build(Transform parent, float health, SquadController squad,
            int rewardSoldiers = 0, int ramDamage = 3)
        {
            var root = new GameObject("Barrel");
            if (parent != null) root.transform.SetParent(parent, false);

            var visual = PrimitiveFactory.Create(PrimitiveType.Cylinder, "Visual", ColorPalette.Barrel, root.transform);
            visual.transform.localScale = new Vector3(1.1f, 0.9f, 1.1f);
            visual.transform.localPosition = new Vector3(0f, 0.9f, 0f);

            var box = root.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0f, 0.9f, 0f);
            box.size = new Vector3(1.4f, 1.8f, 1.4f);

            var barrel = root.AddComponent<Barrel>();
            barrel._squad = squad;
            barrel._rewardSoldiers = rewardSoldiers;
            barrel._ramDamage = ramDamage;

            barrel._damageable = root.GetComponent<Damageable>();
            barrel._damageable.Init(health);
            barrel._damageable.OnHealthChanged += barrel.HandleHealthChanged;
            barrel._damageable.OnDied += barrel.HandleDied;

            barrel._label = WorldLabel.Create(root.transform, 0.32f);
            barrel._label.transform.localPosition = new Vector3(0f, 2.1f, 0f);
            barrel._label.SetText(Mathf.CeilToInt(health).ToString());

            return barrel;
        }

        private void HandleHealthChanged(float health, float max)
        {
            _label.SetText(Mathf.CeilToInt(health).ToString());
        }

        private void HandleDied()
        {
            EffectsManager.Instance?.SpawnExplosion(transform.position + Vector3.up * 0.9f, 2.2f, 0.3f);

            if (_rewardSoldiers > 0 && _squad != null)
            {
                _squad.AddSoldiers(_rewardSoldiers);
                EffectsManager.Instance?.SpawnFloatingText("+" + _rewardSoldiers,
                    transform.position + Vector3.up * 1.5f, ColorPalette.GateGood, 1.0f);
            }

            Destroy(gameObject);
        }

        private void OnTriggerEnter(Collider other)
        {
            // Ramming an intact barrel costs soldiers.
            if (!_damageable.IsAlive) return;
            var squad = other.GetComponentInParent<SquadController>();
            if (squad != null)
                squad.DamageSquad(_ramDamage);
        }
    }
}
