using System.Linq;
using HyperCasualModules.Gameplay.BlockPuzzle;
using NUnit.Framework;

namespace HyperCasualModules.Gameplay.Tests
{
    public sealed class BlockOfferGeneratorTests
    {
        [Test]
        public void Generate_ReturnsRequestedNumberOfPlaceableShapes()
        {
            var board = new BlockPuzzleBoard(5, 5);
            var generator = new BlockOfferGenerator(BlockShapeCatalog.Default);

            var offer = generator.Generate(board, 3, 12345);

            Assert.That(offer.Count, Is.EqualTo(3));
            Assert.That(offer.All(board.HasValidPlacement), Is.True);
        }

        [Test]
        public void Generate_WithSameSeed_ReturnsSameShapes()
        {
            var board = new BlockPuzzleBoard(5, 5);
            var generator = new BlockOfferGenerator(BlockShapeCatalog.Default);

            var first = generator.Generate(board, 3, 777).Select(ToSignature).ToArray();
            var second = generator.Generate(board, 3, 777).Select(ToSignature).ToArray();

            Assert.That(second, Is.EqualTo(first));
        }

        private static string ToSignature(BlockShape shape)
        {
            return string.Join(";", shape.Cells.Select(cell => $"{cell.X},{cell.Y}"));
        }
    }
}
