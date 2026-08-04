namespace DancingLinks.Solving;

/// <summary>Selects the active primary constraint used for branching.</summary>
public enum ColumnSelectionStrategy
{
    /// <summary>Select the active primary column with the fewest rows.</summary>
    Smallest,

    /// <summary>Select the first active primary column.</summary>
    First,
}
