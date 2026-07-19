# Hyper Casual Gameplay

업데이트 의존도가 낮은 퍼즐 게임용 순수 C# 로직 UPM 패키지입니다.

## 게임 폴더

```text
Runtime/
├── BlockPuzzle/
├── SortPuzzle/
└── DailyLogic/
    ├── Sudoku/
    └── Minesweeper/
```

## 구현 범위

### BlockPuzzle

- 임의 블록 모양
- 결정론적 기본 블록 오퍼 생성
- 현재 보드에 놓을 수 있는 모양만 제시
- 보드 배치 가능 여부
- 중복·범위 이탈 방지
- 행·열 동시 완성 판정
- 교차 셀을 중복하지 않는 라인 제거
- 남은 보드에 특정 블록을 놓을 수 있는지 판정

### SortPuzzle

- 튜브 용량
- Seed 기반 역방향 스크램블 퍼즐 생성
- 생성된 퍼즐의 유효한 해답 이동 경로 제공
- 최상단 동일 색상 묶음 이동
- 빈 튜브 또는 같은 색상 위에만 이동
- 공간만큼 부분 이동
- 이동 횟수
- 완료 판정

### DailyLogic

- 날짜·퍼즐 ID 기반 안정적인 Daily Seed
- 결정론적 Sudoku 생성
- 유일해 검증 및 Sudoku 솔버
- 첫 클릭 안전 Minesweeper
- 결정론적 지뢰 배치
- 빈칸 연쇄 공개, 깃발, 승리·패배 판정

Unity UI와 MonoBehaviour는 포함하지 않습니다. 각 게임 프로젝트에서 표시와 입력만 연결하면 됩니다.
