using System.Collections.ObjectModel;

namespace DancingLinks.Problems;

/// <summary>The immutable result of problem validation.</summary>
public sealed record ProblemValidationResult
{
    /// <summary>Initializes a result.</summary>
    public ProblemValidationResult(IReadOnlyList<ProblemDiagnostic> diagnostics)
    {
        ArgumentNullException.ThrowIfNull(diagnostics);
        var copy = new ProblemDiagnostic[diagnostics.Count];
        for (var index = 0; index < copy.Length; index++)
        {
            copy[index] = diagnostics[index]
                ?? throw new ArgumentException("Diagnostics cannot contain null elements.", nameof(diagnostics));
        }

        Diagnostics = new ReadOnlyCollection<ProblemDiagnostic>(copy);
        IsValid = !copy.Any(static item => item.Severity == ProblemDiagnosticSeverity.Error);
        HasWarnings = copy.Any(static item => item.Severity == ProblemDiagnosticSeverity.Warning);
    }

    /// <summary>Gets diagnostics in stable order.</summary>
    public IReadOnlyList<ProblemDiagnostic> Diagnostics { get; }

    /// <summary>Gets whether the problem has no errors.</summary>
    public bool IsValid { get; }

    /// <summary>Gets whether warnings are present.</summary>
    public bool HasWarnings { get; }
}
