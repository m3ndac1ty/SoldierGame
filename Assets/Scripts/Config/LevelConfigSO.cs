using System.Collections.Generic;
using UnityEngine;
using SoldierGame.Gates;
using SoldierGame.Levels;

namespace SoldierGame.Config
{
    /// <summary>
    /// Inspector-authorable level definition. The prototype ships levels in code via
    /// <see cref="LevelLibrary"/>, but this ScriptableObject lets designers build new
    /// levels as assets (Create ▸ SoldierGame ▸ Level Config) and convert them to the
    /// runtime <see cref="LevelData"/> the LevelManager consumes.
    /// </summary>
    [CreateAssetMenu(menuName = "SoldierGame/Level Config", fileName = "LevelConfig")]
    public class LevelConfigSO : ScriptableObject
    {
        [System.Serializable]
        public struct GateEntry
        {
            public float z;
            public GateType type;
            public float value;
            public float laneX;
            public float width;
        }

        [System.Serializable]
        public struct BarrelEntry
        {
            public float z;
            public float laneX;
            public float health;
            public int rewardSoldiers;
        }

        [System.Serializable]
        public struct EnemyEntry
        {
            public float z;
            public float laneX;
            public float health;
            public int contactDamage;
        }

        public string levelName = "Level";
        public float roadWidth = 9f;
        public float length = 90f;
        public float bossHealth = 600f;
        public int bossAttackDamage = 4;
        public float bossAttackInterval = 1.6f;
        public int coinsPerSoldier = 2;

        public List<GateEntry> gates = new List<GateEntry>();
        public List<BarrelEntry> barrels = new List<BarrelEntry>();
        public List<EnemyEntry> enemies = new List<EnemyEntry>();

        /// <summary>Builds a runtime <see cref="LevelData"/> from the authored asset.</summary>
        public LevelData ToLevelData()
        {
            var data = new LevelData
            {
                name = levelName,
                roadWidth = roadWidth,
                length = length,
                bossHealth = bossHealth,
                bossAttackDamage = bossAttackDamage,
                bossAttackInterval = bossAttackInterval,
                coinsPerSoldier = coinsPerSoldier,
            };

            // Group gate entries that share a Z into rows.
            var rows = new Dictionary<float, GateRow>();
            foreach (var g in gates)
            {
                if (!rows.TryGetValue(g.z, out var row))
                {
                    row = new GateRow(g.z);
                    rows[g.z] = row;
                    data.gateRows.Add(row);
                }
                row.choices.Add(new GateChoice(g.type, g.value, g.laneX,
                    g.width <= 0f ? 2.6f : g.width));
            }

            foreach (var b in barrels)
                data.barrels.Add(new BarrelSpawn(b.z, b.laneX, b.health, b.rewardSoldiers));

            foreach (var e in enemies)
                data.enemies.Add(new EnemySpawn(e.z, e.laneX, e.health,
                    e.contactDamage <= 0 ? 5 : e.contactDamage));

            return data;
        }
    }
}
