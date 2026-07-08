using System.Collections.Generic;
using SoldierGame.Gates;

namespace SoldierGame.Levels
{
    /// <summary>
    /// Provides hand-authored levels. Level 1 is tuned to teach the whole game in its
    /// first stretch: an immediate three-gate choice, shootable barrels, an enemy
    /// group, a second gate choice, then the boss. New levels are just new entries.
    /// </summary>
    public static class LevelLibrary
    {
        public static int Count => 2;

        public static LevelData Get(int index)
        {
            switch (index)
            {
                case 0:  return BuildLevel1();
                case 1:  return BuildLevel2();
                default: return BuildLevel1();
            }
        }

        private static LevelData BuildLevel1()
        {
            var data = new LevelData
            {
                name = "Level 1",
                roadWidth = 9f,
                length = 88f,
                bossHealth = 550f,
                bossAttackDamage = 4,
                bossAttackInterval = 1.6f,
                coinsPerSoldier = 2,
            };

            // First choice, right away — teaches "pick the good number".
            data.gateRows.Add(new GateRow(16f,
                new GateChoice(GateType.Add, 15f, -3f),
                new GateChoice(GateType.Multiply, 2f, 0f),
                new GateChoice(GateType.Subtract, 34f, 3f)));

            // Shoot a numbered barrel that pays out reinforcements.
            data.barrels.Add(new BarrelSpawn(30f, -2.5f, 76f, rewardSoldiers: 15));
            data.barrels.Add(new BarrelSpawn(30f, 2.5f, 40f, rewardSoldiers: 0));

            // Enemy group blocking the path.
            data.enemies.Add(new EnemySpawn(44f, -2.5f, 45f));
            data.enemies.Add(new EnemySpawn(44f, 0f, 60f));
            data.enemies.Add(new EnemySpawn(44f, 2.5f, 45f));

            // Second choice — a trap divide vs a solid add.
            data.gateRows.Add(new GateRow(58f,
                new GateChoice(GateType.Divide, 2f, -3f),
                new GateChoice(GateType.Subtract, 10f, 0f),
                new GateChoice(GateType.Add, 40f, 3f)));

            // One more barrel before the boss.
            data.barrels.Add(new BarrelSpawn(70f, 0f, 90f, rewardSoldiers: 20));

            return data;
        }

        private static LevelData BuildLevel2()
        {
            var data = new LevelData
            {
                name = "Level 2",
                roadWidth = 9f,
                length = 104f,
                bossHealth = 900f,
                bossAttackDamage = 6,
                bossAttackInterval = 1.4f,
                coinsPerSoldier = 2,
            };

            data.gateRows.Add(new GateRow(16f,
                new GateChoice(GateType.Multiply, 3f, -3f),
                new GateChoice(GateType.Subtract, 20f, 0f),
                new GateChoice(GateType.Add, 25f, 3f)));

            data.barrels.Add(new BarrelSpawn(30f, 0f, 120f, rewardSoldiers: 25));

            data.enemies.Add(new EnemySpawn(42f, -3f, 60f));
            data.enemies.Add(new EnemySpawn(42f, -1f, 60f));
            data.enemies.Add(new EnemySpawn(42f, 1f, 60f));
            data.enemies.Add(new EnemySpawn(42f, 3f, 60f));

            data.gateRows.Add(new GateRow(56f,
                new GateChoice(GateType.Add, 30f, -3f),
                new GateChoice(GateType.Multiply, 2f, 0f),
                new GateChoice(GateType.Divide, 3f, 3f)));

            data.barrels.Add(new BarrelSpawn(68f, -2.5f, 80f, rewardSoldiers: 15));
            data.barrels.Add(new BarrelSpawn(68f, 2.5f, 80f, rewardSoldiers: 15));

            data.gateRows.Add(new GateRow(82f,
                new GateChoice(GateType.Subtract, 15f, -3f),
                new GateChoice(GateType.Add, 50f, 0f),
                new GateChoice(GateType.Subtract, 15f, 3f)));

            return data;
        }
    }
}
