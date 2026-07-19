using System;
using System.Collections.Generic;
using System.Text;

namespace HyperCasualModules.LiveOps.ABTesting
{
    public sealed class ExperimentVariant
    {
        public ExperimentVariant(string id, int weight)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Variant ID cannot be empty.", nameof(id));
            }

            if (weight < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(weight), "Weight cannot be negative.");
            }

            Id = id.Trim();
            Weight = weight;
        }

        public string Id { get; }
        public int Weight { get; }
    }

    public sealed class ExperimentDefinition
    {
        private readonly ExperimentVariant[] _variants;

        public ExperimentDefinition(string id, IReadOnlyList<ExperimentVariant> variants)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Experiment ID cannot be empty.", nameof(id));
            }

            if (variants == null || variants.Count == 0)
            {
                throw new ArgumentException("At least one variant is required.", nameof(variants));
            }

            Id = id.Trim();
            _variants = new ExperimentVariant[variants.Count];
            var ids = new HashSet<string>(StringComparer.Ordinal);
            long totalWeight = 0;
            for (var index = 0; index < variants.Count; index++)
            {
                var variant = variants[index] ?? throw new ArgumentException("Variants cannot contain null.", nameof(variants));
                if (!ids.Add(variant.Id))
                {
                    throw new InvalidOperationException($"Variant '{variant.Id}' is duplicated.");
                }

                _variants[index] = variant;
                totalWeight = checked(totalWeight + variant.Weight);
            }

            if (totalWeight <= 0)
            {
                throw new ArgumentException("Total variant weight must be positive.", nameof(variants));
            }

            TotalWeight = totalWeight;
        }

        public string Id { get; }
        public IReadOnlyList<ExperimentVariant> Variants => _variants;
        public long TotalWeight { get; }
    }

    public sealed class ExperimentAssigner
    {
        public ExperimentVariant Assign(string userId, ExperimentDefinition experiment)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("User ID cannot be empty.", nameof(userId));
            }

            if (experiment == null)
            {
                throw new ArgumentNullException(nameof(experiment));
            }

            var bucket = StableHash($"{experiment.Id}:{userId.Trim()}") % (ulong)experiment.TotalWeight;
            ulong cumulative = 0;
            foreach (var variant in experiment.Variants)
            {
                cumulative += (ulong)variant.Weight;
                if (bucket < cumulative)
                {
                    return variant;
                }
            }

            throw new InvalidOperationException("Experiment weights could not produce an assignment.");
        }

        private static ulong StableHash(string value)
        {
            const ulong offset = 14695981039346656037UL;
            const ulong prime = 1099511628211UL;
            var hash = offset;
            foreach (var item in Encoding.UTF8.GetBytes(value))
            {
                hash ^= item;
                hash *= prime;
            }

            return hash;
        }
    }
}
