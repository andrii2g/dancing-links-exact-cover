using System.Collections.ObjectModel;
using DancingLinks.Problems;

namespace DancingLinks.Solving;

/// <summary>An immutable exact cover in recursive selection order.</summary>
public sealed record ExactCoverSolution
{
    /// <summary>Initializes a numbered solution.</summary>
    public ExactCoverSolution(int number, IReadOnlyList<ExactCoverRow> rows)
    {
        if (number <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(number));
        }
        ArgumentNullException.ThrowIfNull(rows);
        Rows = new ReadOnlyCollection<ExactCoverRow>(rows.ToArray());
        Number = number;
    }

    /// <summary>Gets the one-based solution number.</summary>
    public int Number { get; }

    /// <summary>Gets selected rows.</summary>
    public IReadOnlyList<ExactCoverRow> Rows { get; }
}
