using System.Collections.ObjectModel;
using DancingLinks.Problems;
using DancingLinks.Solving;

namespace DancingLinks.Adapters.NQueens;

/// <summary>Maps stable N-Queens candidate indexes back to coordinates.</summary>
public static class NQueensSolutionMapper
{
    /// <summary>Maps and validates a solution produced for an N-Queens factory problem.</summary>
    public static IReadOnlyList<QueenPlacement> Map(ExactCoverProblem problem, ExactCoverSolution solution)
    {
        ArgumentNullException.ThrowIfNull(problem);
        ArgumentNullException.ThrowIfNull(solution);
        var size = InferSize(problem);
        if (solution.Rows.Count != size)
        {
            throw new ArgumentException($"An N-Queens solution must contain exactly {size} placements.", nameof(solution));
        }

        var placements = new QueenPlacement[size];
        var usedRows = new bool[size];
        for (var index = 0; index < solution.Rows.Count; index++)
        {
            var problemRowIndex = IndexOfReference(problem.Rows, solution.Rows[index]);
            if (problemRowIndex < 0)
            {
                throw new ArgumentException("The solution contains a row that does not belong to the problem.", nameof(solution));
            }

            var placement = new QueenPlacement(problemRowIndex / size, problemRowIndex % size);
            if (usedRows[placement.Row])
            {
                throw new ArgumentException($"The solution contains multiple placements in row {placement.Row}.", nameof(solution));
            }

            usedRows[placement.Row] = true;
            placements[index] = placement;
        }

        return new ReadOnlyCollection<QueenPlacement>(placements);
    }

    private static int InferSize(ExactCoverProblem problem)
    {
        var candidate = (problem.Columns.Count + 2) / 6;
        if (candidate <= 0 || problem.Columns.Count != (6 * candidate) - 2 || problem.Rows.Count != candidate * candidate)
        {
            throw new ArgumentException("The problem does not have the N-Queens factory shape.", nameof(problem));
        }
        return candidate;
    }

    private static int IndexOfReference(IReadOnlyList<ExactCoverRow> rows, ExactCoverRow target)
    {
        for (var index = 0; index < rows.Count; index++)
        {
            if (ReferenceEquals(rows[index], target))
            {
                return index;
            }
        }
        return -1;
    }
}
