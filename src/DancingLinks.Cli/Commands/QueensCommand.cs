using System.CommandLine;
using DancingLinks.Adapters.NQueens;
using DancingLinks.Cli.Output;
using DancingLinks.Problems;
using DancingLinks.Solving;

namespace DancingLinks.Cli.Commands;

internal static class QueensCommand
{
    internal static Command Create(TextWriter output, TextWriter error, CancellationToken cancellationToken)
    {
        var size = new Argument<int>("size") { Description = "Board size greater than zero." };
        var render = new Option<bool>("--render") { Description = "Render solution boards." };
        var solverOptions = new SolverCommandOptions();
        var command = new Command("queens", "Solve the N-Queens problem through generalized exact cover.");
        command.Arguments.Add(size);
        command.Options.Add(render);
        solverOptions.AddTo(command);
        command.SetAction(result => CliApplication.ExecuteSafely(
            () => Execute(result.GetValue(size), result.GetValue(render), result, solverOptions, output, error, cancellationToken),
            error));
        return command;
    }

    private static int Execute(
        int size,
        bool render,
        ParseResult parseResult,
        SolverCommandOptions commandOptions,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken)
    {
        if (size <= 0)
        {
            error.WriteLine("The N-Queens size must be greater than zero.");
            return (int)CliExitCode.InvalidArgumentsOrInput;
        }
        if (!commandOptions.TryCreate(parseResult, cancellationToken, error, out var options, out var tracePath))
        {
            return (int)CliExitCode.InvalidArgumentsOrInput;
        }

        var problem = NQueensProblemFactory.Create(size);
        var primary = problem.Columns.Count(static column => column.Kind == ColumnKind.Primary);
        output.WriteLine($"N-Queens: {size}");
        output.WriteLine($"Exact-cover columns: {problem.Columns.Count}");
        output.WriteLine($"  Primary: {primary}");
        output.WriteLine($"  Secondary: {problem.Columns.Count - primary}");
        output.WriteLine($"Candidate rows: {problem.Rows.Count}");
        output.WriteLine();

        using var trace = TraceOutputSession.Create(options.TraceLevel, tracePath, error);
        var result = new DancingLinksSolver().Solve(problem, options, trace.Sink);
        if (render)
        {
            WriteBoards(output, problem, result);
        }
        else
        {
            SolutionTextWriter.Write(output, result);
        }
        StatisticsTextWriter.Write(output, result.Statistics);
        trace.AppendStatistics(result.Statistics);
        return result.Solutions.Count == 0 ? (int)CliExitCode.NoSolution : (int)CliExitCode.Success;
    }

    private static void WriteBoards(TextWriter output, ExactCoverProblem problem, SolveResult result)
    {
        if (result.Solutions.Count == 0)
        {
            output.WriteLine("No exact cover found.");
            output.WriteLine();
            return;
        }
        foreach (var solution in result.Solutions)
        {
            var placements = NQueensSolutionMapper.Map(problem, solution);
            output.WriteLine($"Solution {solution.Number}");
            output.WriteLine();
            output.WriteLine(NQueensBoardRenderer.Render(placements.Count, placements));
            output.WriteLine();
            output.WriteLine($"Rows: {string.Join(", ", solution.Rows.Select(static row => row.Name))}");
            output.WriteLine();
        }
    }
}
