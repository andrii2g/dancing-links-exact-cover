using DancingLinks.Problems;

namespace DancingLinks.Cli.Output;

internal static class DiagnosticTextWriter
{
    internal static void WriteWarnings(TextWriter writer, ProblemValidationResult validation)
    {
        var warnings = validation.Diagnostics.Where(static item => item.Severity == ProblemDiagnosticSeverity.Warning).ToArray();
        if (warnings.Length == 0)
        {
            return;
        }
        writer.WriteLine();
        writer.WriteLine("Warnings:");
        foreach (var warning in warnings)
        {
            writer.WriteLine($"  {warning.Code}: {warning.Message}");
        }
    }
}
