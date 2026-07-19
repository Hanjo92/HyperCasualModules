using System;
using System.Collections.Generic;

namespace HyperCasualModules.Gameplay.SortPuzzle
{
    public sealed class BallSortGame
    {
        private readonly List<List<int>> _tubes = new List<List<int>>();

        public BallSortGame(int tubeCapacity, IReadOnlyList<IReadOnlyList<int>> tubes)
        {
            if (tubeCapacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(tubeCapacity));
            }

            if (tubes == null || tubes.Count == 0)
            {
                throw new ArgumentException("At least one tube is required.", nameof(tubes));
            }

            TubeCapacity = tubeCapacity;
            foreach (var source in tubes)
            {
                if (source == null)
                {
                    throw new ArgumentException("Tubes cannot contain null.", nameof(tubes));
                }

                if (source.Count > tubeCapacity)
                {
                    throw new ArgumentException("A tube exceeds its capacity.", nameof(tubes));
                }

                var tube = new List<int>(source.Count);
                foreach (var color in source)
                {
                    if (color <= 0)
                    {
                        throw new ArgumentOutOfRangeException(nameof(tubes), "Color IDs must be positive.");
                    }

                    tube.Add(color);
                }

                _tubes.Add(tube);
            }
        }

        public int TubeCapacity { get; }
        public int TubeCount => _tubes.Count;
        public int MoveCount { get; private set; }

        public bool IsSolved
        {
            get
            {
                foreach (var tube in _tubes)
                {
                    if (tube.Count == 0)
                    {
                        continue;
                    }

                    if (tube.Count != TubeCapacity)
                    {
                        return false;
                    }

                    var color = tube[0];
                    for (var index = 1; index < tube.Count; index++)
                    {
                        if (tube[index] != color)
                        {
                            return false;
                        }
                    }
                }

                return true;
            }
        }

        public IReadOnlyList<int> GetTube(int tubeIndex)
        {
            ValidateTubeIndex(tubeIndex);
            return _tubes[tubeIndex].ToArray();
        }

        public bool TryMove(int fromIndex, int toIndex, out int movedCount)
        {
            ValidateTubeIndex(fromIndex);
            ValidateTubeIndex(toIndex);
            movedCount = 0;
            if (fromIndex == toIndex)
            {
                return false;
            }

            var source = _tubes[fromIndex];
            var destination = _tubes[toIndex];
            if (source.Count == 0 || destination.Count >= TubeCapacity)
            {
                return false;
            }

            var topColor = source[source.Count - 1];
            if (destination.Count > 0 && destination[destination.Count - 1] != topColor)
            {
                return false;
            }

            var contiguousCount = 1;
            for (var index = source.Count - 2; index >= 0 && source[index] == topColor; index--)
            {
                contiguousCount++;
            }

            movedCount = Math.Min(contiguousCount, TubeCapacity - destination.Count);
            source.RemoveRange(source.Count - movedCount, movedCount);
            for (var index = 0; index < movedCount; index++)
            {
                destination.Add(topColor);
            }

            MoveCount++;
            return true;
        }

        private void ValidateTubeIndex(int tubeIndex)
        {
            if (tubeIndex < 0 || tubeIndex >= _tubes.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(tubeIndex));
            }
        }
    }
}
