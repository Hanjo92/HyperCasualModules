using HyperCasualModules.Gameplay.DailyLogic.Minesweeper;
using NUnit.Framework;

namespace HyperCasualModules.Gameplay.Tests
{
    public sealed class MinesweeperBoardTests
    {
        [Test]
        public void FirstReveal_IsAlwaysSafeAndPlacesConfiguredMineCount()
        {
            var board = new MinesweeperBoard(8, 8, 10, 1234);

            var result = board.Reveal(0, 0);

            Assert.That(result.HitMine, Is.False);
            Assert.That(board.GetCell(0, 0).State, Is.EqualTo(MineCellState.Revealed));
            Assert.That(board.GetCell(0, 0).IsMine, Is.False);
            Assert.That(board.PlacedMineCount, Is.EqualTo(10));
        }

        [Test]
        public void SameSeedAndFirstCell_ProducesSameMineMap()
        {
            var first = new MinesweeperBoard(8, 8, 10, 777);
            var second = new MinesweeperBoard(8, 8, 10, 777);
            first.Reveal(3, 3);
            second.Reveal(3, 3);

            Assert.That(second.GetMineMap(), Is.EqualTo(first.GetMineMap()));
        }

        [Test]
        public void RevealingMine_EndsGame()
        {
            var board = new MinesweeperBoard(8, 8, 20, 42);
            board.Reveal(0, 0);
            var mineMap = board.GetMineMap();
            var mineIndex = System.Array.FindIndex(mineMap, value => value);

            var result = board.Reveal(mineIndex % board.Width, mineIndex / board.Width);

            Assert.That(result.HitMine, Is.True);
            Assert.That(board.IsGameOver, Is.True);
        }

        [Test]
        public void ToggleFlag_PreventsRevealUntilFlagIsRemoved()
        {
            var board = new MinesweeperBoard(5, 5, 5, 12);

            board.ToggleFlag(2, 2);
            var blocked = board.Reveal(2, 2);
            board.ToggleFlag(2, 2);
            var revealed = board.Reveal(2, 2);

            Assert.That(blocked.RevealedCells, Is.Zero);
            Assert.That(revealed.RevealedCells, Is.GreaterThan(0));
        }
    }
}
