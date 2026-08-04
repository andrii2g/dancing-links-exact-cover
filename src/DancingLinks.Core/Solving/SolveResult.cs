using System.Collections.ObjectModel;

namespace DancingLinks.Solving;

/// <summary>The immutable result of a completed search.</summary>
public sealed record SolveResult
{
    internal SolveResult(IReadOnlyList<ExactCoverSolution> solutions, SolverStatistics statistics, bool stoppedBySolutionLimit)
    {
        Solutions = new ReadOnlyCollection<ExactCoverSolution>(solutions.ToArray());
        Statistics = statistics;
        StoppedBySolutionLimit = stoppedBySolutionLimit;
    }

    /// <summary>Gets solutions in deterministic enumeration order.</summary>
    public IReadOnlyList<ExactCoverSolution> Solutions { get; }

    /// <summary>Gets search statistics.</summary>
    public SolverStatistics Statistics { get; }

    /// <summary>Gets whether enumeration stopped immediately at its configured limit.</summary>
    public bool StoppedBySolutionLimit { get; }
}
