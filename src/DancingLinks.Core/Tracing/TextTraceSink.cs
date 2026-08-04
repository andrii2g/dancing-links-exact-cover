using System.Globalization;

namespace DancingLinks.Tracing;

/// <summary>Formats trace events as deterministic plain text.</summary>
public sealed class TextTraceSink : ITraceSink
{
    private readonly TextWriter writer;

    /// <summary>Initializes a text sink.</summary>
    public TextTraceSink(TextWriter writer)
    {
        this.writer = writer ?? throw new ArgumentNullException(nameof(writer));
    }

    /// <inheritdoc />
    public void Write(DlxTraceEvent traceEvent)
    {
        ArgumentNullException.ThrowIfNull(traceEvent);
        var indent = new string(' ', traceEvent.Depth * 2);
        writer.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"{traceEvent.Sequence:000000} [depth {traceEvent.Depth}] {indent}{Describe(traceEvent)}"));
    }

    private static string Describe(DlxTraceEvent value) => value switch
    {
        SearchStartedEvent item => $"search started: primary={item.PrimaryColumns}, secondary={item.SecondaryColumns}, rows={item.Rows}",
        ColumnSelectedEvent item => $"choose column {item.ColumnName} (active rows: {item.ActiveRows}, strategy: {item.Strategy.ToString().ToLowerInvariant()})",
        ColumnCoveredEvent item => $"cover {item.Kind.ToString().ToLowerInvariant()} column {item.ColumnName}",
        RowSelectedEvent item => $"choose row {item.RowName}",
        NodeRemovedEvent item => $"remove node row={item.RowName}, column={item.ColumnName}",
        DeadEndEvent item => $"dead end: column {item.ColumnName} has no active rows",
        SolutionFoundEvent item => $"solution {item.SolutionNumber}: {string.Join(", ", item.RowNames)}",
        NodeRestoredEvent item => $"restore node row={item.RowName}, column={item.ColumnName}",
        RowBacktrackedEvent item => $"backtrack row {item.RowName}",
        ColumnUncoveredEvent item => $"uncover {item.Kind.ToString().ToLowerInvariant()} column {item.ColumnName}",
        SearchStoppedByLimitEvent item => $"search stopped: maximum solutions={item.MaximumSolutions}",
        SearchCompletedEvent item => $"search completed: solutions={item.SolutionsFound}, recursive-calls={item.RecursiveCalls}",
        _ => throw new ArgumentOutOfRangeException(nameof(value)),
    };
}
