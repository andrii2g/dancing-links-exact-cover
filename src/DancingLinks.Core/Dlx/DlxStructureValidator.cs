using DancingLinks.Problems;

namespace DancingLinks.Dlx;

internal static class DlxStructureValidator
{
    internal static void Validate(DlxMatrix matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var limit = matrix.DataNodes.Count + matrix.Columns.Count + 2;
        EnsureHorizontalSymmetry(matrix.Root);

        var activeHeaders = new HashSet<DlxNode>(ReferenceEqualityComparer.Instance);
        var horizontalSteps = 0;
        for (var node = matrix.Root.Right; !ReferenceEquals(node, matrix.Root); node = node.Right)
        {
            if (++horizontalSteps > limit || !activeHeaders.Add(node))
            {
                throw new InvalidOperationException("The root header ring is not circular.");
            }

            EnsureHorizontalSymmetry(node);
            if (node is not DlxColumnHeader header || header.Kind != ColumnKind.Primary)
            {
                throw new InvalidOperationException("Only primary column headers may occur in the root ring.");
            }
        }

        foreach (var column in matrix.Columns)
        {
            EnsureHorizontalSymmetry(column);
            EnsureVerticalSymmetry(column);
            if (column.Kind == ColumnKind.Primary && !activeHeaders.Contains(column))
            {
                throw new InvalidOperationException($"Primary column '{column.Name}' is missing from the root ring.");
            }

            if (column.Kind == ColumnKind.Secondary && activeHeaders.Contains(column))
            {
                throw new InvalidOperationException($"Secondary column '{column.Name}' appears in the root ring.");
            }

            var count = 0;
            var visited = new HashSet<DlxNode>(ReferenceEqualityComparer.Instance);
            for (var node = column.Down; !ReferenceEquals(node, column); node = node.Down)
            {
                if (++count > limit || !visited.Add(node))
                {
                    throw new InvalidOperationException($"Column '{column.Name}' is not circular.");
                }

                EnsureVerticalSymmetry(node);
                if (!ReferenceEquals(node.Column, column))
                {
                    throw new InvalidOperationException($"A node in column '{column.Name}' points to another header.");
                }
            }

            if (count != column.Size)
            {
                throw new InvalidOperationException($"Column '{column.Name}' size is {column.Size}, but {count} active nodes were found.");
            }
        }

        foreach (var rowHead in matrix.RowHeads)
        {
            var count = 0;
            var visited = new HashSet<DlxNode>(ReferenceEqualityComparer.Instance);
            var node = rowHead;
            do
            {
                if (++count > limit || !visited.Add(node))
                {
                    throw new InvalidOperationException("A row is not circular.");
                }

                EnsureHorizontalSymmetry(node);
                EnsureVerticalSymmetry(node);
                if (node.RowIndex != rowHead.RowIndex)
                {
                    throw new InvalidOperationException("A row contains inconsistent row indexes.");
                }

                node = node.Right;
            }
            while (!ReferenceEquals(node, rowHead));
        }
    }

    private static void EnsureHorizontalSymmetry(DlxNode node)
    {
        if (!ReferenceEquals(node.Left.Right, node) || !ReferenceEquals(node.Right.Left, node))
        {
            throw new InvalidOperationException("Horizontal links are not bidirectionally symmetric.");
        }
    }

    private static void EnsureVerticalSymmetry(DlxNode node)
    {
        if (!ReferenceEquals(node.Up.Down, node) || !ReferenceEquals(node.Down.Up, node))
        {
            throw new InvalidOperationException("Vertical links are not bidirectionally symmetric.");
        }
    }
}
