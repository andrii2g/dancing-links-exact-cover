namespace DancingLinks.Problems;

/// <summary>A stable validation diagnostic.</summary>
public sealed record ProblemDiagnostic(string Code, ProblemDiagnosticSeverity Severity, string Message, string? Subject = null);
