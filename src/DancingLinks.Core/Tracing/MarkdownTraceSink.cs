namespace DancingLinks.Tracing;

/// <summary>Formats trace events as a Markdown table.</summary>
public sealed class MarkdownTraceSink : ITraceSink
{
    private readonly TextWriter writer;

    /// <summary>Initializes a Markdown sink and writes its heading.</summary>
    public MarkdownTraceSink(TextWriter writer)
    {
        this.writer = writer ?? throw new ArgumentNullException(nameof(writer));
        writer.WriteLine("# Dancing Links trace");
        writer.WriteLine();
        writer.WriteLine("## Search");
        writer.WriteLine();
        writer.WriteLine("| Seq | Depth | Event | Details |");
        writer.WriteLine("|---:|---:|---|---|");
    }

    /// <inheritdoc />
    public void Write(DlxTraceEvent traceEvent)
    {
        ArgumentNullException.ThrowIfNull(traceEvent);
        var (name, details) = Describe(traceEvent);
        writer.WriteLine($"| {traceEvent.Sequence} | {traceEvent.Depth} | {name} | {details} |");
    }

    private static (string Name, string Details) Describe(DlxTraceEvent value) => value switch
    {
        SearchStartedEvent item => ("Search started", $"primary={item.PrimaryColumns}; secondary={item.SecondaryColumns}; rows={item.Rows}"),
        ColumnSelectedEvent item => ("Column selected", $"`{item.ColumnName}`; active rows={item.ActiveRows}; strategy={item.Strategy.ToString().ToLowerInvariant()}"),
        ColumnCoveredEvent item => ("Column covered", $"`{item.ColumnName}`; kind={item.Kind.ToString().ToLowerInvariant()}"),
        RowSelectedEvent item => ("Row selected", $"`{item.RowName}`"),
        NodeRemovedEvent item => ("Node removed", $"row=`{item.RowName}`; column=`{item.ColumnName}`"),
        DeadEndEvent item => ("Dead end", $"`{item.ColumnName}`"),
        SolutionFoundEvent item => ("Solution found", $"{item.SolutionNumber}: {string.Join(", ", item.RowNames.Select(static name => $"`{name}`"))}"),
        NodeRestoredEvent item => ("Node restored", $"row=`{item.RowName}`; column=`{item.ColumnName}`"),
        RowBacktrackedEvent item => ("Row backtracked", $"`{item.RowName}`"),
        ColumnUncoveredEvent item => ("Column uncovered", $"`{item.ColumnName}`; kind={item.Kind.ToString().ToLowerInvariant()}"),
        SearchStoppedByLimitEvent item => ("Search stopped", $"maximum solutions={item.MaximumSolutions}"),
        SearchCompletedEvent item => ("Search completed", $"solutions={item.SolutionsFound}; recursive calls={item.RecursiveCalls}"),
        _ => throw new ArgumentOutOfRangeException(nameof(value)),
    };
}
