using System;
using System.Collections.Generic;
using UnityEngine;

namespace SoldierGame.Upgrades
{
    /// <summary>
    /// Defines the upgrade tracks and turns saved upgrade levels into effective
    /// gameplay stats. Values are data-driven via <see cref="Def"/> entries so
    /// balancing means editing numbers in one place (or, later, a ScriptableObject).
    /// </summary>
    public class UpgradeManager : MonoBehaviour
    {
        public static UpgradeManager Instance { get; private set; }

        /// <summary>Definition of a single upgrade track.</summary>
        private struct Def
        {
            public string DisplayName;
            public float BaseValue;
            public float PerLevel;
            public int BaseCost;
            public float CostGrowth;
            public int MaxLevel;
            public string Unit;
        }

        private readonly Dictionary<UpgradeType, Def> _defs = new Dictionary<UpgradeType, Def>
        {
            { UpgradeType.FireRate,        new Def { DisplayName = "Fire Rate",  BaseValue = 6f, PerLevel = 0.7f, BaseCost = 40, CostGrowth = 1.5f, MaxLevel = 8, Unit = "/s" } },
            { UpgradeType.BulletDamage,    new Def { DisplayName = "Damage",     BaseValue = 5f, PerLevel = 2f,   BaseCost = 50, CostGrowth = 1.5f, MaxLevel = 8, Unit = "" } },
            { UpgradeType.StartingSoldiers,new Def { DisplayName = "Start Squad",BaseValue = 5f, PerLevel = 2f,   BaseCost = 60, CostGrowth = 1.6f, MaxLevel = 8, Unit = "" } },
            { UpgradeType.MoveSpeed,       new Def { DisplayName = "Move Speed", BaseValue = 8f, PerLevel = 0.6f, BaseCost = 40, CostGrowth = 1.5f, MaxLevel = 6, Unit = "" } },
        };

        /// <summary>Fired after any purchase so UI can refresh.</summary>
        public event Action OnUpgradesChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public string GetDisplayName(UpgradeType type) => _defs[type].DisplayName;
        public string GetUnit(UpgradeType type) => _defs[type].Unit;
        public int GetLevel(UpgradeType type) => SaveManager.GetUpgradeLevel(type);
        public int GetMaxLevel(UpgradeType type) => _defs[type].MaxLevel;
        public bool IsMaxed(UpgradeType type) => GetLevel(type) >= _defs[type].MaxLevel;

        /// <summary>Effective stat value for the currently-saved level.</summary>
        public float GetValue(UpgradeType type)
        {
            var d = _defs[type];
            return d.BaseValue + d.PerLevel * GetLevel(type);
        }

        /// <summary>Coin cost of the next level, or -1 if maxed.</summary>
        public int GetNextCost(UpgradeType type)
        {
            if (IsMaxed(type)) return -1;
            var d = _defs[type];
            return Mathf.RoundToInt(d.BaseCost * Mathf.Pow(d.CostGrowth, GetLevel(type)));
        }

        /// <summary>Attempts to buy the next level, spending coins. Returns success.</summary>
        public bool TryPurchase(UpgradeType type)
        {
            if (IsMaxed(type)) return false;
            int cost = GetNextCost(type);
            if (CurrencyManager.Instance == null || !CurrencyManager.Instance.TrySpend(cost))
                return false;

            SaveManager.SetUpgradeLevel(type, GetLevel(type) + 1);
            OnUpgradesChanged?.Invoke();
            return true;
        }

        // Convenience accessors used when configuring a run.
        public float FireRate         => GetValue(UpgradeType.FireRate);
        public float BulletDamage     => GetValue(UpgradeType.BulletDamage);
        public int   StartingSoldiers => Mathf.RoundToInt(GetValue(UpgradeType.StartingSoldiers));
        public float MoveSpeed        => GetValue(UpgradeType.MoveSpeed);
    }
}
