namespace DancingLinks.Parsing;

/// <summary>Reports a malformed binary matrix with source coordinates.</summary>
public sealed class MatrixParseException : Exception
{
    /// <summary>Initializes a parse exception.</summary>
    public MatrixParseException(string message, string? sourceName, int lineNumber, int? columnNumber = null)
        : base(FormatMessage(message, sourceName, lineNumber, columnNumber))
    {
        SourceName = sourceName;
        LineNumber = lineNumber;
        ColumnNumber = columnNumber;
    }

    /// <summary>Gets the optional source name.</summary>
    public string? SourceName { get; }

    /// <summary>Gets the one-based line number.</summary>
    public int LineNumber { get; }

    /// <summary>Gets the optional one-based column number.</summary>
    public int? ColumnNumber { get; }

    private static string FormatMessage(string message, string? sourceName, int lineNumber, int? columnNumber)
    {
        var location = sourceName is null ? $"line {lineNumber}" : $"{sourceName}:{lineNumber}";
        if (columnNumber is not null)
        {
            location += $":{columnNumber.Value}";
        }

        return $"{location}: {message}";
    }
}
