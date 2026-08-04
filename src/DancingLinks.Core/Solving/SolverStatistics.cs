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
    public long RecursiveCalls { get; }

    /// <summary>Gets candidate rows explored.</summary>
    public long CandidateRowsVisited { get; }

    /// <summary>Gets cover calls.</summary>
    public long ColumnsCovered { get; }

    /// <summary>Gets uncover calls.</summary>
    public long ColumnsUncovered { get; }

    /// <summary>Gets vertical node removals.</summary>
    public long NodesRemoved { get; }

    /// <summary>Gets vertical node restorations.</summary>
    public long NodesRestored { get; }

    /// <summary>Gets zero-size selected columns.</summary>
    public long DeadEnds { get; }

    /// <summary>Gets completely undone row choices.</summary>
    public long Backtracks { get; }

    /// <summary>Gets maximum selected-row depth.</summary>
    public int MaximumDepth { get; }

    /// <summary>Gets emitted solutions.</summary>
    public int SolutionsFound { get; }

    /// <summary>Gets elapsed search time.</summary>
    public TimeSpan Elapsed { get; }
}
