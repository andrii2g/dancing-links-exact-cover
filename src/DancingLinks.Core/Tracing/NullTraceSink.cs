namespace DancingLinks.Tracing;

/// <summary>Discards trace events.</summary>
public sealed class NullTraceSink : ITraceSink
{
    /// <summary>Gets the shared null sink.</summary>
    public static NullTraceSink Instance { get; } = new();

    private NullTraceSink()
    {
    }

    /// <inheritdoc />
    public void Write(DlxTraceEvent traceEvent)
    {
        ArgumentNullException.ThrowIfNull(traceEvent);
    }
}
