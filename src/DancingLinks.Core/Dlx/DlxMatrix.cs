using DancingLinks.Problems;

namespace DancingLinks.Dlx;

internal sealed class DlxMatrix
{
    internal DlxMatrix(
        ExactCoverProblem problem,
        DlxRootHeader root,
        IReadOnlyList<DlxColumnHeader> columns,
        IReadOnlyList<DlxNode> rowHeads,
        IReadOnlyList<DlxNode> dataNodes)
    {
        Problem = problem;
        Root = root;
        Columns = columns;
        RowHeads = rowHeads;
        DataNodes = dataNodes;
    }

    internal ExactCoverProblem Problem { get; }

    internal DlxRootHeader Root { get; }

    internal IReadOnlyList<DlxColumnHeader> Columns { get; }

    internal IReadOnlyList<DlxNode> RowHeads { get; }

    internal IReadOnlyList<DlxNode> DataNodes { get; }
}
