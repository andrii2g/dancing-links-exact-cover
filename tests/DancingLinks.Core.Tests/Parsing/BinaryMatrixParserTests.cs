using DancingLinks.Parsing;
using DancingLinks.Problems;

namespace DancingLinks.Tests.Parsing;

public sealed class BinaryMatrixParserTests
{
    private readonly BinaryMatrixParser parser = new();

    [Fact]
    public void Parse_CanonicalSample_PreservesColumnsAndRows()
    {
        var problem = parser.ParseFile(Sample("knuth-example.txt"));
        Assert.Equal(["1", "2", "3", "4", "5", "6", "7"], problem.Columns.Select(static column => column.Name));
        Assert.Equal(["A", "B", "C", "D", "E", "F"], problem.Rows.Select(static row => row.Name));
    }

    [Fact]
    public void Parse_CommentsTabsMarkerAndSecondary_HandlesAllSyntax()
    {
        const string text = "# heading\ncolumns:\tA\tB\tX # names\nsecondary: X\nrows:\nNamed: 1\t0 1\n0 1 0\n";
        var problem = parser.Parse(new StringReader(text), sourceName: "memory.txt");
        Assert.Equal(ColumnKind.Secondary, problem.Columns[2].Kind);
        Assert.Equal(["Named", "R2"], problem.Rows.Select(static row => row.Name));
    }

    [Fact]
    public void Parse_AnonymousNameCollision_SkipsExplicitName()
    {
        const string text = "columns: A B\nR2: 1 0\n0 1\n";
        var problem = parser.Parse(new StringReader(text));
        Assert.Equal(["R2", "R3"], problem.Rows.Select(static row => row.Name));
    }

    [Fact]
    public void Parse_DuplicatePatterns_ReturnsProblemWithWarning()
    {
        const string text = "columns: A\nfirst: 1\nsecond: 1\n";
        var problem = parser.Parse(new StringReader(text));
        Assert.Contains(ExactCoverProblemValidator.Validate(problem).Diagnostics, static item => item.Code == "EC102");
    }

    [Theory]
    [InlineData("", "missing columns")]
    [InlineData("secondary: A\ncolumns: A\nR: 1", "must follow columns")]
    [InlineData("columns: A\ncolumns: B\nR: 1", "duplicate columns")]
    [InlineData("columns: A A\nR: 1 0", "duplicate column")]
    [InlineData("columns: A\nsecondary: B\nR: 1", "unknown secondary")]
    [InlineData("columns: A B\nsecondary: B B\nR: 1 0", "duplicate secondary")]
    [InlineData("columns: A B\nR: 1", "expected 2")]
    [InlineData("columns: A\nR: 1 0", "expected 1")]
    [InlineData("columns: A\nR: 2", "expected binary")]
    [InlineData("columns: A\nR: 1\nR: 1", "duplicate row")]
    [InlineData("columns: A\n: 1", "row name cannot be empty")]
    [InlineData("columns: A\nR: 0", "only zeroes")]
    [InlineData("columns: A X\nsecondary: X\nR: 0 1", "no primary")]
    [InlineData("columns: A\nR: 1\nsecondary:", "before rows")]
    [InlineData("columns: A\nrows:\nrows:", "duplicate rows")]
    public void Parse_MalformedInput_ThrowsWithLocation(string text, string expectedMessage)
    {
        var exception = Assert.Throws<MatrixParseException>(() => parser.Parse(new StringReader(text), sourceName: "bad.txt"));
        Assert.Contains(expectedMessage, exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.StartsWith("bad.txt:", exception.Message, StringComparison.Ordinal);
        Assert.True(exception.LineNumber >= 1);
    }

    [Fact]
    public void Parse_NoRowsAllowedWhenOptionDisabled()
    {
        var problem = parser.Parse(new StringReader("columns: A\n"), new MatrixParserOptions { RequireRows = false });
        Assert.Empty(problem.Rows);
    }

    [Fact]
    public void Parse_NoRowsRequired_Throws()
    {
        var exception = Assert.Throws<MatrixParseException>(() => parser.Parse(new StringReader("columns: A\n")));
        Assert.Contains("at least one row", exception.Message, StringComparison.Ordinal);
    }

    private static string Sample(string name) => Path.Combine(AppContext.BaseDirectory, "TestData", name);
}
