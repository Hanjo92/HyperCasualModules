# 기본 모듈 사용법

## 게임 상태

```csharp
using HyperCasualModules.Core.GameState;

var gameState = new GameStateMachine(GameState.Boot);
gameState.StateChanged += transition =>
    Debug.Log($"{transition.Previous} -> {transition.Current}");
gameState.ChangeState(GameState.Lobby);
```

## 저장

`PlayerPrefsSaveStore`는 Unity `JsonUtility`로 직렬화하므로 저장 모델에 `[Serializable]`을 붙입니다.

```csharp
[Serializable]
public sealed class PlayerData
{
    public int Level;
}

var saveStore = new PlayerPrefsSaveStore("my-game");
saveStore.Save("player", new PlayerData { Level = 3 });

if (saveStore.TryLoad("player", out PlayerData data))
{
    Debug.Log(data.Level);
}
```

## 재화와 보상

```csharp
var wallet = new CurrencyWallet();
var rewards = new RewardService(wallet);

wallet.Add("coin", 1000);
wallet.TrySpend("coin", 250);

rewards.Grant(new RewardBundle(
    new CurrencyReward("coin", 500),
    new CurrencyReward("gem", 5)));
```

## 미션

```csharp
var missions = new MissionTracker(rewards);
missions.Register(new MissionDefinition(
    "daily-clear-3",
    "stage_clear",
    3,
    new RewardBundle(new CurrencyReward("coin", 500))));

missions.Record("stage_clear");

if (missions.GetProgress("daily-clear-3").IsComplete)
{
    missions.TryClaim("daily-clear-3");
}
```

## 출석

```csharp
var attendance = new AttendanceService(
    SystemClock.Instance,
    rewards,
    new[]
    {
        new RewardBundle(new CurrencyReward("coin", 100)),
        new RewardBundle(new CurrencyReward("coin", 200))
    });

if (attendance.TryClaim(out var rewardDay))
{
    Debug.Log($"출석 {rewardDay}일차 보상 지급");
}
```

`AttendanceState`를 저장하면 앱을 재실행해도 출석 진행도를 복구할 수 있습니다.

## 저금통

```csharp
var piggyBank = new PiggyBank(capacity: 10000);
piggyBank.Deposit(earnedCoin / 10);

// 결제 검증 또는 무료 개봉 조건 확인 후 호출
var releasedAmount = piggyBank.Open();
wallet.Add("coin", releasedAmount);
```

`PiggyBank.Open()` 자체는 결제를 처리하지 않습니다. 실제 상품 구매 및 영수증 검증이 성공한 뒤 호출해야 합니다.

## 저장 가능한 상태

- `AttendanceState`
- `PiggyBankState`

두 상태 객체는 `[Serializable]`이며 `PlayerPrefsSaveStore`로 저장할 수 있습니다.
