using System;
using System.Collections.Generic;

namespace HyperCasualModules.Gameplay.DailyLogic.Sudoku
{
    public sealed class SudokuPuzzle
    {
        private readonly int[] _cells;
        private readonly int[] _solution;

        internal SudokuPuzzle(int[] cells, int[] solution)
        {
            _cells = (int[])cells.Clone();
            _solution = (int[])solution.Clone();
            var clues = 0;
            foreach (var value in _cells)
            {
                if (value != 0)
                {
                    clues++;
                }
            }

            ClueCount = clues;
        }

        public int ClueCount { get; }
        public int[] GetCells() => (int[])_cells.Clone();
        public int[] GetSolution() => (int[])_solution.Clone();

        public bool IsSolution(IReadOnlyList<int> candidate)
        {
            if (candidate == null || candidate.Count != 81)
            {
                return false;
            }

            for (var index = 0; index < 81; index++)
            {
                if (candidate[index] != _solution[index])
                {
                    return false;
                }
            }

            return true;
        }
    }

    public sealed class SudokuGenerator
    {
        public SudokuPuzzle Generate(int seed, int targetClues = 40)
        {
            if (targetClues < 17 || targetClues > 81)
            {
                throw new ArgumentOutOfRangeException(nameof(targetClues), "Clue target must be between 17 and 81.");
            }

            var random = new Random(seed);
            var solution = CreateSolution(random);
            var puzzle = (int[])solution.Clone();
            var positions = new int[81];
            for (var index = 0; index < positions.Length; index++)
            {
                positions[index] = index;
            }

            Shuffle(positions, random);
            var clueCount = 81;
            foreach (var position in positions)
            {
                if (clueCount <= targetClues)
                {
                    break;
                }

                var previous = puzzle[position];
                puzzle[position] = 0;
                if (SudokuSolver.CountSolutions(puzzle, 2) == 1)
                {
                    clueCount--;
                }
                else
                {
                    puzzle[position] = previous;
                }
            }

            return new SudokuPuzzle(puzzle, solution);
        }

        private static int[] CreateSolution(Random random)
        {
            var digits = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            Shuffle(digits, random);
            var rows = CreateGroupedPermutation(random);
            var columns = CreateGroupedPermutation(random);
            var solution = new int[81];
            for (var row = 0; row < 9; row++)
            {
                for (var column = 0; column < 9; column++)
                {
                    var pattern = (rows[row] * 3 + rows[row] / 3 + columns[column]) % 9;
                    solution[row * 9 + column] = digits[pattern];
                }
            }

            return solution;
        }

        private static int[] CreateGroupedPermutation(Random random)
        {
            var groups = new[] { 0, 1, 2 };
            Shuffle(groups, random);
            var result = new int[9];
            var cursor = 0;
            foreach (var group in groups)
            {
                var offsets = new[] { 0, 1, 2 };
                Shuffle(offsets, random);
                foreach (var offset in offsets)
                {
                    result[cursor++] = group * 3 + offset;
                }
            }

            return result;
        }

        private static void Shuffle<T>(T[] items, Random random)
        {
            for (var index = items.Length - 1; index > 0; index--)
            {
                var other = random.Next(index + 1);
                (items[index], items[other]) = (items[other], items[index]);
            }
        }
    }

    public static class SudokuSolver
    {
        public static bool TrySolve(IReadOnlyList<int> cells, out int[] solution)
        {
            var board = CopyBoard(cells);
            if (!InitializeMasks(board, out var rowMasks, out var columnMasks, out var boxMasks))
            {
                solution = null;
                return false;
            }

            int[] firstSolution = null;
            var count = Search(board, rowMasks, columnMasks, boxMasks, 1, ref firstSolution);
            solution = firstSolution;
            return count == 1;
        }

        public static int CountSolutions(IReadOnlyList<int> cells, int limit = 2)
        {
            if (limit <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(limit));
            }

            var board = CopyBoard(cells);
            if (!InitializeMasks(board, out var rowMasks, out var columnMasks, out var boxMasks))
            {
                return 0;
            }

            int[] ignored = null;
            return Search(board, rowMasks, columnMasks, boxMasks, limit, ref ignored);
        }

        private static int Search(
            int[] board,
            int[] rowMasks,
            int[] columnMasks,
            int[] boxMasks,
            int limit,
            ref int[] firstSolution)
        {
            var bestIndex = -1;
            var bestMask = 0;
            var bestCount = 10;
            for (var index = 0; index < 81; index++)
            {
                if (board[index] != 0)
                {
                    continue;
                }

                var row = index / 9;
                var column = index % 9;
                var box = (row / 3) * 3 + column / 3;
                var candidates = (~(rowMasks[row] | columnMasks[column] | boxMasks[box])) & 0x3FE;
                var count = CountBits(candidates);
                if (count == 0)
                {
                    return 0;
                }

                if (count < bestCount)
                {
                    bestIndex = index;
                    bestMask = candidates;
                    bestCount = count;
                    if (count == 1)
                    {
                        break;
                    }
                }
            }

            if (bestIndex < 0)
            {
                firstSolution ??= (int[])board.Clone();
                return 1;
            }

            var bestRow = bestIndex / 9;
            var bestColumn = bestIndex % 9;
            var bestBox = (bestRow / 3) * 3 + bestColumn / 3;
            var solutions = 0;
            for (var digit = 1; digit <= 9 && solutions < limit; digit++)
            {
                var bit = 1 << digit;
                if ((bestMask & bit) == 0)
                {
                    continue;
                }

                board[bestIndex] = digit;
                rowMasks[bestRow] |= bit;
                columnMasks[bestColumn] |= bit;
                boxMasks[bestBox] |= bit;

                solutions += Search(board, rowMasks, columnMasks, boxMasks, limit - solutions, ref firstSolution);

                board[bestIndex] = 0;
                rowMasks[bestRow] &= ~bit;
                columnMasks[bestColumn] &= ~bit;
                boxMasks[bestBox] &= ~bit;
            }

            return solutions;
        }

        private static bool InitializeMasks(
            int[] board,
            out int[] rowMasks,
            out int[] columnMasks,
            out int[] boxMasks)
        {
            rowMasks = new int[9];
            columnMasks = new int[9];
            boxMasks = new int[9];
            for (var index = 0; index < 81; index++)
            {
                var value = board[index];
                if (value == 0)
                {
                    continue;
                }

                if (value < 1 || value > 9)
                {
                    return false;
                }

                var row = index / 9;
                var column = index % 9;
                var box = (row / 3) * 3 + column / 3;
                var bit = 1 << value;
                if ((rowMasks[row] & bit) != 0 || (columnMasks[column] & bit) != 0 || (boxMasks[box] & bit) != 0)
                {
                    return false;
                }

                rowMasks[row] |= bit;
                columnMasks[column] |= bit;
                boxMasks[box] |= bit;
            }

            return true;
        }

        private static int[] CopyBoard(IReadOnlyList<int> cells)
        {
            if (cells == null || cells.Count != 81)
            {
                throw new ArgumentException("A Sudoku board must contain 81 cells.", nameof(cells));
            }

            var board = new int[81];
            for (var index = 0; index < 81; index++)
            {
                board[index] = cells[index];
            }

            return board;
        }

        private static int CountBits(int value)
        {
            var count = 0;
            while (value != 0)
            {
                value &= value - 1;
                count++;
            }

            return count;
        }
    }
}
