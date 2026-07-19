using System;
using System.Collections.Generic;
using HyperCasualModules.Meta.Currency;

namespace HyperCasualModules.Meta.Rewards
{
    public readonly struct CurrencyReward
    {
        public CurrencyReward(string currencyId, long amount)
        {
            if (string.IsNullOrWhiteSpace(currencyId))
            {
                throw new ArgumentException("Currency ID cannot be empty.", nameof(currencyId));
            }

            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
            }

            CurrencyId = currencyId.Trim();
            Amount = amount;
        }

        public string CurrencyId { get; }
        public long Amount { get; }
    }

    public sealed class RewardBundle
    {
        private readonly CurrencyReward[] _currencyRewards;

        public RewardBundle(params CurrencyReward[] currencyRewards)
        {
            if (currencyRewards == null)
            {
                throw new ArgumentNullException(nameof(currencyRewards));
            }

            _currencyRewards = (CurrencyReward[])currencyRewards.Clone();
        }

        public IReadOnlyList<CurrencyReward> CurrencyRewards => _currencyRewards;
    }

    public sealed class RewardService
    {
        private readonly CurrencyWallet _wallet;

        public RewardService(CurrencyWallet wallet)
        {
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
        }

        public void Grant(RewardBundle bundle)
        {
            if (bundle == null)
            {
                throw new ArgumentNullException(nameof(bundle));
            }

            foreach (var reward in bundle.CurrencyRewards)
            {
                _wallet.Add(reward.CurrencyId, reward.Amount);
            }
        }
    }
}
