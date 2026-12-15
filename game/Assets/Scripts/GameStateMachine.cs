namespace Birch.Game
{
    using System;

    /// <summary>The global game flow states owned by the GameManager.</summary>
    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        Won,
        Lost,
    }

    /// <summary>
    /// Pure state machine for the global game flow: menu, playing, paused,
    /// won, lost. Transitions are guarded, so illegal moves are ignored and
    /// only legal ones fire StateChanged with the previous and new state.
    /// </summary>
    public class GameStateMachine
    {
        /// <summary>The current state. Starts in the menu.</summary>
        public GameState State { get; private set; } = GameState.Menu;

        /// <summary>Fires with the previous and new state after each legal transition.</summary>
        public event Action<GameState, GameState> StateChanged;

        /// <summary>A run can start from the menu or after an ending.</summary>
        public bool CanStart() => State == GameState.Menu || State == GameState.Won || State == GameState.Lost;

        /// <summary>Only a live run can be paused.</summary>
        public bool CanPause() => State == GameState.Playing;

        /// <summary>Only a paused run can resume.</summary>
        public bool CanResume() => State == GameState.Paused;

        /// <summary>An ending can be restarted into a fresh run.</summary>
        public bool CanRestart() => State == GameState.Won || State == GameState.Lost;

        /// <summary>Starts a run from the menu or after an ending.</summary>
        public void Start() => Transition(GameState.Playing, CanStart());

        /// <summary>Pauses the live run.</summary>
        public void Pause() => Transition(GameState.Paused, CanPause());

        /// <summary>Resumes the paused run.</summary>
        public void Resume() => Transition(GameState.Playing, CanResume());

        /// <summary>Ends the run in victory.</summary>
        public void Win() => Transition(GameState.Won, State == GameState.Playing);

        /// <summary>Ends the run in defeat.</summary>
        public void Lost() => Transition(GameState.Lost, State == GameState.Playing);

        /// <summary>Restarts from an ending into a fresh run.</summary>
        public void Restart() => Transition(GameState.Playing, CanRestart());

        void Transition(GameState next, bool allowed)
        {
            if (!allowed || next == State)
            {
                return;
            }

            var previous = State;
            State = next;
            StateChanged?.Invoke(previous, next);
        }
    }
}