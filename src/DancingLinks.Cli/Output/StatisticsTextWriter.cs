using System.Globalization;
using DancingLinks.Solving;

namespace DancingLinks.Cli.Output;

internal static class StatisticsTextWriter
{
    internal static void Write(TextWriter writer, SolverStatistics statistics)
    {
        writer.WriteLine("Statistics");
        writer.WriteLine($"  Solutions: {statistics.SolutionsFound}");
        writer.WriteLine($"  Recursive calls: {statistics.RecursiveCalls}");
        writer.WriteLine($"  Candidate rows visited: {statistics.CandidateRowsVisited}");
        writer.WriteLine($"  Dead ends: {statistics.DeadEnds}");
        writer.WriteLine($"  Backtracks: {statistics.Backtracks}");
        writer.WriteLine($"  Columns covered/uncovered: {statistics.ColumnsCovered}/{statistics.ColumnsUncovered}");
        writer.WriteLine($"  Nodes removed/restored: {statistics.NodesRemoved}/{statistics.NodesRestored}");
        writer.WriteLine($"  Maximum depth: {statistics.MaximumDepth}");
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture, $"  Elapsed: {statistics.Elapsed.TotalMilliseconds:F3} ms"));
    }

    internal static void WriteMarkdown(TextWriter writer, SolverStatistics statistics)
    {
        writer.WriteLine();
        writer.WriteLine("## Statistics");
        writer.WriteLine();
        writer.WriteLine($"- Solutions: {statistics.SolutionsFound}");
        writer.WriteLine($"- Recursive calls: {statistics.RecursiveCalls}");
        writer.WriteLine($"- Columns covered/uncovered: {statistics.ColumnsCovered}/{statistics.ColumnsUncovered}");
        writer.WriteLine($"- Nodes removed/restored: {statistics.NodesRemoved}/{statistics.NodesRestored}");
    }
}
