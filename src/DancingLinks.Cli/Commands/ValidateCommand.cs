using System.CommandLine;
using DancingLinks.Cli.Output;
using DancingLinks.Parsing;
using DancingLinks.Problems;

namespace DancingLinks.Cli.Commands;

internal static class ValidateCommand
{
    internal static Command Create(TextWriter output, TextWriter error)
    {
        var file = new Argument<string>("matrix-file") { Description = "Readable binary matrix file." };
        var command = new Command("validate", "Parse and validate a binary exact-cover matrix without solving it.");
        command.Arguments.Add(file);
        command.SetAction(result => CliApplication.ExecuteSafely(() => Execute(result.GetValue(file)!, output, error), error));
        return command;
    }

    private static int Execute(string path, TextWriter output, TextWriter error)
    {
        if (!File.Exists(path) || (File.GetAttributes(path) & FileAttributes.Directory) != 0)
        {
            error.WriteLine($"Matrix file not found or not a regular file: {path}");
            return (int)CliExitCode.InvalidArgumentsOrInput;
        }

        var problem = new BinaryMatrixParser().ParseFile(path);
        var validation = ExactCoverProblemValidator.Validate(problem);
        if (!validation.IsValid)
        {
            foreach (var diagnostic in validation.Diagnostics.Where(static item => item.Severity == ProblemDiagnosticSeverity.Error))
            {
                error.WriteLine($"{diagnostic.Code}: {diagnostic.Message}");
            }
            return (int)CliExitCode.InvalidArgumentsOrInput;
        }

        var primary = problem.Columns.Count(static column => column.Kind == ColumnKind.Primary);
        output.WriteLine("Valid exact-cover matrix.");
        output.WriteLine($"Columns: {primary} primary, {problem.Columns.Count - primary} secondary");
        output.WriteLine($"Rows: {problem.Rows.Count}");
        DiagnosticTextWriter.WriteWarnings(output, validation);
        return (int)CliExitCode.Success;
    }
}
