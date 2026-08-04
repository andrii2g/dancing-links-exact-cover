using System.Collections.ObjectModel;

namespace DancingLinks.Problems;

/// <summary>Describes a named candidate and the columns it covers.</summary>
public sealed record ExactCoverRow
{
    /// <summary>Initializes a row.</summary>
    public ExactCoverRow(string name, IReadOnlyList<int> columnIndexes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(columnIndexes);
        var copy = new int[columnIndexes.Count];
        var seen = new HashSet<int>();
        for (var index = 0; index < copy.Length; index++)
        {
            var columnIndex = columnIndexes[index];
            if (columnIndex < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(columnIndexes), columnIndex, "Column indexes cannot be negative.");
            }

            if (!seen.Add(columnIndex))
            {
                throw new ArgumentException($"Column index {columnIndex} occurs more than once.", nameof(columnIndexes));
            }

            copy[index] = columnIndex;
        }

        Array.Sort(copy);
        Name = name;
        ColumnIndexes = new ReadOnlyCollection<int>(copy);
    }

    /// <summary>Gets the row name.</summary>
    public string Name { get; }

    /// <summary>Gets sorted covered column indexes.</summary>
    public IReadOnlyList<int> ColumnIndexes { get; }
}
