using System;
using UnityEngine;

namespace SoldierGame.Upgrades
{
    /// <summary>
    /// Owns the player's coin balance and persists it. Emits an event on change so UI
    /// updates automatically.
    /// </summary>
    public class CurrencyManager : MonoBehaviour
    {
        public static CurrencyManager Instance { get; private set; }

        public int Coins { get; private set; }
        public event Action<int> OnCoinsChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Coins = SaveManager.GetCoins();
        }

        public void Add(int amount)
        {
            if (amount <= 0) return;
            Coins += amount;
            SaveManager.SetCoins(Coins);
            OnCoinsChanged?.Invoke(Coins);
        }

        public bool CanAfford(int cost) => Coins >= cost;

        public bool TrySpend(int cost)
        {
            if (cost < 0 || Coins < cost) return false;
            Coins -= cost;
            SaveManager.SetCoins(Coins);
            OnCoinsChanged?.Invoke(Coins);
            return true;
        }

        /// <summary>Re-broadcasts the current balance (used to refresh UI on open).</summary>
        public void Refresh() => OnCoinsChanged?.Invoke(Coins);
    }
}
