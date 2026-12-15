namespace Birch.Game.Tests
{
    using NUnit.Framework;

    [TestFixture]
    public class GameStateMachineTests
    {
        [Test]
        public void StartsInMenuAndStartsToPlaying()
        {
            var machine = new GameStateMachine();
            Assert.AreEqual(GameState.Menu, machine.State);

            machine.Start();
            Assert.AreEqual(GameState.Playing, machine.State);
        }

        [Test]
        public void PauseAndResumeToggleTheLiveRun()
        {
            var machine = new GameStateMachine();
            machine.Start();

            machine.Pause();
            Assert.AreEqual(GameState.Paused, machine.State);

            machine.Resume();
            Assert.AreEqual(GameState.Playing, machine.State);
        }

        [Test]
        public void EndingsOnlyFireFromPlaying()
        {
            var machine = new GameStateMachine();
            machine.Win();
            machine.Lost();
            Assert.AreEqual(GameState.Menu, machine.State, "menu must ignore endings");

            machine.Start();
            machine.Win();
            Assert.AreEqual(GameState.Won, machine.State);

            machine.Lost();
            Assert.AreEqual(GameState.Won, machine.State, "an ended run must not lose");
        }

        [Test]
        public void RestartReturnsToPlayingFromEndingsOnly()
        {
            var machine = new GameStateMachine();
            machine.Restart();
            Assert.AreEqual(GameState.Menu, machine.State, "menu has nothing to restart");

            machine.Start();
            machine.Lost();
            machine.Restart();
            Assert.AreEqual(GameState.Playing, machine.State);

            machine.Restart();
            Assert.AreEqual(GameState.Playing, machine.State, "a live run must not restart");
        }

        [Test]
        public void StateChangedReportsPreviousAndNewState()
        {
            var machine = new GameStateMachine();
            GameState previous = GameState.Menu;
            GameState current = GameState.Menu;
            machine.StateChanged += (oldState, newState) =>
            {
                previous = oldState;
                current = newState;
            };

            machine.Start();
            Assert.AreEqual(GameState.Menu, previous);
            Assert.AreEqual(GameState.Playing, current);
        }
    }
}