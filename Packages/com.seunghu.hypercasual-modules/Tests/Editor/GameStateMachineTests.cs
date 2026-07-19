using System.Collections.Generic;
using HyperCasualModules.Core.GameState;
using NUnit.Framework;

namespace HyperCasualModules.Tests.Core
{
    public sealed class GameStateMachineTests
    {
        [Test]
        public void ChangeState_UpdatesCurrentStateAndPublishesTransition()
        {
            var transitions = new List<GameStateTransition>();
            var machine = new GameStateMachine(GameState.Boot);
            machine.StateChanged += transitions.Add;

            var changed = machine.ChangeState(GameState.Playing);

            Assert.That(changed, Is.True);
            Assert.That(machine.Current, Is.EqualTo(GameState.Playing));
            Assert.That(transitions, Has.Count.EqualTo(1));
            Assert.That(transitions[0].Previous, Is.EqualTo(GameState.Boot));
            Assert.That(transitions[0].Current, Is.EqualTo(GameState.Playing));
        }

        [Test]
        public void ChangeState_ToCurrentState_DoesNothing()
        {
            var notificationCount = 0;
            var machine = new GameStateMachine(GameState.Lobby);
            machine.StateChanged += _ => notificationCount++;

            var changed = machine.ChangeState(GameState.Lobby);

            Assert.That(changed, Is.False);
            Assert.That(notificationCount, Is.Zero);
        }
    }
}
