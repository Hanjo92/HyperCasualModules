using System.Collections.Generic;
using System.Linq;
using HyperCasualModules.Gameplay.SortPuzzle;
using NUnit.Framework;

namespace HyperCasualModules.Gameplay.Tests
{
    public sealed class BallSortPuzzleGeneratorTests
    {
        [Test]
        public void Generate_PreservesColorCountsAndIncludesEmptyTubes()
        {
            var puzzle = new BallSortPuzzleGenerator().Generate(
                colorCount: 4,
                tubeCapacity: 4,
                emptyTubeCount: 2,
                reverseMoves: 20,
                seed: 123);

            Assert.That(puzzle.InitialTubes.Count, Is.EqualTo(6));
            for (var color = 1; color <= 4; color++)
            {
                var count = puzzle.InitialTubes.Sum(tube => tube.Count(value => value == color));
                Assert.That(count, Is.EqualTo(4));
            }
        }

        [Test]
        public void Generate_ProvidesMoveSequenceThatSolvesPuzzle()
        {
            var puzzle = new BallSortPuzzleGenerator().Generate(4, 4, 2, 20, 999);
            var game = puzzle.CreateGame();

            foreach (var move in puzzle.Solution)
            {
                Assert.That(game.TryMove(move.FromTube, move.ToTube, out _), Is.True,
                    $"Invalid generated solution move {move.FromTube}->{move.ToTube}");
            }

            Assert.That(game.IsSolved, Is.True);
        }

        [Test]
        public void Generate_WithSameSeed_ReturnsSameInitialTubes()
        {
            var generator = new BallSortPuzzleGenerator();

            var first = generator.Generate(3, 4, 2, 15, 77);
            var second = generator.Generate(3, 4, 2, 15, 77);

            Assert.That(ToSignature(second.InitialTubes), Is.EqualTo(ToSignature(first.InitialTubes)));
        }

        private static string ToSignature(IReadOnlyList<IReadOnlyList<int>> tubes)
        {
            return string.Join("|", tubes.Select(tube => string.Join(",", tube)));
        }
    }
}
