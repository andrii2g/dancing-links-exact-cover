# Domain model

## 1. Exact-cover semantics

Each row represents a candidate choice. Each column represents a constraint.

Column kinds:

```csharp
public enum ColumnKind
{
    Primary,
    Secondary
}
```

A solution must cover:

- every primary column exactly once;
- every secondary column at most once.

A solution may leave secondary columns uncovered.

## 2. Public problem contracts

Use effectively immutable records or sealed classes.

```csharp
public sealed record ExactCoverColumn(
    string Name,
    ColumnKind Kind = ColumnKind.Primary);
```

```csharp
public sealed record ExactCoverRow
{
    public ExactCoverRow(
        string name,
        IReadOnlyList<int> columnIndexes);

    public string Name { get; }
    public IReadOnlyList<int> ColumnIndexes { get; }
}
```

```csharp
public sealed record ExactCoverProblem
{
    public ExactCoverProblem(
        IReadOnlyList<ExactCoverColumn> columns,
        IReadOnlyList<ExactCoverRow> rows);

    public IReadOnlyList<ExactCoverColumn> Columns { get; }
    public IReadOnlyList<ExactCoverRow> Rows { get; }
}
```

Construction requirements:

- defensively copy incoming collections;
- preserve order;
- reject null elements;
- reject empty names;
- normalize row indexes into ascending unique order, or reject unsorted/duplicate indexes consistently;
- reject indexes outside the column range;
- require at least one column;
- allow zero rows;
- allow zero primary columns;
- allow duplicate row patterns when names differ.

Recommended behavior: reject duplicate indexes and require callers to provide a unique set; do not silently hide malformed input.

## 3. Validation contracts

```csharp
public enum ProblemDiagnosticSeverity
{
    Warning,
    Error
}
```

```csharp
public sealed record ProblemDiagnostic(
    string Code,
    ProblemDiagnosticSeverity Severity,
    string Message,
    string? Subject = null);
```

```csharp
public sealed record ProblemValidationResult(
    IReadOnlyList<ProblemDiagnostic> Diagnostics)
{
    public bool IsValid { get; }
    public bool HasWarnings { get; }
}
```

Required diagnostic codes:

```text
EC001 DuplicateColumnName
EC002 DuplicateRowName
EC003 EmptyColumnName
EC004 EmptyRowName
EC005 RowContainsNoColumns
EC006 DuplicateColumnIndexInRow
EC007 ColumnIndexOutOfRange
EC008 NoColumns
EC009 RowContainsNoPrimaryColumn
EC101 UncoverablePrimaryColumn
EC102 DuplicateRowPattern
EC103 NoPrimaryColumns
```

`EC101`, `EC102`, and `EC103` are warnings.

## 4. Solver contracts

```csharp
public enum ColumnSelectionStrategy
{
    Smallest,
    First
}
```

```csharp
public sealed record SolverOptions
{
    public int? MaximumSolutions { get; init; }
    public ColumnSelectionStrategy ColumnSelection { get; init; }
        = ColumnSelectionStrategy.Smallest;
    public TraceLevel TraceLevel { get; init; } = TraceLevel.None;
    public bool ValidateStructureBeforeAndAfterSearch { get; init; }
    public CancellationToken CancellationToken { get; init; }
}
```

Rules:

- `MaximumSolutions` null means all solutions.
- `MaximumSolutions` must be greater than zero when present.
- `First` is educational; `Smallest` is default.
- cancellation throws `OperationCanceledException`.
- structure validation is expensive and disabled by default.

```csharp
public sealed record ExactCoverSolution(
    int Number,
    IReadOnlyList<ExactCoverRow> Rows);
```

Rows in a solution must appear in recursive selection order.

```csharp
public sealed record SolveResult(
    IReadOnlyList<ExactCoverSolution> Solutions,
    SolverStatistics Statistics,
    bool StoppedBySolutionLimit);
```

A valid unsatisfiable problem returns an empty solution list.

## 5. Statistics

```csharp
public sealed record SolverStatistics
{
    public long RecursiveCalls { get; internal init; }
    public long CandidateRowsVisited { get; internal init; }
    public long ColumnsCovered { get; internal init; }
    public long ColumnsUncovered { get; internal init; }
    public long NodesRemoved { get; internal init; }
    public long NodesRestored { get; internal init; }
    public long DeadEnds { get; internal init; }
    public long Backtracks { get; internal init; }
    public int MaximumDepth { get; internal init; }
    public int SolutionsFound { get; internal init; }
    public TimeSpan Elapsed { get; internal init; }
}
```

Definitions:

- `RecursiveCalls`: one per search-frame entry, including solution frames.
- `CandidateRowsVisited`: increment when a row is selected for exploration.
- `ColumnsCovered`: one per cover call.
- `ColumnsUncovered`: one per uncover call.
- `NodesRemoved`: one per data node unlinked vertically.
- `NodesRestored`: one per data node relinked vertically.
- `DeadEnds`: selected primary column has size zero.
- `Backtracks`: one after a selected row has been completely undone.
- `MaximumDepth`: maximum selected-row count.
- `SolutionsFound`: emitted solutions.

At successful completion, required equalities are:

```text
ColumnsCovered == ColumnsUncovered
NodesRemoved == NodesRestored
SolutionsFound == Solutions.Count
```

These equalities also hold when search stops by solution limit.

## 6. Internal DLX types

Suggested node model:

```csharp
internal class DlxNode
{
    internal DlxNode Left;
    internal DlxNode Right;
    internal DlxNode Up;
    internal DlxNode Down;
    internal DlxColumnHeader Column;
    internal int RowIndex;
}
```

Every node starts self-linked.

```csharp
internal sealed class DlxColumnHeader : DlxNode
{
    internal string Name;
    internal int ColumnIndex;
    internal int Size;
    internal ColumnKind Kind;
}
```

```csharp
internal sealed class DlxRootHeader : DlxNode
{
}
```

An alternative is to make the root a special column header. Whichever model is used:

- no nullable hot-path links;
- a header's vertical links are circular;
- data-node `Column` always points to a valid header;
- original row and column indexes remain available for deterministic mapping.

## 7. DlxMatrix

```csharp
internal sealed class DlxMatrix
{
    internal DlxRootHeader Root { get; }
    internal IReadOnlyList<DlxColumnHeader> Columns { get; }
    internal ExactCoverProblem Problem { get; }
}
```

The matrix may also retain one representative node per nonempty row to support structural tests. This is not required by search.

## 8. Public API naming

Use `DancingLinksSolver`, not `DlxSolver`, in public API.

Use `Dlx` for internal implementation types where brevity improves readability.
