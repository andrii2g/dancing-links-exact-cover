namespace DancingLinks.Problems;

/// <summary>Describes a named exact-cover constraint.</summary>
public sealed record ExactCoverColumn
{
    /// <summary>Initializes a column.</summary>
    public ExactCoverColumn(string name, ColumnKind kind = ColumnKind.Primary)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
        Kind = kind;
    }

    /// <summary>Gets the column name.</summary>
    public string Name { get; }

    /// <summary>Gets the constraint kind.</summary>
    public ColumnKind Kind { get; }
}
