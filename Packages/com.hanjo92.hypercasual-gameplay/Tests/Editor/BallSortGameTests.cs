using System.Collections.Generic;
using HyperCasualModules.Gameplay.SortPuzzle;
using NUnit.Framework;

namespace HyperCasualModules.Gameplay.Tests
{
    public sealed class BallSortGameTests
    {
        [Test]
        public void TryMove_MovesContiguousTopGroupOntoMatchingColor()
        {
            var game = Create(4,
                new[] { 2, 1, 1 },
                new[] { 1 },
                new int[0]);

            var moved = game.TryMove(0, 1, out var movedCount);

            Assert.That(moved, Is.True);
            Assert.That(movedCount, Is.EqualTo(2));
            Assert.That(game.GetTube(0), Is.EqualTo(new[] { 2 }));
            Assert.That(game.GetTube(1), Is.EqualTo(new[] { 1, 1, 1 }));
        }

        [Test]
        public void TryMove_OntoDifferentColor_ReturnsFalseWithoutMutation()
        {
            var game = Create(4, new[] { 1 }, new[] { 2 });

            var moved = game.TryMove(0, 1, out var movedCount);

            Assert.That(moved, Is.False);
            Assert.That(movedCount, Is.Zero);
            Assert.That(game.GetTube(0), Is.EqualTo(new[] { 1 }));
            Assert.That(game.GetTube(1), Is.EqualTo(new[] { 2 }));
        }

        [Test]
        public void IsSolved_WhenEveryNonEmptyTubeIsFullAndSingleColored_ReturnsTrue()
        {
            var game = Create(2, new[] { 1, 1 }, new[] { 2, 2 }, new int[0]);

            Assert.That(game.IsSolved, Is.True);
        }

        [Test]
        public void IsSolved_WithPartiallyFilledTube_ReturnsFalse()
        {
            var game = Create(3, new[] { 1, 1 }, new[] { 2, 2, 2 });

            Assert.That(game.IsSolved, Is.False);
        }

        private static BallSortGame Create(int capacity, params int[][] tubes)
        {
            var input = new List<IReadOnlyList<int>>();
            foreach (var tube in tubes)
            {
                input.Add(tube);
            }

            return new BallSortGame(capacity, input);
        }
    }
}
