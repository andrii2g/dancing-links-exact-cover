namespace DancingLinks.Dlx;

internal sealed class DlxStructureFingerprint
{
    private readonly IReadOnlyList<Entry> entries;

    private DlxStructureFingerprint(IReadOnlyList<Entry> entries)
    {
        this.entries = entries;
    }

    internal static DlxStructureFingerprint Capture(DlxMatrix matrix)
    {
        var entries = new List<Entry>(matrix.DataNodes.Count + matrix.Columns.Count + 1)
        {
            Entry.Create(matrix.Root),
        };
        entries.AddRange(matrix.Columns.Select(static node => Entry.Create(node)));
        entries.AddRange(matrix.DataNodes.Select(static node => Entry.Create(node)));
        return new DlxStructureFingerprint(entries);
    }

    internal void AssertMatches(DlxMatrix matrix)
    {
        var current = Capture(matrix).entries;
        if (current.Count != entries.Count)
        {
            throw new InvalidOperationException("The DLX object count changed.");
        }

        for (var index = 0; index < entries.Count; index++)
        {
            if (!entries[index].Matches(current[index]))
            {
                throw new InvalidOperationException($"DLX structure differs at fingerprint entry {index}.");
            }
        }
    }

    private sealed record Entry(
        DlxNode Node,
        DlxNode Left,
        DlxNode Right,
        DlxNode Up,
        DlxNode Down,
        DlxColumnHeader? Column,
        int RowIndex,
        int? Size)
    {
        internal static Entry Create(DlxNode node) => new(
            node,
            node.Left,
            node.Right,
            node.Up,
            node.Down,
            node.Column,
            node.RowIndex,
            (node as DlxColumnHeader)?.Size);

        internal bool Matches(Entry other) =>
            ReferenceEquals(Node, other.Node) &&
            ReferenceEquals(Left, other.Left) &&
            ReferenceEquals(Right, other.Right) &&
            ReferenceEquals(Up, other.Up) &&
            ReferenceEquals(Down, other.Down) &&
            ReferenceEquals(Column, other.Column) &&
            RowIndex == other.RowIndex &&
            Size == other.Size;
    }
}
