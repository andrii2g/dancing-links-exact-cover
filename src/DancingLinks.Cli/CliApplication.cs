using System.CommandLine;
using DancingLinks.Cli.Commands;
using DancingLinks.Parsing;

namespace DancingLinks.Cli;

internal static class CliApplication
{
    internal static RootCommand CreateRootCommand(TextWriter output, TextWriter error, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);
        var root = new RootCommand("Solve exact-cover problems with Knuth's Algorithm X and Dancing Links.");
        root.Subcommands.Add(SolveCommand.Create(output, error, cancellationToken));
        root.Subcommands.Add(ValidateCommand.Create(output, error));
        root.Subcommands.Add(QueensCommand.Create(output, error, cancellationToken));
        return root;
    }

    internal static int Invoke(string[] args, TextWriter output, TextWriter error, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(args);
        var parseResult = CreateRootCommand(output, error, cancellationToken).Parse(args);
        var configuration = new InvocationConfiguration
        {
            Output = output,
            Error = error,
            EnableDefaultExceptionHandler = false,
        };
        var exitCode = parseResult.Invoke(configuration);
        return parseResult.Errors.Count == 0 ? exitCode : (int)CliExitCode.InvalidArgumentsOrInput;
    }

    internal static int ExecuteSafely(Func<int> action, TextWriter error)
    {
        try
        {
            return action();
        }
        catch (OperationCanceledException)
        {
            error.WriteLine("Operation cancelled.");
            return (int)CliExitCode.Cancelled;
        }
        catch (MatrixParseException exception)
        {
            error.WriteLine(exception.Message);
            return (int)CliExitCode.InvalidArgumentsOrInput;
        }
        catch (ArgumentException exception)
        {
            error.WriteLine(exception.Message);
            return (int)CliExitCode.InvalidArgumentsOrInput;
        }
        catch (IOException exception)
        {
            error.WriteLine(exception.Message);
            return (int)CliExitCode.InvalidArgumentsOrInput;
        }
        catch (UnauthorizedAccessException exception)
        {
            error.WriteLine(exception.Message);
            return (int)CliExitCode.InvalidArgumentsOrInput;
        }
        catch (Exception exception)
        {
            error.WriteLine($"Unexpected error: {exception.Message}");
            return (int)CliExitCode.UnexpectedError;
        }
    }
}
