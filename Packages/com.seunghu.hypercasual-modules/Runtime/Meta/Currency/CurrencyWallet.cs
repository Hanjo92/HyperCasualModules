using System;
using System.Collections.Generic;

namespace HyperCasualModules.Meta.Currency
{
    public readonly struct CurrencyBalanceChange
    {
        public CurrencyBalanceChange(string currencyId, long previous, long current)
        {
            CurrencyId = currencyId;
            Previous = previous;
            Current = current;
        }

        public string CurrencyId { get; }
        public long Previous { get; }
        public long Current { get; }
        public long Delta => Current - Previous;
    }

    public sealed class CurrencyWallet
    {
        private readonly Dictionary<string, long> _balances = new Dictionary<string, long>();

        public event Action<CurrencyBalanceChange> BalanceChanged;

        public long GetBalance(string currencyId)
        {
            var id = ValidateId(currencyId);
            return _balances.TryGetValue(id, out var balance) ? balance : 0;
        }

        public void Add(string currencyId, long amount)
        {
            ValidateAmount(amount);
            var id = ValidateId(currencyId);
            var previous = GetBalance(id);
            var current = checked(previous + amount);
            _balances[id] = current;
            BalanceChanged?.Invoke(new CurrencyBalanceChange(id, previous, current));
        }

        public bool TrySpend(string currencyId, long amount)
        {
            ValidateAmount(amount);
            var id = ValidateId(currencyId);
            var previous = GetBalance(id);
            if (previous < amount)
            {
                return false;
            }

            var current = previous - amount;
            _balances[id] = current;
            BalanceChanged?.Invoke(new CurrencyBalanceChange(id, previous, current));
            return true;
        }

        private static string ValidateId(string currencyId)
        {
            if (string.IsNullOrWhiteSpace(currencyId))
            {
                throw new ArgumentException("Currency ID cannot be empty.", nameof(currencyId));
            }

            return currencyId.Trim();
        }

        private static void ValidateAmount(long amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
            }
        }
    }
}
