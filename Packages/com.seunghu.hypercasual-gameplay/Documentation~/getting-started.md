# 퍼즐 로직 빠른 시작

## BlockPuzzle

```csharp
var board = new BlockPuzzleBoard(10, 10);
var shape = new BlockShape(
    new GridPoint(0, 0),
    new GridPoint(1, 0),
    new GridPoint(0, 1));

if (board.TryPlace(shape, 3, 4, out var result))
{
    Debug.Log($"제거 라인: {result.ClearedLines}");
}

var dailySeed = DailySeed.Create(DateTime.UtcNow.Date, "block-puzzle");
var dailyOffer = new BlockOfferGenerator(BlockShapeCatalog.Default)
    .Generate(board, count: 3, seed: dailySeed);
```

## SortPuzzle

튜브 배열은 아래에서 위 순서로 전달합니다.

```csharp
var tubes = new List<IReadOnlyList<int>>
{
    new[] { 2, 1, 1 },
    new[] { 1 },
    new int[0]
};

var game = new BallSortGame(4, tubes);
game.TryMove(0, 1, out var movedCount);

var dailySeed = DailySeed.Create(DateTime.UtcNow.Date, "sort-puzzle");
var generated = new BallSortPuzzleGenerator().Generate(
    colorCount: 5,
    tubeCapacity: 4,
    emptyTubeCount: 2,
    reverseMoves: 30,
    seed: dailySeed);

var generatedGame = generated.CreateGame();
```

## Daily Sudoku

```csharp
var seed = DailySeed.Create(DateTime.UtcNow.Date, "sudoku");
var puzzle = new SudokuGenerator().Generate(seed, targetClues: 40);
var cells = puzzle.GetCells();

if (SudokuSolver.TrySolve(cells, out var solution))
{
    Debug.Log(puzzle.IsSolution(solution));
}
```

생성기는 숫자, 행, 열을 Seed로 섞고 힌트를 제거할 때마다 해의 개수를 검사합니다.

## Daily Minesweeper

```csharp
var seed = DailySeed.Create(DateTime.UtcNow.Date, "minesweeper");
var board = new MinesweeperBoard(9, 9, 10, seed);

var result = board.Reveal(x, y);
if (result.HitMine)
{
    // 패배 UI
}
else if (board.IsWon)
{
    // 승리 UI
}
```

지뢰는 첫 `Reveal`에서 배치되며 첫 클릭 위치는 항상 안전합니다.
