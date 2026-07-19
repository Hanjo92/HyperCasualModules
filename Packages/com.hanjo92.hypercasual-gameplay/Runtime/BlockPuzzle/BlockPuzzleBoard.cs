using System;
using System.Collections.Generic;

namespace HyperCasualModules.Gameplay.BlockPuzzle
{
    public readonly struct GridPoint : IEquatable<GridPoint>
    {
        public GridPoint(int x, int y)
        {
            X = x;
            Y = y;
        }

        public int X { get; }
        public int Y { get; }

        public bool Equals(GridPoint other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is GridPoint other && Equals(other);
        public override int GetHashCode() => unchecked((X * 397) ^ Y);
    }

    public sealed class BlockShape
    {
        private readonly GridPoint[] _cells;

        public BlockShape(params GridPoint[] cells)
        {
            if (cells == null || cells.Length == 0)
            {
                throw new ArgumentException("A shape needs at least one cell.", nameof(cells));
            }

            var unique = new HashSet<GridPoint>();
            var width = 0;
            var height = 0;
            foreach (var cell in cells)
            {
                if (cell.X < 0 || cell.Y < 0)
                {
                    throw new ArgumentException("Shape coordinates cannot be negative.", nameof(cells));
                }

                if (!unique.Add(cell))
                {
                    throw new ArgumentException("Shape cells must be unique.", nameof(cells));
                }

                width = Math.Max(width, cell.X + 1);
                height = Math.Max(height, cell.Y + 1);
            }

            _cells = (GridPoint[])cells.Clone();
            Width = width;
            Height = height;
        }

        public IReadOnlyList<GridPoint> Cells => _cells;
        public int Width { get; }
        public int Height { get; }
    }

    public readonly struct BlockPlacementResult
    {
        public BlockPlacementResult(int placedCells, int clearedRows, int clearedColumns, int clearedCells)
        {
            PlacedCells = placedCells;
            ClearedRows = clearedRows;
            ClearedColumns = clearedColumns;
            ClearedCells = clearedCells;
        }

        public int PlacedCells { get; }
        public int ClearedRows { get; }
        public int ClearedColumns { get; }
        public int ClearedCells { get; }
        public int ClearedLines => ClearedRows + ClearedColumns;
    }

    public sealed class BlockPuzzleBoard
    {
        private readonly bool[,] _occupied;

        public BlockPuzzleBoard(int width, int height)
        {
            if (width <= 0 || height <= 0)
            {
                throw new ArgumentOutOfRangeException("Board dimensions must be positive.");
            }

            Width = width;
            Height = height;
            _occupied = new bool[width, height];
        }

        public int Width { get; }
        public int Height { get; }
        public int OccupiedCount { get; private set; }

        public bool IsOccupied(int x, int y)
        {
            ValidatePosition(x, y);
            return _occupied[x, y];
        }

        public bool CanPlace(BlockShape shape, int originX, int originY)
        {
            if (shape == null)
            {
                throw new ArgumentNullException(nameof(shape));
            }

            foreach (var cell in shape.Cells)
            {
                var x = originX + cell.X;
                var y = originY + cell.Y;
                if (x < 0 || x >= Width || y < 0 || y >= Height || _occupied[x, y])
                {
                    return false;
                }
            }

            return true;
        }

        public bool TryPlace(BlockShape shape, int originX, int originY, out BlockPlacementResult result)
        {
            if (!CanPlace(shape, originX, originY))
            {
                result = default;
                return false;
            }

            foreach (var cell in shape.Cells)
            {
                _occupied[originX + cell.X, originY + cell.Y] = true;
                OccupiedCount++;
            }

            result = ClearCompletedLines(shape.Cells.Count);
            return true;
        }

        public bool HasValidPlacement(BlockShape shape)
        {
            if (shape == null)
            {
                throw new ArgumentNullException(nameof(shape));
            }

            for (var y = 0; y <= Height - shape.Height; y++)
            {
                for (var x = 0; x <= Width - shape.Width; x++)
                {
                    if (CanPlace(shape, x, y))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private BlockPlacementResult ClearCompletedLines(int placedCells)
        {
            var fullRows = new bool[Height];
            var fullColumns = new bool[Width];
            var rowCount = 0;
            var columnCount = 0;

            for (var y = 0; y < Height; y++)
            {
                var full = true;
                for (var x = 0; x < Width && full; x++)
                {
                    full = _occupied[x, y];
                }

                if (full)
                {
                    fullRows[y] = true;
                    rowCount++;
                }
            }

            for (var x = 0; x < Width; x++)
            {
                var full = true;
                for (var y = 0; y < Height && full; y++)
                {
                    full = _occupied[x, y];
                }

                if (full)
                {
                    fullColumns[x] = true;
                    columnCount++;
                }
            }

            var clearedCells = 0;
            for (var y = 0; y < Height; y++)
            {
                for (var x = 0; x < Width; x++)
                {
                    if (_occupied[x, y] && (fullRows[y] || fullColumns[x]))
                    {
                        _occupied[x, y] = false;
                        clearedCells++;
                    }
                }
            }

            OccupiedCount -= clearedCells;
            return new BlockPlacementResult(placedCells, rowCount, columnCount, clearedCells);
        }

        private void ValidatePosition(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
            {
                throw new ArgumentOutOfRangeException("Position is outside the board.");
            }
        }
    }
}
