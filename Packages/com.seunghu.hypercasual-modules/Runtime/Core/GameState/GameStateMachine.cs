using System;

namespace HyperCasualModules.Core.GameState
{
    public enum GameState
    {
        Boot,
        Lobby,
        Playing,
        Paused,
        Result
    }

    public readonly struct GameStateTransition
    {
        public GameStateTransition(GameState previous, GameState current)
        {
            Previous = previous;
            Current = current;
        }

        public GameState Previous { get; }
        public GameState Current { get; }
    }

    public sealed class GameStateMachine
    {
        public GameStateMachine(GameState initialState)
        {
            Current = initialState;
        }

        public event Action<GameStateTransition> StateChanged;

        public GameState Current { get; private set; }

        public bool ChangeState(GameState next)
        {
            if (Current == next)
            {
                return false;
            }

            var transition = new GameStateTransition(Current, next);
            Current = next;
            StateChanged?.Invoke(transition);
            return true;
        }
    }
}
