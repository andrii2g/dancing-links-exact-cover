using System.Collections.ObjectModel;

namespace DancingLinks.Problems;

/// <summary>An immutable generalized exact-cover problem.</summary>
public sealed record ExactCoverProblem
{
    /// <summary>Initializes a problem from ordered columns and rows.</summary>
    public ExactCoverProblem(IReadOnlyList<ExactCoverColumn> columns, IReadOnlyList<ExactCoverRow> rows)
    {
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(rows);
        if (columns.Count == 0)
        {
            throw new ArgumentException("At least one column is required.", nameof(columns));
        }

        var columnCopy = new ExactCoverColumn[columns.Count];
        for (var index = 0; index < columnCopy.Length; index++)
        {
            columnCopy[index] = columns[index]
                ?? throw new ArgumentException("Columns cannot contain null elements.", nameof(columns));
        }

        var rowCopy = new ExactCoverRow[rows.Count];
        for (var index = 0; index < rowCopy.Length; index++)
        {
            var row = rows[index]
                ?? throw new ArgumentException("Rows cannot contain null elements.", nameof(rows));
            foreach (var columnIndex in row.ColumnIndexes)
            {
                if (columnIndex >= columnCopy.Length)
                {
                    throw new ArgumentOutOfRangeException(nameof(rows), columnIndex, $"Row '{row.Name}' refers to a missing column.");
                }
            }

            rowCopy[index] = row;
        }

        Columns = new ReadOnlyCollection<ExactCoverColumn>(columnCopy);
        Rows = new ReadOnlyCollection<ExactCoverRow>(rowCopy);
    }

    /// <summary>Gets columns in declaration order.</summary>
    public IReadOnlyList<ExactCoverColumn> Columns { get; }

    /// <summary>Gets rows in declaration order.</summary>
    public IReadOnlyList<ExactCoverRow> Rows { get; }
}
