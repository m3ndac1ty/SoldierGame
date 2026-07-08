namespace SoldierGame.Core
{
    /// <summary>
    /// High-level state of the current play session.
    /// Systems subscribe to <see cref="GameManager.OnStateChanged"/> to react.
    /// </summary>
    public enum GameState
    {
        Ready,   // Start screen, waiting for the player to tap Play.
        Playing, // Squad is running the level.
        Win,     // Boss defeated.
        Lose     // Squad wiped out.
    }
}
