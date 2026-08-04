using DancingLinks.Solving;

namespace DancingLinks.Cli.Output;

internal static class SolutionTextWriter
{
    internal static void Write(TextWriter writer, SolveResult result)
    {
        if (result.Solutions.Count == 0)
        {
            writer.WriteLine("No exact cover found.");
            writer.WriteLine();
            return;
        }
        foreach (var solution in result.Solutions)
        {
            writer.WriteLine($"Solution {solution.Number}");
            foreach (var row in solution.Rows)
            {
                writer.WriteLine($"  {row.Name}");
            }
            writer.WriteLine();
        }
    }
}
