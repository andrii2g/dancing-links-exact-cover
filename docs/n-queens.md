# N-Queens adapter

## 1. Goal

Encode the classical N-Queens problem as generalized exact cover.

A candidate row means:

```text
place a queen at board coordinate (row, column)
```

Generate candidates in row-major order.

## 2. Input validation

- `N >= 1`.
- CLI may set a practical upper guard only to prevent accidental trace explosions, but the core factory should not impose an arbitrary small maximum.
- `N = 1` is valid.
- `N = 2` and `N = 3` are valid unsatisfiable problems.

## 3. Columns

### Primary constraints

Exactly one queen in every board row:

```text
row:0
row:1
...
row:N-1
```

Exactly one queen in every board column:

```text
column:0
column:1
...
column:N-1
```

Primary count:

```text
2N
```

### Secondary constraints

At most one queen on every descending diagonal:

```text
descending:0
...
descending:2N-2
```

At most one queen on every ascending diagonal:

```text
ascending:0
...
ascending:2N-2
```

Secondary count:

```text
2(2N - 1) = 4N - 2
```

Total column count:

```text
6N - 2
```

For `N = 8`:

```text
primary = 16
secondary = 30
total = 46
candidate rows = 64
```

## 4. Diagonal indexes

For zero-based `(row, column)`:

```text
descending = row - column + (N - 1)
ascending  = row + column
```

Both indexes are in `[0, 2N - 2]`.

## 5. Candidate row

Name format:

```text
Q(row,column)
```

Example for `(2, 5)` on an 8x8 board:

```text
Q(2,5)
```

It covers:

```text
row:2
column:5
descending:4
ascending:7
```

Every candidate touches two primary and two secondary columns.

## 6. Factory API

```csharp
public static class NQueensProblemFactory
{
    public static ExactCoverProblem Create(int size);
}
```

Column order must be:

1. all row constraints;
2. all column constraints;
3. all descending diagonals;
4. all ascending diagonals.

Candidate row order must be:

```text
(0,0), (0,1), ..., (0,N-1),
(1,0), ...
(N-1,N-1)
```

This stabilizes solution order and traces.

## 7. Solution mapping

Do not parse row names to recover coordinates if avoidable.

Recommended options:

- maintain a deterministic mapping from problem row index to `QueenPlacement`;
- or parse only through one validated helper owned by the adapter.

```csharp
public readonly record struct QueenPlacement(int Row, int Column);
```

```csharp
public static class NQueensSolutionMapper
{
    public static IReadOnlyList<QueenPlacement> Map(
        ExactCoverProblem problem,
        ExactCoverSolution solution);
}
```

The mapper must validate:

- exactly `N` placements;
- one per board row;
- coordinates in range.

## 8. Board renderer

```csharp
public static class NQueensBoardRenderer
{
    public static string Render(
        int size,
        IReadOnlyList<QueenPlacement> placements);
}
```

Default output:

```text
. Q . .
. . . Q
Q . . .
. . Q .
```

Rules:

- `Q` marks a queen;
- `.` marks an empty square;
- cells separated by one space;
- no trailing whitespace;
- newline at the end is optional but must be consistent;
- validate duplicate placements and attacks before rendering.

CLI output for multiple solutions:

```text
Solution 1

. Q . .
. . . Q
Q . . .
. . Q . .

Rows: Q(0,1), Q(1,3), Q(2,0), Q(3,2)
```

## 9. Known total solution counts

Use total placements, not fundamental solutions modulo symmetry.

```text
N=1  -> 1
N=2  -> 0
N=3  -> 0
N=4  -> 2
N=5  -> 10
N=6  -> 4
N=7  -> 40
N=8  -> 92
N=9  -> 352
N=10 -> 724
```

Tests must cover through at least `N = 8`. Higher counts may be slower and should not be required in every CI run.

## 10. Why diagonals are secondary

The board does not require every diagonal to contain a queen. It requires only that an occupied diagonal contain at most one queen.

Making diagonals primary would incorrectly demand exactly one queen on every diagonal and make the encoding unsatisfiable.

## 11. Out of scope

Do not add:

- symmetry reduction;
- unique/fundamental-solution counts;
- bitboard solver;
- parallel branches;
- pre-placed queens;
- blocked cells.

These are suitable later extensions.
