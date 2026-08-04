namespace DancingLinks.Problems;

/// <summary>Identifies whether an exact-cover constraint is required or optional.</summary>
public enum ColumnKind
{
    /// <summary>The constraint must be covered exactly once.</summary>
    Primary,

    /// <summary>The constraint may be covered at most once.</summary>
    Secondary,
}
