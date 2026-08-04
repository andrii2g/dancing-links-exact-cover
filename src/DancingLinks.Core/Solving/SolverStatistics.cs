namespace DancingLinks.Solving;

/// <summary>Immutable counters collected during a search.</summary>
public sealed record SolverStatistics
{
    internal SolverStatistics(StatisticsAccumulator value, TimeSpan elapsed)
    {
        RecursiveCalls = value.RecursiveCalls;
        CandidateRowsVisited = value.CandidateRowsVisited;
        ColumnsCovered = value.ColumnsCovered;
        ColumnsUncovered = value.ColumnsUncovered;
        NodesRemoved = value.NodesRemoved;
        NodesRestored = value.NodesRestored;
        DeadEnds = value.DeadEnds;
        Backtracks = value.Backtracks;
        MaximumDepth = value.MaximumDepth;
        SolutionsFound = value.SolutionsFound;
        Elapsed = elapsed;
    }

    /// <summary>Gets search-frame entries.</summary>
    public long RecursiveCalls { get; internal init; }

    /// <summary>Gets candidate rows explored.</summary>
    public long CandidateRowsVisited { get; internal init; }

    /// <summary>Gets cover calls.</summary>
    public long ColumnsCovered { get; internal init; }

    /// <summary>Gets uncover calls.</summary>
    public long ColumnsUncovered { get; internal init; }

    /// <summary>Gets vertical node removals.</summary>
    public long NodesRemoved { get; internal init; }

    /// <summary>Gets vertical node restorations.</summary>
    public long NodesRestored { get; internal init; }

    /// <summary>Gets zero-size selected columns.</summary>
    public long DeadEnds { get; internal init; }

    /// <summary>Gets completely undone row choices.</summary>
    public long Backtracks { get; internal init; }

    /// <summary>Gets maximum selected-row depth.</summary>
    public int MaximumDepth { get; internal init; }

    /// <summary>Gets emitted solutions.</summary>
    public int SolutionsFound { get; internal init; }

    /// <summary>Gets elapsed search time.</summary>
    public TimeSpan Elapsed { get; internal init; }
}
