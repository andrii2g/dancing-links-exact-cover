namespace DancingLinks.Cli;

internal enum CliExitCode
{
    Success = 0,
    UnexpectedError = 1,
    InvalidArgumentsOrInput = 2,
    NoSolution = 3,
    Cancelled = 130,
}
