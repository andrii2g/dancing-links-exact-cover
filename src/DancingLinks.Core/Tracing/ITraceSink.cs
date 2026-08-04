namespace DancingLinks.Tracing;

/// <summary>Receives structured solver events synchronously.</summary>
public interface ITraceSink
{
    /// <summary>Writes one event.</summary>
    void Write(DlxTraceEvent traceEvent);
}
