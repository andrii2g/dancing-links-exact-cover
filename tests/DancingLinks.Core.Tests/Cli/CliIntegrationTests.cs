using System.Diagnostics;

namespace DancingLinks.Tests.Cli;

[Collection(CliCollection.Name)]
public sealed class CliIntegrationTests
{
    [Fact]
    public void RootHelp_NoArguments_ListsAllCommands()
    {
        var result = Run("--help");
        Assert.Equal(0, result.ExitCode);
        Assert.Contains("solve", result.Output, StringComparison.Ordinal);
        Assert.Contains("validate", result.Output, StringComparison.Ordinal);
        Assert.Contains("queens", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void RootVersion_Option_PrintsVersion()
    {
        var result = Run("--version");
        Assert.Equal(0, result.ExitCode);
        Assert.NotEmpty(result.Output.Trim());
    }

    [Fact]
    public void Solve_Canonical_ReturnsSuccessAndExpectedRows()
    {
        var result = Run("solve", Sample("knuth-example.txt"));
        Assert.Equal(0, result.ExitCode);
        Assert.Contains("Solution 1", result.Output, StringComparison.Ordinal);
        Assert.Contains("  B", result.Output, StringComparison.Ordinal);
        Assert.Contains("  D", result.Output, StringComparison.Ordinal);
        Assert.Contains("  F", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Solve_NoSolution_ReturnsThree()
    {
        var result = Run("solve", Sample("no-solution.txt"));
        Assert.Equal(3, result.ExitCode);
        Assert.Contains("No exact cover found.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Validate_Malformed_ReturnsTwoWithLineAndNoStackTrace()
    {
        var path = WriteTemporary("columns: A\nR: 2\n");
        try
        {
            var result = Run("validate", path);
            Assert.Equal(2, result.ExitCode);
            Assert.Contains(":2:", result.Error, StringComparison.Ordinal);
            Assert.DoesNotContain(" at ", result.Error, StringComparison.Ordinal);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Validate_Warning_ReturnsSuccess()
    {
        var result = Run("validate", Sample("no-solution.txt"));
        Assert.Equal(0, result.ExitCode);
        Assert.Contains("EC101", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Queens_FourAndTwo_ReturnExpectedExitCodes()
    {
        var four = Run("queens", "4", "--render");
        var two = Run("queens", "2");
        Assert.Equal(0, four.ExitCode);
        Assert.Contains("Solutions: 2", four.Output, StringComparison.Ordinal);
        Assert.Equal(3, two.ExitCode);
    }

    [Theory]
    [InlineData("--first", "--max-solutions", "2")]
    [InlineData("--max-solutions", "0", "")]
    public void Solve_InvalidSharedOptions_ReturnsTwo(string first, string second, string third)
    {
        var arguments = new List<string> { "solve", Sample("knuth-example.txt"), first, second };
        if (third.Length > 0)
        {
            arguments.Add(third);
        }
        var result = Run(arguments.ToArray());
        Assert.Equal(2, result.ExitCode);
    }

    [Fact]
    public void Solve_TraceWithoutFile_WritesOnlyToError()
    {
        var result = Run("solve", Sample("knuth-example.txt"), "--trace", "summary");
        Assert.Equal(0, result.ExitCode);
        Assert.Contains("search started", result.Error, StringComparison.Ordinal);
        Assert.DoesNotContain("search started", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Solve_MarkdownTraceFile_CreatesTraceAndStatistics()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"dlx-cli-{Guid.NewGuid():N}");
        var path = Path.Combine(directory, "trace.md");
        try
        {
            var result = Run("solve", Sample("knuth-example.txt"), "--trace", "summary", "--trace-output", path);
            Assert.Equal(0, result.ExitCode);
            var trace = File.ReadAllText(path);
            Assert.StartsWith("# Dancing Links trace", trace, StringComparison.Ordinal);
            Assert.Contains("## Statistics", trace, StringComparison.Ordinal);
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory);
            }
        }
    }

    private static ProcessResult Run(params string[] arguments)
    {
        var start = new ProcessStartInfo
        {
            FileName = "dotnet",
            WorkingDirectory = RepositoryRoot,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        start.ArgumentList.Add(CliDll);
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        using var process = Process.Start(start) ?? throw new InvalidOperationException("Could not start the CLI process.");
        var output = process.StandardOutput.ReadToEnd();
        var error = process.StandardError.ReadToEnd();
        process.WaitForExit();
        return new ProcessResult(process.ExitCode, output, error);
    }

    private static string WriteTemporary(string content)
    {
        var path = Path.Combine(Path.GetTempPath(), $"dlx-{Guid.NewGuid():N}.txt");
        File.WriteAllText(path, content);
        return path;
    }

    private static string Sample(string name) => Path.Combine(RepositoryRoot, "samples", name);

    private static string RepositoryRoot => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    private static string CliDll => Path.Combine(RepositoryRoot, "src", "DancingLinks.Cli", "bin", "Release", "net10.0", "dlx.dll");

    private sealed record ProcessResult(int ExitCode, string Output, string Error);
}
