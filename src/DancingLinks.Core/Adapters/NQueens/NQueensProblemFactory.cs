using DancingLinks.Problems;

namespace DancingLinks.Adapters.NQueens;

/// <summary>Creates generalized exact-cover encodings of N-Queens.</summary>
public static class NQueensProblemFactory
{
    /// <summary>Creates the deterministic encoding for a positive board size.</summary>
    public static ExactCoverProblem Create(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        var diagonalCount = checked((2 * size) - 1);
        var columns = new List<ExactCoverColumn>(checked((6 * size) - 2));
        for (var index = 0; index < size; index++)
        {
            columns.Add(new ExactCoverColumn($"row:{index}"));
        }
        for (var index = 0; index < size; index++)
        {
            columns.Add(new ExactCoverColumn($"column:{index}"));
        }
        for (var index = 0; index < diagonalCount; index++)
        {
            columns.Add(new ExactCoverColumn($"descending:{index}", ColumnKind.Secondary));
        }
        for (var index = 0; index < diagonalCount; index++)
        {
            columns.Add(new ExactCoverColumn($"ascending:{index}", ColumnKind.Secondary));
        }

        var rows = new List<ExactCoverRow>(checked(size * size));
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                var descending = row - column + size - 1;
                var ascending = row + column;
                rows.Add(new ExactCoverRow(
                    $"Q({row},{column})",
                    [
                        row,
                        size + column,
                        (2 * size) + descending,
                        (2 * size) + diagonalCount + ascending,
                    ]));
            }
        }

        return new ExactCoverProblem(columns, rows);
    }
}
