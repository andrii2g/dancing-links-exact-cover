using System.CommandLine;
using DancingLinks.Solving;
using DancingLinks.Tracing;

namespace DancingLinks.Cli.Commands;

internal sealed class SolverCommandOptions
{
    internal Option<bool> First { get; } = new("--first") { Description = "Stop after the first solution." };
    internal Option<int?> MaximumSolutions { get; } = new("--max-solutions") { Description = "Stop after this many solutions." };
    internal Option<string> Heuristic { get; } = new("--heuristic") { Description = "Column heuristic: smallest or first.", DefaultValueFactory = _ => "smallest" };
    internal Option<string> Trace { get; } = new("--trace") { Description = "Trace level: none, summary, or detailed.", DefaultValueFactory = _ => "none" };
    internal Option<string?> TraceOutput { get; } = new("--trace-output") { Description = "Trace file to overwrite; .md selects Markdown." };
    internal Option<bool> ValidateStructure { get; } = new("--validate-structure") { Description = "Validate DLX links before and after search." };

    internal void AddTo(Command command)
    {
        command.Options.Add(First);
        command.Options.Add(MaximumSolutions);
        command.Options.Add(Heuristic);
        command.Options.Add(Trace);
        command.Options.Add(TraceOutput);
        command.Options.Add(ValidateStructure);
    }

    internal bool TryCreate(ParseResult result, CancellationToken cancellationToken, TextWriter error, out SolverOptions options, out string? tracePath)
    {
        var first = result.GetValue(First);
        var maximum = result.GetValue(MaximumSolutions);
        tracePath = result.GetValue(TraceOutput);
        options = new SolverOptions();
        if (first && maximum is not null)
        {
            error.WriteLine("Options --first and --max-solutions cannot be used together.");
            return false;
        }
        if (maximum is <= 0)
        {
            error.WriteLine("Option --max-solutions must be greater than zero.");
            return false;
        }
        if (!TryParseHeuristic(result.GetValue(Heuristic), out var heuristic))
        {
            error.WriteLine("Option --heuristic must be 'smallest' or 'first'.");
            return false;
        }
        if (!TryParseTrace(result.GetValue(Trace), out var traceLevel))
        {
            error.WriteLine("Option --trace must be 'none', 'summary', or 'detailed'.");
            return false;
        }
        if (traceLevel == TraceLevel.None && !string.IsNullOrWhiteSpace(tracePath))
        {
            error.WriteLine("Option --trace-output requires --trace summary or --trace detailed.");
            return false;
        }

        options = new SolverOptions
        {
            MaximumSolutions = first ? 1 : maximum,
            ColumnSelection = heuristic,
            TraceLevel = traceLevel,
            ValidateStructureBeforeAndAfterSearch = result.GetValue(ValidateStructure),
            CancellationToken = cancellationToken,
        };
        return true;
    }

    private static bool TryParseHeuristic(string? value, out ColumnSelectionStrategy strategy)
    {
        strategy = value?.ToLowerInvariant() switch
        {
            "smallest" => ColumnSelectionStrategy.Smallest,
            "first" => ColumnSelectionStrategy.First,
            _ => (ColumnSelectionStrategy)(-1),
        };
        return Enum.IsDefined(strategy);
    }

    private static bool TryParseTrace(string? value, out TraceLevel traceLevel)
    {
        traceLevel = value?.ToLowerInvariant() switch
        {
            "none" => TraceLevel.None,
            "summary" => TraceLevel.Summary,
            "detailed" => TraceLevel.Detailed,
            _ => (TraceLevel)(-1),
        };
        return Enum.IsDefined(traceLevel);
    }
}
