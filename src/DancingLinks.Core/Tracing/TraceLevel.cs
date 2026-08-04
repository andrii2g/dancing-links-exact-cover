namespace DancingLinks.Tracing;

/// <summary>Controls structured solver trace detail.</summary>
public enum TraceLevel
{
    /// <summary>Emit no events.</summary>
    None,

    /// <summary>Emit logical search and column mutation events.</summary>
    Summary,

    /// <summary>Also emit individual data-node mutations.</summary>
    Detailed,
}
