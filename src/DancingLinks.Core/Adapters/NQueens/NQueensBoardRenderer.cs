namespace DancingLinks.Adapters.NQueens;

/// <summary>Renders and validates N-Queens placements as a text board.</summary>
public static class NQueensBoardRenderer
{
    /// <summary>Renders a complete, nonattacking placement.</summary>
    public static string Render(int size, IReadOnlyList<QueenPlacement> placements)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        ArgumentNullException.ThrowIfNull(placements);
        if (placements.Count != size)
        {
            throw new ArgumentException($"Exactly {size} placements are required.", nameof(placements));
        }

        var occupied = new bool[size, size];
        var rows = new HashSet<int>();
        var columns = new HashSet<int>();
        var descending = new HashSet<int>();
        var ascending = new HashSet<int>();
        foreach (var placement in placements)
        {
            if (placement.Row < 0 || placement.Row >= size || placement.Column < 0 || placement.Column >= size)
            {
                throw new ArgumentOutOfRangeException(nameof(placements), placement, "A placement is outside the board.");
            }

            if (!rows.Add(placement.Row) || !columns.Add(placement.Column) ||
                !descending.Add(placement.Row - placement.Column) || !ascending.Add(placement.Row + placement.Column))
            {
                throw new ArgumentException("Placements contain duplicate or attacking queens.", nameof(placements));
            }
            occupied[placement.Row, placement.Column] = true;
        }

        var lines = new string[size];
        for (var row = 0; row < size; row++)
        {
            var cells = new string[size];
            for (var column = 0; column < size; column++)
            {
                cells[column] = occupied[row, column] ? "Q" : ".";
            }
            lines[row] = string.Join(' ', cells);
        }
        return string.Join(Environment.NewLine, lines);
    }
}
