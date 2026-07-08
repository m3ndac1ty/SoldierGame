using System;
using UnityEngine;

namespace SoldierGame.Core
{
    /// <summary>
    /// Central hub for game flow. Owns the <see cref="GameState"/> and broadcasts
    /// transitions so gameplay systems and UI can react without referencing each other.
    /// Deliberately lightweight: it does not own gameplay logic, only orchestration.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private GameState _state = GameState.Ready;
        public GameState State => _state;

        /// <summary>Fired every time the state changes. Argument is the new state.</summary>
        public event Action<GameState> OnStateChanged;

        /// <summary>Fired when a level is (re)started, before content spawns.</summary>
        public event Action OnLevelStart;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void SetState(GameState next)
        {
            if (_state == next) return;
            _state = next;
            OnStateChanged?.Invoke(_state);
        }

        /// <summary>Begin (or restart) the currently loaded level.</summary>
        public void StartLevel()
        {
            OnLevelStart?.Invoke();
            SetState(GameState.Playing);
        }

        public void Win()
        {
            if (_state != GameState.Playing) return;
            SetState(GameState.Win);
        }

        public void Lose()
        {
            if (_state != GameState.Playing) return;
            SetState(GameState.Lose);
        }

        public bool IsPlaying => _state == GameState.Playing;
    }
}
