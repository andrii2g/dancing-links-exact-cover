using DancingLinks.Dlx;
using DancingLinks.Parsing;
using DancingLinks.Problems;
using DancingLinks.Solving;
using DancingLinks.Tracing;

namespace DancingLinks.Tests.Solving;

public sealed class DancingLinksSolverTests
{
    private readonly BinaryMatrixParser parser = new();
    private readonly DancingLinksSolver solver = new();

    [Fact]
    public void Solve_CanonicalExample_ReturnsUniqueExpectedSolution()
    {
        var result = solver.Solve(ParseSample("knuth-example.txt"), new SolverOptions { ValidateStructureBeforeAndAfterSearch = true });
        Assert.Equal(["B", "D", "F"], result.Solutions.Single().Rows.Select(static row => row.Name));
        AssertBalanced(result);
    }

    [Fact]
    public void Solve_UnsatisfiableProblem_ReturnsNoSolutionsAndDeadEnd()
    {
        var result = solver.Solve(ParseSample("no-solution.txt"));
        Assert.Empty(result.Solutions);
        Assert.True(result.Statistics.DeadEnds > 0);
        AssertBalanced(result);
    }

    [Fact]
    public void Solve_MultipleSolutions_UsesDeterministicDeclarationOrder()
    {
        var result = solver.Solve(ParseSample("multiple-solutions.txt"));
        Assert.Equal(
            ["A1,B1", "A1,B2", "A2,B1", "A2,B2"],
            result.Solutions.Select(static solution => string.Join(',', solution.Rows.Select(static row => row.Name))));
        AssertBalanced(result);
    }

    [Fact]
    public void Solve_SecondaryConstraint_EnforcesAtMostOnce()
    {
        var result = solver.Solve(ParseSample("secondary-columns.txt"));
        Assert.Equal(
            ["R1,R2", "R3,R2", "R3,R4"],
            result.Solutions.Select(static solution => string.Join(',', solution.Rows.Select(static row => row.Name))));
    }

    [Fact]
    public void Solve_NoPrimaryColumns_ReturnsOneEmptySolution()
    {
        var problem = new ExactCoverProblem([new("optional", ColumnKind.Secondary)], []);
        var result = solver.Solve(problem);
        Assert.Empty(result.Solutions.Single().Rows);
    }

    [Fact]
    public void Solve_FirstAndSmallestHeuristics_ReturnSameSolutionSet()
    {
        var problem = ParseSample("knuth-example.txt");
        var smallest = solver.Solve(problem);
        var first = solver.Solve(problem, new SolverOptions { ColumnSelection = ColumnSelectionStrategy.First });
        Assert.Equal(Normalize(smallest), Normalize(first));
    }

    [Fact]
    public void Solve_SolutionLimit_RestoresMatrixAndMarksStop()
    {
        var matrix = DlxMatrixBuilder.Build(ParseSample("multiple-solutions.txt"));
        var fingerprint = DlxStructureFingerprint.Capture(matrix);
        var result = solver.Solve(matrix, new SolverOptions { MaximumSolutions = 1, ValidateStructureBeforeAndAfterSearch = true });
        Assert.Single(result.Solutions);
        Assert.True(result.StoppedBySolutionLimit);
        AssertBalanced(result);
        fingerprint.AssertMatches(matrix);
    }

    [Fact]
    public void Solve_Cancellation_RestoresMatrixBeforeThrowing()
    {
        var matrix = DlxMatrixBuilder.Build(ParseSample("multiple-solutions.txt"));
        var fingerprint = DlxStructureFingerprint.Capture(matrix);
        using var cancellation = new CancellationTokenSource();
        var sink = new CancellingSink(cancellation, 4);
        var options = new SolverOptions
        {
            CancellationToken = cancellation.Token,
            TraceLevel = TraceLevel.Detailed,
        };
        Assert.Throws<OperationCanceledException>(() => solver.Solve(matrix, options, sink));
        fingerprint.AssertMatches(matrix);
        DlxStructureValidator.Validate(matrix);
    }

    [Fact]
    public void Solve_SameSolverTwice_ReturnsSameOrderingAndCounts()
    {
        var problem = ParseSample("multiple-solutions.txt");
        var first = solver.Solve(problem);
        var second = solver.Solve(problem);
        Assert.Equal(Normalize(first), Normalize(second));
        Assert.Equal(first.Statistics with { Elapsed = default }, second.Statistics with { Elapsed = default });
    }

    [Fact]
    public void Solve_InvalidMaximum_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => solver.Solve(ParseSample("knuth-example.txt"), new SolverOptions { MaximumSolutions = 0 }));
    }

    private ExactCoverProblem ParseSample(string name) => parser.ParseFile(Path.Combine(AppContext.BaseDirectory, "TestData", name));

    private static string[] Normalize(SolveResult result) => result.Solutions
        .Select(static solution => string.Join(',', solution.Rows.Select(static row => row.Name).Order(StringComparer.Ordinal)))
        .Order(StringComparer.Ordinal)
        .ToArray();

    private static void AssertBalanced(SolveResult result)
    {
        Assert.Equal(result.Statistics.ColumnsCovered, result.Statistics.ColumnsUncovered);
        Assert.Equal(result.Statistics.NodesRemoved, result.Statistics.NodesRestored);
        Assert.Equal(result.Solutions.Count, result.Statistics.SolutionsFound);
    }

    private sealed class CancellingSink(CancellationTokenSource cancellation, int eventCount) : ITraceSink
    {
        private int count;

        public void Write(DlxTraceEvent traceEvent)
        {
            if (++count == eventCount)
            {
                cancellation.Cancel();
            }
        }
    }
}
