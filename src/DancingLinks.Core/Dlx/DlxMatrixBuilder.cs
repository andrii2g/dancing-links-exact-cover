using System.Collections.ObjectModel;
using DancingLinks.Problems;

namespace DancingLinks.Dlx;

internal static class DlxMatrixBuilder
{
    internal static DlxMatrix Build(ExactCoverProblem problem)
    {
        ArgumentNullException.ThrowIfNull(problem);
        var root = new DlxRootHeader();
        var columns = new DlxColumnHeader[problem.Columns.Count];
        for (var index = 0; index < columns.Length; index++)
        {
            var definition = problem.Columns[index];
            var header = new DlxColumnHeader(definition.Name, index, definition.Kind);
            columns[index] = header;
            if (definition.Kind == ColumnKind.Primary)
            {
                AppendBefore(root, header);
            }
        }

        var rowHeads = new DlxNode[problem.Rows.Count];
        var dataNodes = new List<DlxNode>();
        for (var rowIndex = 0; rowIndex < problem.Rows.Count; rowIndex++)
        {
            DlxNode? first = null;
            foreach (var columnIndex in problem.Rows[rowIndex].ColumnIndexes)
            {
                var header = columns[columnIndex];
                var node = new DlxNode { Column = header, RowIndex = rowIndex };
                AppendAbove(header, node);
                if (first is null)
                {
                    first = node;
                }
                else
                {
                    AppendBefore(first, node);
                }

                dataNodes.Add(node);
            }

            rowHeads[rowIndex] = first
                ?? throw new ArgumentException($"Row '{problem.Rows[rowIndex].Name}' contains no columns.", nameof(problem));
        }

        return new DlxMatrix(
            problem,
            root,
            new ReadOnlyCollection<DlxColumnHeader>(columns),
            new ReadOnlyCollection<DlxNode>(rowHeads),
            new ReadOnlyCollection<DlxNode>(dataNodes.ToArray()));
    }

    private static void AppendBefore(DlxNode anchor, DlxNode node)
    {
        node.Left = anchor.Left;
        node.Right = anchor;
        anchor.Left.Right = node;
        anchor.Left = node;
    }

    private static void AppendAbove(DlxColumnHeader header, DlxNode node)
    {
        node.Up = header.Up;
        node.Down = header;
        header.Up.Down = node;
        header.Up = node;
        header.Size++;
    }
}
