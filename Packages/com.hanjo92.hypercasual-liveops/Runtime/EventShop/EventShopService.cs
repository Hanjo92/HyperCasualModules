using System;
using System.Collections.Generic;
using HyperCasualModules.Meta.Currency;
using HyperCasualModules.Meta.Rewards;

namespace HyperCasualModules.LiveOps.EventShop
{
    public sealed class EventShopItem
    {
        public EventShopItem(
            string id,
            string costCurrencyId,
            long cost,
            RewardBundle reward,
            int purchaseLimit)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Item ID cannot be empty.", nameof(id));
            }

            if (string.IsNullOrWhiteSpace(costCurrencyId))
            {
                throw new ArgumentException("Cost currency ID cannot be empty.", nameof(costCurrencyId));
            }

            if (cost <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cost));
            }

            if (purchaseLimit <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(purchaseLimit));
            }

            Id = id.Trim();
            CostCurrencyId = costCurrencyId.Trim();
            Cost = cost;
            Reward = reward ?? throw new ArgumentNullException(nameof(reward));
            PurchaseLimit = purchaseLimit;
        }

        public string Id { get; }
        public string CostCurrencyId { get; }
        public long Cost { get; }
        public RewardBundle Reward { get; }
        public int PurchaseLimit { get; }
    }

    [Serializable]
    public sealed class EventShopPurchaseRecord
    {
        public string ItemId;
        public int Count;
    }

    [Serializable]
    public sealed class EventShopState
    {
        public List<EventShopPurchaseRecord> Purchases = new List<EventShopPurchaseRecord>();
    }

    public sealed class EventShopService
    {
        private readonly CurrencyWallet _wallet;
        private readonly RewardService _rewardService;
        private readonly Dictionary<string, EventShopItem> _items = new Dictionary<string, EventShopItem>();
        private readonly Dictionary<string, EventShopPurchaseRecord> _records =
            new Dictionary<string, EventShopPurchaseRecord>();
        private readonly EventShopState _state;

        public EventShopService(
            CurrencyWallet wallet,
            RewardService rewardService,
            IReadOnlyList<EventShopItem> items,
            EventShopState state = null)
        {
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _rewardService = rewardService ?? throw new ArgumentNullException(nameof(rewardService));
            if (items == null)
            {
                throw new ArgumentNullException(nameof(items));
            }

            foreach (var item in items)
            {
                if (item == null)
                {
                    throw new ArgumentException("Items cannot contain null.", nameof(items));
                }

                if (_items.ContainsKey(item.Id))
                {
                    throw new InvalidOperationException($"Shop item '{item.Id}' is duplicated.");
                }

                _items.Add(item.Id, item);
            }

            _state = state ?? new EventShopState();
            _state.Purchases ??= new List<EventShopPurchaseRecord>();
            foreach (var record in _state.Purchases)
            {
                if (record != null && !string.IsNullOrWhiteSpace(record.ItemId))
                {
                    _records[record.ItemId] = record;
                }
            }
        }

        public EventShopState State => _state;

        public int GetPurchaseCount(string itemId)
        {
            var item = GetItem(itemId);
            return _records.TryGetValue(item.Id, out var record) ? record.Count : 0;
        }

        public bool TryPurchase(string itemId)
        {
            var item = GetItem(itemId);
            if (GetPurchaseCount(item.Id) >= item.PurchaseLimit)
            {
                return false;
            }

            if (!_wallet.TrySpend(item.CostCurrencyId, item.Cost))
            {
                return false;
            }

            _rewardService.Grant(item.Reward);
            if (!_records.TryGetValue(item.Id, out var record))
            {
                record = new EventShopPurchaseRecord { ItemId = item.Id };
                _records.Add(item.Id, record);
                _state.Purchases.Add(record);
            }

            record.Count++;
            return true;
        }

        private EventShopItem GetItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId) || !_items.TryGetValue(itemId.Trim(), out var item))
            {
                throw new KeyNotFoundException($"Shop item '{itemId}' is not registered.");
            }

            return item;
        }
    }
}
