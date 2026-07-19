# Hyper Casual LiveOps

Unity 하이퍼/하이브리드 캐주얼 게임용 LiveOps UPM 패키지입니다.

## 패키지 ID

`com.seunghu.hypercasual-liveops`

## 구현된 모듈

- `Events`: UTC 기간 판정과 활성 이벤트 조회
- `UserSegments`: 레벨, 결제 여부, 국가, 설치 경과일 조건
- `ABTesting`: 사용자·실험 ID 기반 결정론적 가중치 배정
- `SeasonPass`: 경험치, 무료·프리미엄 트랙, 중복 수령 방지
- `EventShop`: 이벤트 재화 결제, 구매 제한, 보상 지급
- `PushNotifications`: 세그먼트 대상 캠페인과 외부 Gateway 인터페이스

## 의존성

- `com.seunghu.hypercasual-modules` `0.1.0`
- `HyperCasualModules.Shared`
- `HyperCasualModules.Core`
- `HyperCasualModules.Meta`

## 저장 가능한 상태

- `SeasonPassState`
- `EventShopState`
- `PushCampaignState`

## 문서

- `Documentation~/architecture.md`
- `Documentation~/getting-started.md`

Firebase, UGS, PlayFab의 실제 SDK 코드는 이 패키지에 직접 포함하지 않고 별도 어댑터 패키지에서 인터페이스를 구현합니다.
