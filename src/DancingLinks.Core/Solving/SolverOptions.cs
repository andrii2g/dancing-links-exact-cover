using DancingLinks.Tracing;

namespace DancingLinks.Solving;

/// <summary>Controls a single solver search.</summary>
public sealed record SolverOptions
{
    /// <summary>Gets the optional maximum number of solutions.</summary>
    public int? MaximumSolutions { get; init; }

    /// <summary>Gets the column-selection strategy.</summary>
    public ColumnSelectionStrategy ColumnSelection { get; init; } = ColumnSelectionStrategy.Smallest;

    /// <summary>Gets the trace detail level.</summary>
    public TraceLevel TraceLevel { get; init; } = TraceLevel.None;

    /// <summary>Gets whether expensive structure checks run before and after search.</summary>
    public bool ValidateStructureBeforeAndAfterSearch { get; init; }

    /// <summary>Gets the cancellation token.</summary>
    public CancellationToken CancellationToken { get; init; }
}
