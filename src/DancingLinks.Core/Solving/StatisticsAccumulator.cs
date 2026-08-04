namespace DancingLinks.Solving;

internal sealed class StatisticsAccumulator
{
    internal long RecursiveCalls { get; set; }
    internal long CandidateRowsVisited { get; set; }
    internal long ColumnsCovered { get; set; }
    internal long ColumnsUncovered { get; set; }
    internal long NodesRemoved { get; set; }
    internal long NodesRestored { get; set; }
    internal long DeadEnds { get; set; }
    internal long Backtracks { get; set; }
    internal int MaximumDepth { get; set; }
    internal int SolutionsFound { get; set; }
}
