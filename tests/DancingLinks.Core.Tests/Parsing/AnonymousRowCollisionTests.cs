using DancingLinks.Parsing;

namespace DancingLinks.Tests.Parsing;

public sealed class AnonymousRowCollisionTests
{
    [Fact]
    public void Parse_AnonymousBeforeExplicitGeneratedName_RenamesAnonymousDeterministically()
    {
        const string text = "columns: A\n1\nR1: 1\n";
        var problem = new BinaryMatrixParser().Parse(new StringReader(text));
        Assert.Equal(["R2", "R1"], problem.Rows.Select(static row => row.Name));
    }
}
