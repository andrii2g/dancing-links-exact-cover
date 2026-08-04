using System.CommandLine;
using DancingLinks.Cli.Output;
using DancingLinks.Parsing;
using DancingLinks.Problems;
using DancingLinks.Solving;

namespace DancingLinks.Cli.Commands;

internal static class SolveCommand
{
    internal static Command Create(TextWriter output, TextWriter error, CancellationToken cancellationToken)
    {
        var file = new Argument<string>("matrix-file") { Description = "Readable binary matrix file." };
        var solverOptions = new SolverCommandOptions();
        var command = new Command("solve", "Solve a binary exact-cover matrix.");
        command.Arguments.Add(file);
        solverOptions.AddTo(command);
        command.SetAction(result => CliApplication.ExecuteSafely(
            () => Execute(result.GetValue(file)!, result, solverOptions, output, error, cancellationToken),
            error));
        return command;
    }

    private static int Execute(
        string path,
        ParseResult parseResult,
        SolverCommandOptions commandOptions,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken)
    {
        if (!commandOptions.TryCreate(parseResult, cancellationToken, error, out var options, out var tracePath))
        {
            return (int)CliExitCode.InvalidArgumentsOrInput;
        }
        if (!File.Exists(path) || (File.GetAttributes(path) & FileAttributes.Directory) != 0)
        {
            error.WriteLine($"Matrix file not found or not a regular file: {path}");
            return (int)CliExitCode.InvalidArgumentsOrInput;
        }

        var problem = new BinaryMatrixParser().ParseFile(path);
        var validation = ExactCoverProblemValidator.Validate(problem);
        DiagnosticTextWriter.WriteWarnings(error, validation);
        WriteProblemHeader(output, problem);
        using var trace = TraceOutputSession.Create(options.TraceLevel, tracePath, error);
        var result = new DancingLinksSolver().Solve(problem, options, trace.Sink);
        SolutionTextWriter.Write(output, result);
        StatisticsTextWriter.Write(output, result.Statistics);
        trace.AppendStatistics(result.Statistics);
        return result.Solutions.Count == 0 ? (int)CliExitCode.NoSolution : (int)CliExitCode.Success;
    }

    private static void WriteProblemHeader(TextWriter output, ExactCoverProblem problem)
    {
        var primary = problem.Columns.Count(static column => column.Kind == ColumnKind.Primary);
        output.WriteLine("Problem");
        output.WriteLine($"  Columns: {primary} primary, {problem.Columns.Count - primary} secondary");
        output.WriteLine($"  Rows: {problem.Rows.Count}");
        output.WriteLine();
    }
}
