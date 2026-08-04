namespace DancingLinks.Dlx;

internal static class DlxOperations
{
    internal static void Cover(DlxColumnHeader column, IDlxMutationObserver? observer = null)
    {
        column.Right.Left = column.Left;
        column.Left.Right = column.Right;
        observer?.ColumnCovered(column);

        for (var row = column.Down; !ReferenceEquals(row, column); row = row.Down)
        {
            for (var node = row.Right; !ReferenceEquals(node, row); node = node.Right)
            {
                node.Down.Up = node.Up;
                node.Up.Down = node.Down;
                node.Column.Size--;
                observer?.NodeRemoved(node);
            }
        }
    }

    internal static void Uncover(DlxColumnHeader column, IDlxMutationObserver? observer = null)
    {
        for (var row = column.Up; !ReferenceEquals(row, column); row = row.Up)
        {
            for (var node = row.Left; !ReferenceEquals(node, row); node = node.Left)
            {
                node.Column.Size++;
                node.Down.Up = node;
                node.Up.Down = node;
                observer?.NodeRestored(node);
            }
        }

        column.Right.Left = column;
        column.Left.Right = column;
        observer?.ColumnUncovered(column);
    }
}
