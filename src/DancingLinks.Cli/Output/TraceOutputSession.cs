using System.Text;
using DancingLinks.Solving;
using DancingLinks.Tracing;

namespace DancingLinks.Cli.Output;

internal sealed class TraceOutputSession : IDisposable
{
    private readonly TextWriter? ownedWriter;

    private TraceOutputSession(ITraceSink sink, TextWriter? writer, bool markdown)
    {
        Sink = sink;
        ownedWriter = writer;
        IsMarkdown = markdown;
    }

    internal ITraceSink Sink { get; }

    internal bool IsMarkdown { get; }

    internal static TraceOutputSession Create(TraceLevel level, string? path, TextWriter defaultWriter)
    {
        if (level == TraceLevel.None)
        {
            return new TraceOutputSession(NullTraceSink.Instance, null, false);
        }

        TextWriter writer = defaultWriter;
        TextWriter? owned = null;
        var markdown = false;
        if (!string.IsNullOrWhiteSpace(path))
        {
            var fullPath = Path.GetFullPath(path);
            var directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }
            owned = new StreamWriter(fullPath, false, new UTF8Encoding(false));
            writer = owned;
            markdown = string.Equals(Path.GetExtension(fullPath), ".md", StringComparison.OrdinalIgnoreCase);
        }

        return new TraceOutputSession(markdown ? new MarkdownTraceSink(writer) : new TextTraceSink(writer), owned, markdown);
    }

    internal void AppendStatistics(SolverStatistics statistics)
    {
        if (IsMarkdown && ownedWriter is not null)
        {
            StatisticsTextWriter.WriteMarkdown(ownedWriter, statistics);
        }
    }

    public void Dispose() => ownedWriter?.Dispose();
}
