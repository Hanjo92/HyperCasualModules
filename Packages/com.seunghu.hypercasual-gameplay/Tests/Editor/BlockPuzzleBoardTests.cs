using HyperCasualModules.Gameplay.BlockPuzzle;
using NUnit.Framework;

namespace HyperCasualModules.Gameplay.Tests
{
    public sealed class BlockPuzzleBoardTests
    {
        private static readonly BlockShape Single = new BlockShape(new GridPoint(0, 0));

        [Test]
        public void TryPlace_OnEmptyCells_OccupiesShapeCells()
        {
            var board = new BlockPuzzleBoard(5, 5);
            var shape = new BlockShape(
                new GridPoint(0, 0),
                new GridPoint(1, 0),
                new GridPoint(0, 1));

            var placed = board.TryPlace(shape, 2, 1, out _);

            Assert.That(placed, Is.True);
            Assert.That(board.IsOccupied(2, 1), Is.True);
            Assert.That(board.IsOccupied(3, 1), Is.True);
            Assert.That(board.IsOccupied(2, 2), Is.True);
        }

        [Test]
        public void TryPlace_OverOccupiedCell_ReturnsFalseWithoutChangingBoard()
        {
            var board = new BlockPuzzleBoard(3, 3);
            board.TryPlace(Single, 1, 1, out _);

            var placed = board.TryPlace(Single, 1, 1, out _);

            Assert.That(placed, Is.False);
            Assert.That(board.OccupiedCount, Is.EqualTo(1));
        }

        [Test]
        public void TryPlace_CompletingRowAndColumn_ClearsTheirUnion()
        {
            var board = new BlockPuzzleBoard(3, 3);
            board.TryPlace(Single, 1, 0, out _);
            board.TryPlace(Single, 2, 0, out _);
            board.TryPlace(Single, 0, 1, out _);
            board.TryPlace(Single, 0, 2, out _);

            board.TryPlace(Single, 0, 0, out var result);

            Assert.That(result.ClearedRows, Is.EqualTo(1));
            Assert.That(result.ClearedColumns, Is.EqualTo(1));
            Assert.That(result.ClearedCells, Is.EqualTo(5));
            Assert.That(board.OccupiedCount, Is.Zero);
        }
    }
}
