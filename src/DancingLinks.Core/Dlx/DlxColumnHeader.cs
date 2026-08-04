using DancingLinks.Problems;

namespace DancingLinks.Dlx;

internal sealed class DlxColumnHeader : DlxNode
{
    internal DlxColumnHeader(string name, int columnIndex, ColumnKind kind)
    {
        Name = name;
        ColumnIndex = columnIndex;
        Kind = kind;
        Column = this;
    }

    internal string Name { get; }

    internal int ColumnIndex { get; }

    internal int Size { get; set; }

    internal ColumnKind Kind { get; }
}
