using DancingLinks.Adapters.NQueens;
using DancingLinks.Problems;
using DancingLinks.Solving;

namespace DancingLinks.Tests.Adapters.NQueens;

public sealed class NQueensTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(8)]
    public void Create_Size_ProducesDocumentedCountsAndOrder(int size)
    {
        var problem = NQueensProblemFactory.Create(size);
        Assert.Equal((6 * size) - 2, problem.Columns.Count);
        Assert.Equal(2 * size, problem.Columns.Count(static column => column.Kind == ColumnKind.Primary));
        Assert.Equal((4 * size) - 2, problem.Columns.Count(static column => column.Kind == ColumnKind.Secondary));
        Assert.Equal(size * size, problem.Rows.Count);
        Assert.Equal(4 * size * size, problem.Rows.Sum(static row => row.ColumnIndexes.Count));
        Assert.Equal("row:0", problem.Columns[0].Name);
        Assert.Equal($"column:0", problem.Columns[size].Name);
        Assert.Equal("Q(0,0)", problem.Rows[0].Name);
        Assert.Equal($"Q({size - 1},{size - 1})", problem.Rows[^1].Name);
    }

    [Fact]
    public void Create_Placement_UsesDocumentedDiagonalIndexes()
    {
        const int size = 8;
        var problem = NQueensProblemFactory.Create(size);
        var placement = problem.Rows[(2 * size) + 5];
        Assert.Equal(
            ["row:2", "column:5", "descending:4", "ascending:7"],
            placement.ColumnIndexes.Select(index => problem.Columns[index].Name));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 0)]
    [InlineData(3, 0)]
    [InlineData(4, 2)]
    [InlineData(5, 10)]
    [InlineData(6, 4)]
    [InlineData(7, 40)]
    [InlineData(8, 92)]
    public void Solve_Size_ReturnsKnownTotal(int size, int expected)
    {
        var result = new DancingLinksSolver().Solve(NQueensProblemFactory.Create(size));
        Assert.Equal(expected, result.Solutions.Count);
        Assert.Equal(result.Statistics.ColumnsCovered, result.Statistics.ColumnsUncovered);
        Assert.Equal(result.Statistics.NodesRemoved, result.Statistics.NodesRestored);
    }

    [Fact]
    public void MapAndRender_KnownFourQueensSolution_ReturnsSnapshot()
    {
        var problem = NQueensProblemFactory.Create(4);
        var solution = new DancingLinksSolver().Solve(problem).Solutions[0];
        var placements = NQueensSolutionMapper.Map(problem, solution);
        var board = NQueensBoardRenderer.Render(4, placements);
        Assert.Equal(". Q . ." + Environment.NewLine + ". . . Q" + Environment.NewLine + "Q . . ." + Environment.NewLine + ". . Q .", board);
        Assert.Equal(4, board.Count(static character => character == 'Q'));
    }

    [Theory]
    [MemberData(nameof(InvalidPlacements))]
    public void Render_InvalidPlacements_Throws(IReadOnlyList<QueenPlacement> placements)
    {
        Assert.ThrowsAny<ArgumentException>(() => NQueensBoardRenderer.Render(4, placements));
    }

    public static TheoryData<IReadOnlyList<QueenPlacement>> InvalidPlacements => new()
    {
        { new QueenPlacement[] { new(0, 0), new(0, 0), new(2, 3), new(3, 1) } },
        { new QueenPlacement[] { new(0, 0), new(0, 2), new(2, 3), new(3, 1) } },
        { new QueenPlacement[] { new(0, 0), new(1, 0), new(2, 3), new(3, 1) } },
        { new QueenPlacement[] { new(0, 0), new(1, 1), new(2, 3), new(3, 1) } },
        { new QueenPlacement[] { new(0, 1), new(1, 3), new(2, 0), new(4, 2) } },
    };
}
