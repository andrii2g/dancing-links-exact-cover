namespace DancingLinks.Parsing;

/// <summary>Controls binary matrix parsing.</summary>
public sealed record MatrixParserOptions
{
    /// <summary>Gets whether at least one row is required.</summary>
    public bool RequireRows { get; init; } = true;
}
