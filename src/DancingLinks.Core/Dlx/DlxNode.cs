namespace DancingLinks.Dlx;

internal class DlxNode
{
    internal DlxNode()
    {
        Left = this;
        Right = this;
        Up = this;
        Down = this;
        Column = null!;
    }

    internal DlxNode Left { get; set; }

    internal DlxNode Right { get; set; }

    internal DlxNode Up { get; set; }

    internal DlxNode Down { get; set; }

    internal DlxColumnHeader Column { get; set; }

    internal int RowIndex { get; set; } = -1;
}
