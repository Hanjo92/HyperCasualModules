using System;
using System.Collections.Generic;

namespace HyperCasualModules.Gameplay.SortPuzzle
{
    public readonly struct BallSortMove
    {
        public BallSortMove(int fromTube, int toTube)
        {
            FromTube = fromTube;
            ToTube = toTube;
        }

        public int FromTube { get; }
        public int ToTube { get; }
    }

    public sealed class GeneratedBallSortPuzzle
    {
        private readonly IReadOnlyList<int>[] _initialTubes;
        private readonly BallSortMove[] _solution;

        internal GeneratedBallSortPuzzle(int tubeCapacity, List<List<int>> tubes, List<BallSortMove> solution)
        {
            TubeCapacity = tubeCapacity;
            _initialTubes = new IReadOnlyList<int>[tubes.Count];
            for (var index = 0; index < tubes.Count; index++)
            {
                _initialTubes[index] = tubes[index].ToArray();
            }

            _solution = solution.ToArray();
        }

        public int TubeCapacity { get; }
        public IReadOnlyList<IReadOnlyList<int>> InitialTubes => _initialTubes;
        public IReadOnlyList<BallSortMove> Solution => _solution;

        public BallSortGame CreateGame()
        {
            return new BallSortGame(TubeCapacity, _initialTubes);
        }
    }

    public sealed class BallSortPuzzleGenerator
    {
        private readonly struct ReverseCandidate
        {
            public ReverseCandidate(int source, int destination, int maxAmount)
            {
                Source = source;
                Destination = destination;
                MaxAmount = maxAmount;
            }

            public int Source { get; }
            public int Destination { get; }
            public int MaxAmount { get; }
        }

        public GeneratedBallSortPuzzle Generate(
            int colorCount,
            int tubeCapacity,
            int emptyTubeCount,
            int reverseMoves,
            int seed)
        {
            if (colorCount <= 1)
            {
                throw new ArgumentOutOfRangeException(nameof(colorCount), "At least two colors are required.");
            }

            if (tubeCapacity <= 1)
            {
                throw new ArgumentOutOfRangeException(nameof(tubeCapacity));
            }

            if (emptyTubeCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(emptyTubeCount));
            }

            if (reverseMoves <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(reverseMoves));
            }

            var tubes = new List<List<int>>(colorCount + emptyTubeCount);
            for (var color = 1; color <= colorCount; color++)
            {
                var tube = new List<int>(tubeCapacity);
                for (var index = 0; index < tubeCapacity; index++)
                {
                    tube.Add(color);
                }

                tubes.Add(tube);
            }

            for (var index = 0; index < emptyTubeCount; index++)
            {
                tubes.Add(new List<int>(tubeCapacity));
            }

            var random = new Random(seed);
            var inverseMoves = new List<BallSortMove>(reverseMoves);
            for (var step = 0; step < reverseMoves; step++)
            {
                var candidates = BuildCandidates(tubes, tubeCapacity);
                if (candidates.Count == 0)
                {
                    break;
                }

                var candidate = candidates[random.Next(candidates.Count)];
                var amount = random.Next(1, candidate.MaxAmount + 1);
                MoveRaw(tubes[candidate.Source], tubes[candidate.Destination], amount);
                inverseMoves.Add(new BallSortMove(candidate.Destination, candidate.Source));
            }

            if (inverseMoves.Count == 0)
            {
                throw new InvalidOperationException("Could not generate a reversible puzzle.");
            }

            inverseMoves.Reverse();
            return new GeneratedBallSortPuzzle(tubeCapacity, tubes, inverseMoves);
        }

        private static List<ReverseCandidate> BuildCandidates(List<List<int>> tubes, int capacity)
        {
            var candidates = new List<ReverseCandidate>();
            for (var sourceIndex = 0; sourceIndex < tubes.Count; sourceIndex++)
            {
                var source = tubes[sourceIndex];
                if (source.Count == 0)
                {
                    continue;
                }

                var color = source[source.Count - 1];
                var topRun = 1;
                for (var index = source.Count - 2; index >= 0 && source[index] == color; index--)
                {
                    topRun++;
                }

                var removable = source.Count == topRun ? topRun : topRun - 1;
                if (removable <= 0)
                {
                    continue;
                }

                for (var destinationIndex = 0; destinationIndex < tubes.Count; destinationIndex++)
                {
                    if (destinationIndex == sourceIndex)
                    {
                        continue;
                    }

                    var destination = tubes[destinationIndex];
                    if (destination.Count >= capacity ||
                        (destination.Count > 0 && destination[destination.Count - 1] == color))
                    {
                        continue;
                    }

                    var maxAmount = Math.Min(removable, capacity - destination.Count);
                    if (source.Count == capacity && source.Count == topRun && destination.Count == 0)
                    {
                        maxAmount = Math.Min(maxAmount, capacity - 1);
                    }

                    if (maxAmount > 0)
                    {
                        candidates.Add(new ReverseCandidate(sourceIndex, destinationIndex, maxAmount));
                    }
                }
            }

            return candidates;
        }

        private static void MoveRaw(List<int> source, List<int> destination, int amount)
        {
            var color = source[source.Count - 1];
            source.RemoveRange(source.Count - amount, amount);
            for (var index = 0; index < amount; index++)
            {
                destination.Add(color);
            }
        }
    }
}
