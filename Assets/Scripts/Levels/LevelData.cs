using System;
using System.Collections.Generic;
using SoldierGame.Gates;

namespace SoldierGame.Levels
{
    /// <summary>One selectable gate within a row (a lane choice).</summary>
    [Serializable]
    public class GateChoice
    {
        public GateType type;
        public float value;
        public float laneX;   // horizontal position on the road
        public float width = 2.6f;

        public GateChoice(GateType type, float value, float laneX, float width = 2.6f)
        {
            this.type = type;
            this.value = value;
            this.laneX = laneX;
            this.width = width;
        }
    }

    /// <summary>A row of gates the squad meets at a given distance.</summary>
    [Serializable]
    public class GateRow
    {
        public float z;
        public List<GateChoice> choices = new List<GateChoice>();

        public GateRow(float z, params GateChoice[] choices)
        {
            this.z = z;
            this.choices.AddRange(choices);
        }
    }

    [Serializable]
    public class BarrelSpawn
    {
        public float z;
        public float laneX;
        public float health;
        public int rewardSoldiers;

        public BarrelSpawn(float z, float laneX, float health, int rewardSoldiers = 0)
        {
            this.z = z; this.laneX = laneX; this.health = health; this.rewardSoldiers = rewardSoldiers;
        }
    }

    [Serializable]
    public class EnemySpawn
    {
        public float z;
        public float laneX;
        public float health;
        public int contactDamage;

        public EnemySpawn(float z, float laneX, float health, int contactDamage = 5)
        {
            this.z = z; this.laneX = laneX; this.health = health; this.contactDamage = contactDamage;
        }
    }

    /// <summary>
    /// Pure data describing a level. Authored in code (see <see cref="LevelLibrary"/>)
    /// for the prototype, but the shape maps 1:1 onto a future ScriptableObject so
    /// designers can build levels without touching gameplay code.
    /// </summary>
    [Serializable]
    public class LevelData
    {
        public string name = "Level";
        public float roadWidth = 9f;      // total drivable width
        public float length = 90f;        // Z where the boss sits
        public float bossHealth = 600f;
        public int bossAttackDamage = 4;
        public float bossAttackInterval = 1.6f;
        public int coinsPerSoldier = 2;

        public List<GateRow> gateRows = new List<GateRow>();
        public List<BarrelSpawn> barrels = new List<BarrelSpawn>();
        public List<EnemySpawn> enemies = new List<EnemySpawn>();
    }
}
