# Structured tracing

## 1. Purpose

Tracing explains the reversible search without coupling the algorithm to a console.

Trace events must describe both logical decisions and physical DLX mutations.

## 2. Trace levels

```csharp
public enum TraceLevel
{
    None,
    Summary,
    Detailed
}
```

### None

No events. Use `NullTraceSink`.

### Summary

Emit:

- search started;
- primary column selected;
- column covered;
- row selected;
- branch dead end;
- solution found;
- row backtracked;
- column uncovered;
- search completed;
- search stopped by limit.

### Detailed

Emit every summary event plus:

- data node removed from a vertical list;
- data node restored;
- optional structure-validation checkpoints.

## 3. Event base

```csharp
public abstract record DlxTraceEvent(
    long Sequence,
    int Depth);
```

Sequence:

- starts at 1 per search;
- increments exactly once per emitted event;
- remains monotonic;
- is assigned by the solver, not sinks.

Depth:

- zero before any rows are selected;
- row selection at a frame uses that frame's depth;
- recursive child frame uses `depth + 1`;
- solution depth equals number of selected rows.

## 4. Required events

Suggested immutable records:

```csharp
public sealed record SearchStartedEvent(
    long Sequence,
    int Depth,
    int PrimaryColumns,
    int SecondaryColumns,
    int Rows) : DlxTraceEvent(Sequence, Depth);
```

```csharp
public sealed record ColumnSelectedEvent(
    long Sequence,
    int Depth,
    string ColumnName,
    int ActiveRows,
    ColumnSelectionStrategy Strategy)
    : DlxTraceEvent(Sequence, Depth);
```

```csharp
public sealed record ColumnCoveredEvent(
    long Sequence,
    int Depth,
    string ColumnName,
    ColumnKind Kind)
    : DlxTraceEvent(Sequence, Depth);
```

```csharp
public sealed record RowSelectedEvent(
    long Sequence,
    int Depth,
    string RowName)
    : DlxTraceEvent(Sequence, Depth);
```

```csharp
public sealed record NodeRemovedEvent(
    long Sequence,
    int Depth,
    string RowName,
    string ColumnName)
    : DlxTraceEvent(Sequence, Depth);
```

```csharp
public sealed record DeadEndEvent(
    long Sequence,
    int Depth,
    string ColumnName)
    : DlxTraceEvent(Sequence, Depth);
```

```csharp
public sealed record SolutionFoundEvent(
    long Sequence,
    int Depth,
    int SolutionNumber,
    IReadOnlyList<string> RowNames)
    : DlxTraceEvent(Sequence, Depth);
```

```csharp
public sealed record NodeRestoredEvent(
    long Sequence,
    int Depth,
    string RowName,
    string ColumnName)
    : DlxTraceEvent(Sequence, Depth);
```

```csharp
public sealed record RowBacktrackedEvent(
    long Sequence,
    int Depth,
    string RowName)
    : DlxTraceEvent(Sequence, Depth);
```

```csharp
public sealed record ColumnUncoveredEvent(
    long Sequence,
    int Depth,
    string ColumnName,
    ColumnKind Kind)
    : DlxTraceEvent(Sequence, Depth);
```

```csharp
public sealed record SearchStoppedByLimitEvent(
    long Sequence,
    int Depth,
    int MaximumSolutions)
    : DlxTraceEvent(Sequence, Depth);
```

```csharp
public sealed record SearchCompletedEvent(
    long Sequence,
    int Depth,
    int SolutionsFound,
    long RecursiveCalls)
    : DlxTraceEvent(Sequence, Depth);
```

Minor constructor-property adjustments are acceptable, but event meaning and ordering are mandatory.

## 5. Event ordering

For a normal branch:

```text
ColumnSelected
ColumnCovered
RowSelected
[ColumnCovered for each other column in row]
[NodeRemoved in Detailed mode]
recursive events
[NodeRestored in Detailed mode]
[ColumnUncovered for row columns in reverse order]
RowBacktracked
ColumnUncovered for selected column
```

`SolutionFound` occurs at recursive-frame entry when root has no primary columns.

`DeadEnd` follows `ColumnSelected` when selected size is zero. The zero-size column does not need to be covered.

`SearchCompleted` is emitted after complete restoration.

## 6. Sink contract

```csharp
public interface ITraceSink
{
    void Write(DlxTraceEvent traceEvent);
}
```

Requirements:

- synchronous;
- solver calls in sequence order;
- sink exceptions may abort solving;
- core does not retry sink failures;
- sinks do not mutate events.

Provide:

- `NullTraceSink`;
- `TextTraceSink(TextWriter writer)`;
- `MarkdownTraceSink(TextWriter writer)`.

A collecting test sink may remain in tests.

## 7. Text format

Normative style:

```text
000001 [depth 0] search started: primary=7, secondary=0, rows=6
000002 [depth 0] choose column 1 (active rows: 2, strategy: smallest)
000003 [depth 0] cover primary column 1
000004 [depth 0] choose row A
000005 [depth 0] cover primary column 4
...
000042 [depth 3] solution 1: B, D, F
...
000081 [depth 0] search completed: solutions=1, recursive-calls=5
```

Indentation may supplement depth:

```text
000010 [depth 2]     choose row F
```

Do not rely on ANSI colors in default output.

## 8. Markdown format

Required structure:

```markdown
# Dancing Links trace

## Search

| Seq | Depth | Event | Details |
|---:|---:|---|---|
| 1 | 0 | Search started | primary=7; secondary=0; rows=6 |
| 2 | 0 | Column selected | `1`; active rows=2 |
```

Finish with a statistics section when the CLI has the final result.

The trace sink may only write event rows; CLI may append final statistics.

## 9. Output streams

Default CLI behavior:

- solutions and statistics: stdout;
- trace with no `--trace-output`: stderr;
- trace with `--trace-output`: named file;
- diagnostics/errors: stderr.

This lets users redirect machine-relevant solution output without mixing it with the execution trace.

## 10. Trace tests

Test:

- no events for `None`;
- exact event categories for summary;
- node events only for detailed;
- monotonic sequence;
- balanced cover/uncover event counts after completion;
- solution event contains immutable row-name snapshot;
- deterministic text for canonical sample;
- limit-stop event before completed event;
- completed event emitted after restoration;
- indentation/depth.
