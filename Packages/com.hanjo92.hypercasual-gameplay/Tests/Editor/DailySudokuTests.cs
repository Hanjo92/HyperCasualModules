using System;
using HyperCasualModules.Gameplay.DailyLogic;
using HyperCasualModules.Gameplay.DailyLogic.Sudoku;
using NUnit.Framework;

namespace HyperCasualModules.Gameplay.Tests
{
    public sealed class DailySudokuTests
    {
        [Test]
        public void DailySeed_IsStableForSameDateAndPuzzleId()
        {
            var date = new DateTime(2026, 7, 19, 0, 0, 0, DateTimeKind.Utc);

            var first = DailySeed.Create(date, "sudoku");
            var second = DailySeed.Create(date, "sudoku");
            var nextDay = DailySeed.Create(date.AddDays(1), "sudoku");

            Assert.That(second, Is.EqualTo(first));
            Assert.That(nextDay, Is.Not.EqualTo(first));
        }

        [Test]
        public void Generate_WithSameSeed_ReturnsSamePuzzle()
        {
            var generator = new SudokuGenerator();

            var first = generator.Generate(12345, 40);
            var second = generator.Generate(12345, 40);

            Assert.That(second.GetCells(), Is.EqualTo(first.GetCells()));
        }

        [Test]
        public void Generate_CreatesUniquelySolvablePuzzleAtRequestedClueFloor()
        {
            var puzzle = new SudokuGenerator().Generate(98765, 40);

            var solutionCount = SudokuSolver.CountSolutions(puzzle.GetCells(), 2);
            var solved = SudokuSolver.TrySolve(puzzle.GetCells(), out var solution);

            Assert.That(puzzle.ClueCount, Is.GreaterThanOrEqualTo(40));
            Assert.That(solutionCount, Is.EqualTo(1));
            Assert.That(solved, Is.True);
            Assert.That(puzzle.IsSolution(solution), Is.True);
        }
    }
}
