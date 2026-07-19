using System;
using System.Collections.Generic;

namespace HyperCasualModules.Gameplay.DailyLogic.Minesweeper
{
    public enum MineCellState
    {
        Hidden,
        Revealed,
        Flagged
    }

    public readonly struct MineCellInfo
    {
        public MineCellInfo(MineCellState state, bool isMine, int adjacentMines)
        {
            State = state;
            IsMine = isMine;
            AdjacentMines = adjacentMines;
        }

        public MineCellState State { get; }
        public bool IsMine { get; }
        public int AdjacentMines { get; }
    }

    public readonly struct MinesweeperRevealResult
    {
        public MinesweeperRevealResult(bool hitMine, int revealedCells)
        {
            HitMine = hitMine;
            RevealedCells = revealedCells;
        }

        public bool HitMine { get; }
        public int RevealedCells { get; }
    }

    public sealed class MinesweeperBoard
    {
        private readonly int _seed;
        private readonly bool[] _mines;
        private readonly int[] _adjacentMines;
        private readonly MineCellState[] _states;
        private bool _initialized;
        private int _revealedSafeCells;

        public MinesweeperBoard(int width, int height, int mineCount, int seed)
        {
            if (width <= 0 || height <= 0)
            {
                throw new ArgumentOutOfRangeException("Board dimensions must be positive.");
            }

            var area = checked(width * height);
            if (mineCount <= 0 || mineCount >= area)
            {
                throw new ArgumentOutOfRangeException(nameof(mineCount), "Mine count must leave at least one safe cell.");
            }

            Width = width;
            Height = height;
            MineCount = mineCount;
            _seed = seed;
            _mines = new bool[area];
            _adjacentMines = new int[area];
            _states = new MineCellState[area];
        }

        public int Width { get; }
        public int Height { get; }
        public int MineCount { get; }
        public int PlacedMineCount => _initialized ? MineCount : 0;
        public bool IsGameOver { get; private set; }
        public bool IsWon => _initialized && !IsGameOver && _revealedSafeCells == Width * Height - MineCount;

        public MineCellInfo GetCell(int x, int y)
        {
            var index = ToIndex(x, y);
            return new MineCellInfo(_states[index], _initialized && _mines[index], _adjacentMines[index]);
        }

        public bool[] GetMineMap()
        {
            if (!_initialized)
            {
                throw new InvalidOperationException("Mines are placed on the first reveal.");
            }

            return (bool[])_mines.Clone();
        }

        public bool ToggleFlag(int x, int y)
        {
            if (IsGameOver || IsWon)
            {
                return false;
            }

            var index = ToIndex(x, y);
            if (_states[index] == MineCellState.Revealed)
            {
                return false;
            }

            _states[index] = _states[index] == MineCellState.Flagged
                ? MineCellState.Hidden
                : MineCellState.Flagged;
            return true;
        }

        public MinesweeperRevealResult Reveal(int x, int y)
        {
            if (IsGameOver || IsWon)
            {
                return default;
            }

            var index = ToIndex(x, y);
            if (_states[index] != MineCellState.Hidden)
            {
                return default;
            }

            if (!_initialized)
            {
                PlaceMines(index);
            }

            if (_mines[index])
            {
                _states[index] = MineCellState.Revealed;
                IsGameOver = true;
                return new MinesweeperRevealResult(true, 1);
            }

            var revealed = RevealSafeArea(index);
            return new MinesweeperRevealResult(false, revealed);
        }

        private void PlaceMines(int safeIndex)
        {
            var candidates = new List<int>(_mines.Length - 1);
            for (var index = 0; index < _mines.Length; index++)
            {
                if (index != safeIndex)
                {
                    candidates.Add(index);
                }
            }

            var random = new Random(_seed);
            for (var index = candidates.Count - 1; index > 0; index--)
            {
                var other = random.Next(index + 1);
                (candidates[index], candidates[other]) = (candidates[other], candidates[index]);
            }

            for (var index = 0; index < MineCount; index++)
            {
                _mines[candidates[index]] = true;
            }

            for (var index = 0; index < _mines.Length; index++)
            {
                if (_mines[index])
                {
                    continue;
                }

                var x = index % Width;
                var y = index / Width;
                var count = 0;
                VisitNeighbors(x, y, neighborIndex =>
                {
                    if (_mines[neighborIndex])
                    {
                        count++;
                    }
                });
                _adjacentMines[index] = count;
            }

            _initialized = true;
        }

        private int RevealSafeArea(int startIndex)
        {
            var queue = new Queue<int>();
            RevealSafeCell(startIndex, queue);
            var revealed = 1;

            while (queue.Count > 0)
            {
                var index = queue.Dequeue();
                if (_adjacentMines[index] != 0)
                {
                    continue;
                }

                var x = index % Width;
                var y = index / Width;
                VisitNeighbors(x, y, neighborIndex =>
                {
                    if (!_mines[neighborIndex] && _states[neighborIndex] == MineCellState.Hidden)
                    {
                        RevealSafeCell(neighborIndex, queue);
                        revealed++;
                    }
                });
            }

            return revealed;
        }

        private void RevealSafeCell(int index, Queue<int> queue)
        {
            _states[index] = MineCellState.Revealed;
            _revealedSafeCells++;
            queue.Enqueue(index);
        }

        private void VisitNeighbors(int x, int y, Action<int> visitor)
        {
            for (var offsetY = -1; offsetY <= 1; offsetY++)
            {
                for (var offsetX = -1; offsetX <= 1; offsetX++)
                {
                    if (offsetX == 0 && offsetY == 0)
                    {
                        continue;
                    }

                    var neighborX = x + offsetX;
                    var neighborY = y + offsetY;
                    if (neighborX >= 0 && neighborX < Width && neighborY >= 0 && neighborY < Height)
                    {
                        visitor(neighborY * Width + neighborX);
                    }
                }
            }
        }

        private int ToIndex(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
            {
                throw new ArgumentOutOfRangeException("Position is outside the board.");
            }

            return y * Width + x;
        }
    }
}
