# LiveOps 빠른 시작

## 이벤트

```csharp
var eventDefinition = new LiveEventDefinition(
    "summer-event",
    startUtc,
    endUtc);

var scheduler = new LiveEventScheduler(
    SystemClock.Instance,
    new[] { eventDefinition });

if (scheduler.GetStatus("summer-event") == LiveEventStatus.Active)
{
    // 이벤트 UI 표시
}
```

이벤트 기간은 시작 시각을 포함하고 종료 시각을 제외하는 `[start, end)` 방식입니다.

## 사용자 세그먼트

```csharp
var segment = new UserSegmentDefinition(
    "kr-payers",
    minLevel: 10,
    requiredPayerState: true,
    countryCodes: new[] { "KR" });

var profile = new UserProfile(
    userId,
    level,
    isPayer,
    countryCode,
    daysSinceInstall);

var eligible = segment.Matches(profile);
```

## A/B 테스트

```csharp
var experiment = new ExperimentDefinition("shop-layout", new[]
{
    new ExperimentVariant("control", 50),
    new ExperimentVariant("treatment", 50)
});

var variant = new ExperimentAssigner().Assign(userId, experiment);
```

배정에는 런타임별로 달라질 수 있는 `GetHashCode()` 대신 안정적인 FNV-1a 해시를 사용합니다.

## 시즌 패스

```csharp
var definition = new SeasonPassDefinition("season-1", new[]
{
    new SeasonPassTier(
        level: 1,
        requiredExperience: 0,
        freeReward: new RewardBundle(new CurrencyReward("coin", 100)),
        premiumReward: new RewardBundle(new CurrencyReward("gem", 1)))
});

var seasonPass = new SeasonPassService(definition, rewardService);
seasonPass.AddExperience(100);
seasonPass.TryClaimFree(1);
```

프리미엄 결제가 검증된 뒤 `UnlockPremium()`을 호출합니다. `SeasonPassState`를 저장하면 진행도와 수령 내역이 유지됩니다.

## 이벤트 상점

```csharp
var shop = new EventShopService(wallet, rewardService, new[]
{
    new EventShopItem(
        "coin-pack",
        "event-token",
        5,
        new RewardBundle(new CurrencyReward("coin", 500)),
        purchaseLimit: 3)
});

shop.TryPurchase("coin-pack");
```

## 푸시 캠페인

```csharp
public sealed class FirebasePushGateway : IPushNotificationGateway
{
    public bool Schedule(PushNotificationRequest request)
    {
        // Firebase/플랫폼 SDK 어댑터 호출
        return true;
    }
}

var pushService = new PushCampaignService(
    SystemClock.Instance,
    new FirebasePushGateway());

pushService.TrySchedule(campaign, profile);
```

Push 모듈은 실제 SDK를 포함하지 않습니다. `IPushNotificationGateway`를 Firebase, UGS 또는 플랫폼 로컬 알림 어댑터로 구현합니다.
