using System;

namespace HyperCasualModules.Meta.PiggyBank
{
    [Serializable]
    public sealed class PiggyBankState
    {
        public long Balance;
    }

    public sealed class PiggyBank
    {
        private readonly PiggyBankState _state;

        public PiggyBank(long capacity, PiggyBankState state = null)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be positive.");
            }

            Capacity = capacity;
            _state = state ?? new PiggyBankState();
            _state.Balance = Math.Max(0, Math.Min(_state.Balance, Capacity));
        }

        public event Action<long> BalanceChanged;

        public long Capacity { get; }
        public long Balance => _state.Balance;
        public bool IsFull => Balance >= Capacity;
        public double FillRatio => (double)Balance / Capacity;
        public PiggyBankState State => _state;

        public long Deposit(long amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
            }

            var available = Capacity - Balance;
            var accepted = Math.Min(amount, available);
            if (accepted == 0)
            {
                return 0;
            }

            _state.Balance += accepted;
            BalanceChanged?.Invoke(_state.Balance);
            return accepted;
        }

        public long Open()
        {
            var released = Balance;
            if (released == 0)
            {
                return 0;
            }

            _state.Balance = 0;
            BalanceChanged?.Invoke(0);
            return released;
        }
    }
}
