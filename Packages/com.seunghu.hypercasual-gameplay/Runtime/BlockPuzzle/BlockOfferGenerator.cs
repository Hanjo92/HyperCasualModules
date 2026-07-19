using System;
using System.Collections.Generic;

namespace HyperCasualModules.Gameplay.BlockPuzzle
{
    public static class BlockShapeCatalog
    {
        private static readonly BlockShape[] Shapes =
        {
            new BlockShape(new GridPoint(0, 0)),
            new BlockShape(new GridPoint(0, 0), new GridPoint(1, 0)),
            new BlockShape(new GridPoint(0, 0), new GridPoint(0, 1)),
            new BlockShape(new GridPoint(0, 0), new GridPoint(1, 0), new GridPoint(2, 0)),
            new BlockShape(new GridPoint(0, 0), new GridPoint(0, 1), new GridPoint(0, 2)),
            new BlockShape(
                new GridPoint(0, 0), new GridPoint(1, 0),
                new GridPoint(0, 1), new GridPoint(1, 1)),
            new BlockShape(new GridPoint(0, 0), new GridPoint(0, 1), new GridPoint(1, 1)),
            new BlockShape(new GridPoint(1, 0), new GridPoint(0, 1), new GridPoint(1, 1))
        };

        public static IReadOnlyList<BlockShape> Default => Shapes;
    }

    public sealed class BlockOfferGenerator
    {
        private readonly BlockShape[] _catalog;

        public BlockOfferGenerator(IReadOnlyList<BlockShape> catalog)
        {
            if (catalog == null || catalog.Count == 0)
            {
                throw new ArgumentException("Shape catalog cannot be empty.", nameof(catalog));
            }

            _catalog = new BlockShape[catalog.Count];
            for (var index = 0; index < catalog.Count; index++)
            {
                _catalog[index] = catalog[index] ?? throw new ArgumentException("Catalog cannot contain null.", nameof(catalog));
            }
        }

        public IReadOnlyList<BlockShape> Generate(BlockPuzzleBoard board, int count, int seed)
        {
            if (board == null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            if (count <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }

            var valid = new List<BlockShape>();
            foreach (var shape in _catalog)
            {
                if (board.HasValidPlacement(shape))
                {
                    valid.Add(shape);
                }
            }

            if (valid.Count == 0)
            {
                return Array.Empty<BlockShape>();
            }

            var random = new Random(seed);
            var result = new BlockShape[count];
            for (var index = 0; index < count; index++)
            {
                result[index] = valid[random.Next(valid.Count)];
            }

            return result;
        }
    }
}
