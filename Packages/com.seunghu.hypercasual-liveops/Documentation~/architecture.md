# LiveOps 패키지 설계

## 의존 방향

```text
External Provider Adapter
          ↓
Hyper Casual LiveOps
          ↓
Hyper Casual Modules
```

## 기본 패키지와의 경계

기본 패키지는 다음 도메인 기능을 제공합니다.

- 시간 추상화
- 저장
- 재화와 보상
- 일반 미션
- 출석
- 저금통

LiveOps 패키지는 해당 기능에 기간, 원격 데이터, 사용자 세그먼트 및 운영 정책을 더합니다.

## 외부 제공자 분리 예시

```text
com.seunghu.hypercasual-liveops.firebase
com.seunghu.hypercasual-liveops.ugs
com.seunghu.hypercasual-liveops.playfab
```

외부 제공자 패키지는 LiveOps 인터페이스를 구현하며, 게임은 필요한 제공자만 선택적으로 설치합니다.
