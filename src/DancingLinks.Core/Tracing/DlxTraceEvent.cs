using System.Collections.ObjectModel;
using DancingLinks.Problems;
using DancingLinks.Solving;

namespace DancingLinks.Tracing;

/// <summary>Base type for immutable, ordered solver events.</summary>
public abstract record DlxTraceEvent(long Sequence, int Depth);

/// <summary>Marks search initialization.</summary>
public sealed record SearchStartedEvent(long Sequence, int Depth, int PrimaryColumns, int SecondaryColumns, int Rows)
    : DlxTraceEvent(Sequence, Depth);

/// <summary>Reports the active primary column selected for branching.</summary>
public sealed record ColumnSelectedEvent(long Sequence, int Depth, string ColumnName, int ActiveRows, ColumnSelectionStrategy Strategy)
    : DlxTraceEvent(Sequence, Depth);

/// <summary>Reports a covered column.</summary>
public sealed record ColumnCoveredEvent(long Sequence, int Depth, string ColumnName, ColumnKind Kind)
    : DlxTraceEvent(Sequence, Depth);

/// <summary>Reports a candidate-row choice.</summary>
public sealed record RowSelectedEvent(long Sequence, int Depth, string RowName)
    : DlxTraceEvent(Sequence, Depth);

/// <summary>Reports removal of a data node from its vertical list.</summary>
public sealed record NodeRemovedEvent(long Sequence, int Depth, string RowName, string ColumnName)
    : DlxTraceEvent(Sequence, Depth);

/// <summary>Reports an unsatisfiable branch.</summary>
public sealed record DeadEndEvent(long Sequence, int Depth, string ColumnName)
    : DlxTraceEvent(Sequence, Depth);

/// <summary>Reports a discovered exact cover.</summary>
public sealed record SolutionFoundEvent : DlxTraceEvent
{
    /// <summary>Initializes a solution event with a defensive row-name copy.</summary>
    public SolutionFoundEvent(long sequence, int depth, int solutionNumber, IReadOnlyList<string> rowNames)
        : base(sequence, depth)
    {
        SolutionNumber = solutionNumber;
        RowNames = new ReadOnlyCollection<string>(rowNames.ToArray());
    }

    /// <summary>Gets the one-based solution number.</summary>
    public int SolutionNumber { get; }

    /// <summary>Gets selected row names.</summary>
    public IReadOnlyList<string> RowNames { get; }
}

/// <summary>Reports restoration of a data node.</summary>
public sealed record NodeRestoredEvent(long Sequence, int Depth, string RowName, string ColumnName)
    : DlxTraceEvent(Sequence, Depth);

/// <summary>Reports completion of backtracking over a candidate row.</summary>
public sealed record RowBacktrackedEvent(long Sequence, int Depth, string RowName)
    : DlxTraceEvent(Sequence, Depth);

/// <summary>Reports a restored column.</summary>
public sealed record ColumnUncoveredEvent(long Sequence, int Depth, string ColumnName, ColumnKind Kind)
    : DlxTraceEvent(Sequence, Depth);

/// <summary>Reports intentional enumeration termination at the solution limit.</summary>
public sealed record SearchStoppedByLimitEvent(long Sequence, int Depth, int MaximumSolutions)
    : DlxTraceEvent(Sequence, Depth);

/// <summary>Marks search completion after structural restoration.</summary>
public sealed record SearchCompletedEvent(long Sequence, int Depth, int SolutionsFound, long RecursiveCalls)
    : DlxTraceEvent(Sequence, Depth);
