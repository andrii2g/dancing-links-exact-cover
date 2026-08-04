using DancingLinks.Dlx;
using DancingLinks.Problems;

namespace DancingLinks.Tests.Dlx;

public sealed class DlxStructureTests
{
    [Fact]
    public void Build_MixedProblem_CreatesExpectedToroidalStructure()
    {
        var problem = MixedProblem();
        var matrix = DlxMatrixBuilder.Build(problem);

        Assert.Same(matrix.Columns[0], matrix.Root.Right);
        Assert.Same(matrix.Columns[1], matrix.Columns[0].Right);
        Assert.Same(matrix.Root, matrix.Columns[1].Right);
        Assert.Same(matrix.Columns[2], matrix.Columns[2].Left);
        Assert.Same(matrix.Columns[2], matrix.Columns[2].Right);
        Assert.Equal([2, 2, 2], matrix.Columns.Select(static column => column.Size));
        Assert.Equal(6, matrix.DataNodes.Count);
        Assert.Equal([0, 2], VerticalRows(matrix.Columns[0]));
        Assert.Equal([1, 3], VerticalRows(matrix.Columns[1]));
        Assert.Equal([0, 3], VerticalRows(matrix.Columns[2]));
        Assert.Equal([0, 2], HorizontalColumns(matrix.RowHeads[0]));
        DlxStructureValidator.Validate(matrix);
    }

    [Fact]
    public void Build_NoPrimaryColumns_RootIsSelfLinked()
    {
        var problem = new ExactCoverProblem([new("X", ColumnKind.Secondary)], [new("R", [0])]);
        var matrix = DlxMatrixBuilder.Build(problem);
        Assert.Same(matrix.Root, matrix.Root.Left);
        Assert.Same(matrix.Root, matrix.Root.Right);
        Assert.Same(matrix.Columns[0], matrix.Columns[0].Left);
        DlxStructureValidator.Validate(matrix);
    }

    [Fact]
    public void Cover_ThenUncover_RestoresEveryNodeByReference()
    {
        var matrix = DlxMatrixBuilder.Build(MixedProblem());
        var fingerprint = DlxStructureFingerprint.Capture(matrix);

        DlxOperations.Cover(matrix.Columns[0]);
        Assert.Same(matrix.Columns[1], matrix.Root.Right);
        Assert.Equal(1, matrix.Columns[2].Size);
        DlxOperations.Uncover(matrix.Columns[0]);

        fingerprint.AssertMatches(matrix);
        DlxStructureValidator.Validate(matrix);
    }

    [Fact]
    public void CoverSecondary_ThenUncover_DoesNotAlterRootRing()
    {
        var matrix = DlxMatrixBuilder.Build(MixedProblem());
        var rootLeft = matrix.Root.Left;
        var rootRight = matrix.Root.Right;
        DlxOperations.Cover(matrix.Columns[2]);
        Assert.Same(rootLeft, matrix.Root.Left);
        Assert.Same(rootRight, matrix.Root.Right);
        DlxOperations.Uncover(matrix.Columns[2]);
        DlxStructureValidator.Validate(matrix);
    }

    [Fact]
    public void NestedCoverUncover_ReverseOrder_RestoresFingerprintRepeatedly()
    {
        var matrix = DlxMatrixBuilder.Build(MixedProblem());
        var fingerprint = DlxStructureFingerprint.Capture(matrix);
        for (var iteration = 0; iteration < 100; iteration++)
        {
            DlxOperations.Cover(matrix.Columns[0]);
            DlxOperations.Cover(matrix.Columns[1]);
            DlxOperations.Uncover(matrix.Columns[1]);
            DlxOperations.Uncover(matrix.Columns[0]);
            fingerprint.AssertMatches(matrix);
            DlxStructureValidator.Validate(matrix);
        }
    }

    private static ExactCoverProblem MixedProblem() => new(
        [new("A"), new("B"), new("X", ColumnKind.Secondary)],
        [new("R1", [0, 2]), new("R2", [1]), new("R3", [0]), new("R4", [1, 2])]);

    private static int[] VerticalRows(DlxColumnHeader column)
    {
        var rows = new List<int>();
        for (var node = column.Down; !ReferenceEquals(node, column); node = node.Down)
        {
            rows.Add(node.RowIndex);
        }
        return rows.ToArray();
    }

    private static int[] HorizontalColumns(DlxNode start)
    {
        var columns = new List<int>();
        var node = start;
        do
        {
            columns.Add(node.Column.ColumnIndex);
            node = node.Right;
        }
        while (!ReferenceEquals(node, start));
        return columns.ToArray();
    }
}
