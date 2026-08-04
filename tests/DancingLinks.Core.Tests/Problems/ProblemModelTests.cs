using DancingLinks.Problems;

namespace DancingLinks.Tests.Problems;

public sealed class ProblemModelTests
{
    [Fact]
    public void Constructor_ValidCollections_PreservesOrderAndDefensivelyCopies()
    {
        var columns = new List<ExactCoverColumn> { new("B"), new("A", ColumnKind.Secondary) };
        var indexes = new List<int> { 1, 0 };
        var rows = new List<ExactCoverRow> { new("row", indexes) };
        var problem = new ExactCoverProblem(columns, rows);
        columns.Clear();
        rows.Clear();
        indexes.Clear();
        Assert.Equal(["B", "A"], problem.Columns.Select(static column => column.Name));
        Assert.Equal([0, 1], problem.Rows[0].ColumnIndexes);
    }

    [Fact]
    public void Constructor_NullCollectionsOrElements_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ExactCoverProblem(null!, []));
        Assert.Throws<ArgumentNullException>(() => new ExactCoverProblem([new("A")], null!));
        Assert.Throws<ArgumentException>(() => new ExactCoverProblem([null!], []));
        Assert.Throws<ArgumentException>(() => new ExactCoverProblem([new("A")], [null!]));
    }

    [Fact]
    public void Constructors_InvalidNamesOrIndexes_Throw()
    {
        Assert.Throws<ArgumentException>(() => new ExactCoverColumn(" "));
        Assert.Throws<ArgumentException>(() => new ExactCoverRow(string.Empty, [0]));
        Assert.Throws<ArgumentException>(() => new ExactCoverRow("R", [0, 0]));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ExactCoverProblem([new("A")], [new("R", [1])]));
    }

    [Fact]
    public void Problem_ZeroRowsAndNoPrimaryColumns_AreAllowed()
    {
        var problem = new ExactCoverProblem([new("optional", ColumnKind.Secondary)], []);
        Assert.Empty(problem.Rows);
    }

    [Fact]
    public void Validator_DuplicateNamesAndUselessRows_ReportsErrors()
    {
        var problem = new ExactCoverProblem(
            [new("A"), new("A"), new("S", ColumnKind.Secondary)],
            [new("R", [0]), new("R", [1]), new("only-secondary", [2]), new("empty", [])]);
        var result = ExactCoverProblemValidator.Validate(problem);
        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, static item => item.Code == "EC001");
        Assert.Contains(result.Diagnostics, static item => item.Code == "EC002");
        Assert.Contains(result.Diagnostics, static item => item.Code == "EC005");
        Assert.Contains(result.Diagnostics, static item => item.Code == "EC009");
    }

    [Fact]
    public void Validator_UncoverablePrimaryAndDuplicatePattern_ReportsWarnings()
    {
        var problem = new ExactCoverProblem([new("A"), new("B")], [new("R1", [0]), new("R2", [0])]);
        var result = ExactCoverProblemValidator.Validate(problem);
        Assert.True(result.IsValid);
        Assert.True(result.HasWarnings);
        Assert.Contains(result.Diagnostics, static item => item.Code == "EC101");
        Assert.Contains(result.Diagnostics, static item => item.Code == "EC102");
    }
}
