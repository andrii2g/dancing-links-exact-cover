using DancingLinks.Parsing;
using DancingLinks.Solving;
using DancingLinks.Tracing;

namespace DancingLinks.Tests.Tracing;

public sealed class TraceTests
{
    private readonly DancingLinksSolver solver = new();
    private readonly BinaryMatrixParser parser = new();

    [Fact]
    public void Solve_None_EmitsNoEvents()
    {
        var sink = new CollectingSink();
        solver.Solve(ParseCanonical(), new SolverOptions { TraceLevel = TraceLevel.None }, sink);
        Assert.Empty(sink.Events);
    }

    [Fact]
    public void Solve_Summary_EmitsMonotonicRequiredEventsWithoutNodes()
    {
        var sink = new CollectingSink();
        solver.Solve(ParseCanonical(), new SolverOptions { TraceLevel = TraceLevel.Summary }, sink);
        Assert.Equal(Enumerable.Range(1, sink.Events.Count).Select(static number => (long)number), sink.Events.Select(static item => item.Sequence));
        Assert.IsType<SearchStartedEvent>(sink.Events[0]);
        Assert.IsType<SearchCompletedEvent>(sink.Events[^1]);
        Assert.Contains(sink.Events, static item => item is ColumnSelectedEvent);
        Assert.Contains(sink.Events, static item => item is ColumnCoveredEvent);
        Assert.Contains(sink.Events, static item => item is RowSelectedEvent);
        Assert.Contains(sink.Events, static item => item is SolutionFoundEvent);
        Assert.Contains(sink.Events, static item => item is RowBacktrackedEvent);
        Assert.Contains(sink.Events, static item => item is ColumnUncoveredEvent);
        Assert.DoesNotContain(sink.Events, static item => item is NodeRemovedEvent or NodeRestoredEvent);
    }

    [Fact]
    public void Solve_Detailed_EmitsBalancedNodePairs()
    {
        var sink = new CollectingSink();
        var result = solver.Solve(ParseCanonical(), new SolverOptions { TraceLevel = TraceLevel.Detailed }, sink);
        Assert.Equal(result.Statistics.NodesRemoved, sink.Events.Count(static item => item is NodeRemovedEvent));
        Assert.Equal(result.Statistics.NodesRestored, sink.Events.Count(static item => item is NodeRestoredEvent));
    }

    [Fact]
    public void TextTrace_CanonicalPrefix_IsDeterministicSnapshot()
    {
        var first = RenderText();
        var second = RenderText();
        Assert.Equal(first, second);
        var lines = first.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("000001 [depth 0] search started: primary=7, secondary=0, rows=6", lines[0]);
        Assert.Equal("000002 [depth 0] choose column 1 (active rows: 2, strategy: smallest)", lines[1]);
        Assert.Equal("000003 [depth 0] cover primary column 1", lines[2]);
        Assert.Equal("000004 [depth 0] choose row A", lines[3]);
    }

    [Fact]
    public void MarkdownTrace_Search_WritesRequiredTable()
    {
        using var writer = new StringWriter();
        solver.Solve(ParseCanonical(), new SolverOptions { TraceLevel = TraceLevel.Summary }, new MarkdownTraceSink(writer));
        var text = writer.ToString();
        Assert.StartsWith("# Dancing Links trace", text, StringComparison.Ordinal);
        Assert.Contains("| Seq | Depth | Event | Details |", text, StringComparison.Ordinal);
        Assert.Contains("| Search completed |", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Solve_Limit_EmitsStopBeforeCompletionAfterUncover()
    {
        var sink = new CollectingSink();
        solver.Solve(ParseCanonical(), new SolverOptions { MaximumSolutions = 1, TraceLevel = TraceLevel.Summary }, sink);
        var stop = sink.Events.FindIndex(static item => item is SearchStoppedByLimitEvent);
        var lastUncover = sink.Events.FindLastIndex(static item => item is ColumnUncoveredEvent);
        var completed = sink.Events.FindIndex(static item => item is SearchCompletedEvent);
        Assert.True(stop < lastUncover);
        Assert.True(lastUncover < completed);
    }

    private string RenderText()
    {
        using var writer = new StringWriter();
        solver.Solve(ParseCanonical(), new SolverOptions { TraceLevel = TraceLevel.Summary }, new TextTraceSink(writer));
        return writer.ToString();
    }

    private DancingLinks.Problems.ExactCoverProblem ParseCanonical() => parser.ParseFile(Path.Combine(AppContext.BaseDirectory, "TestData", "knuth-example.txt"));

    private sealed class CollectingSink : ITraceSink
    {
        internal List<DlxTraceEvent> Events { get; } = [];
        public void Write(DlxTraceEvent traceEvent) => Events.Add(traceEvent);
    }
}
