using DancingLinks.Problems;

namespace DancingLinks.Parsing;

/// <summary>Parses the documented binary matrix text format.</summary>
public sealed class BinaryMatrixParser
{
    /// <summary>Parses a problem from a text reader.</summary>
    public ExactCoverProblem Parse(TextReader reader, MatrixParserOptions? options = null, string? sourceName = null)
    {
        ArgumentNullException.ThrowIfNull(reader);
        options ??= new MatrixParserOptions();

        var columnNames = new List<string>();
        var secondaryNames = new HashSet<string>(StringComparer.Ordinal);
        var parsedRows = new List<ParsedRow>();
        var rowNames = new HashSet<string>(StringComparer.Ordinal);
        var columnsSeen = false;
        var secondarySeen = false;
        var rowsStarted = false;
        var lineNumber = 0;

        string? physicalLine;
        while ((physicalLine = reader.ReadLine()) is not null)
        {
            lineNumber++;
            var commentIndex = physicalLine.IndexOf('#');
            var content = (commentIndex >= 0 ? physicalLine[..commentIndex] : physicalLine).Trim();
            if (content.Length == 0)
            {
                continue;
            }

            if (content.StartsWith("columns:", StringComparison.Ordinal))
            {
                if (columnsSeen)
                {
                    throw Error("duplicate columns directive.", sourceName, lineNumber, physicalLine, "columns:");
                }

                if (rowsStarted || secondarySeen)
                {
                    throw Error("columns directive must appear first.", sourceName, lineNumber, physicalLine, "columns:");
                }

                ParseColumns(content["columns:".Length..], columnNames, sourceName, lineNumber, physicalLine);
                columnsSeen = true;
                continue;
            }

            if (content.StartsWith("secondary:", StringComparison.Ordinal))
            {
                if (!columnsSeen)
                {
                    throw Error("secondary directive must follow columns.", sourceName, lineNumber, physicalLine, "secondary:");
                }

                if (rowsStarted)
                {
                    throw Error("secondary directive must appear before rows.", sourceName, lineNumber, physicalLine, "secondary:");
                }

                if (secondarySeen)
                {
                    throw Error("duplicate secondary directive.", sourceName, lineNumber, physicalLine, "secondary:");
                }

                ParseSecondary(content["secondary:".Length..], columnNames, secondaryNames, sourceName, lineNumber, physicalLine);
                secondarySeen = true;
                continue;
            }

            if (string.Equals(content, "rows:", StringComparison.Ordinal))
            {
                if (!columnsSeen)
                {
                    throw Error("rows marker must follow columns.", sourceName, lineNumber, physicalLine, "rows:");
                }

                if (rowsStarted)
                {
                    throw Error("duplicate rows marker or directive after rows began.", sourceName, lineNumber, physicalLine, "rows:");
                }

                rowsStarted = true;
                continue;
            }

            if (!columnsSeen)
            {
                throw Error("missing columns directive.", sourceName, lineNumber, physicalLine, content);
            }

            rowsStarted = true;
            ParseRow(content, physicalLine, columnNames, secondaryNames, parsedRows, rowNames, sourceName, lineNumber);
        }

        if (!columnsSeen)
        {
            throw new MatrixParseException("missing columns directive.", sourceName, Math.Max(lineNumber, 1), 1);
        }

        if (options.RequireRows && parsedRows.Count == 0)
        {
            throw new MatrixParseException("at least one row is required.", sourceName, Math.Max(lineNumber, 1), 1);
        }

        var columns = columnNames.Select(name => new ExactCoverColumn(
            name,
            secondaryNames.Contains(name) ? ColumnKind.Secondary : ColumnKind.Primary)).ToArray();
        var rows = parsedRows.Select(static row => new ExactCoverRow(row.Name, row.ColumnIndexes)).ToArray();
        return new ExactCoverProblem(columns, rows);
    }

    /// <summary>Parses a UTF-8 matrix file.</summary>
    public ExactCoverProblem ParseFile(string path, MatrixParserOptions? options = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        using var reader = File.OpenText(path);
        return Parse(reader, options, path);
    }

    private static void ParseColumns(
        string text,
        List<string> columnNames,
        string? sourceName,
        int lineNumber,
        string physicalLine)
    {
        var names = Tokens(text);
        if (names.Length == 0)
        {
            throw Error("columns directive requires at least one name.", sourceName, lineNumber, physicalLine, "columns:");
        }

        var unique = new HashSet<string>(StringComparer.Ordinal);
        foreach (var name in names)
        {
            if (name.Contains(':', StringComparison.Ordinal))
            {
                throw Error($"column name '{name}' cannot contain ':'.", sourceName, lineNumber, physicalLine, name);
            }

            if (!unique.Add(name))
            {
                throw Error($"duplicate column name '{name}'.", sourceName, lineNumber, physicalLine, name);
            }

            columnNames.Add(name);
        }
    }

    private static void ParseSecondary(
        string text,
        List<string> columnNames,
        HashSet<string> secondaryNames,
        string? sourceName,
        int lineNumber,
        string physicalLine)
    {
        foreach (var name in Tokens(text))
        {
            if (!columnNames.Contains(name, StringComparer.Ordinal))
            {
                throw Error($"unknown secondary column '{name}'.", sourceName, lineNumber, physicalLine, name);
            }

            if (!secondaryNames.Add(name))
            {
                throw Error($"duplicate secondary column '{name}'.", sourceName, lineNumber, physicalLine, name);
            }
        }
    }

    private static void ParseRow(
        string content,
        string physicalLine,
        List<string> columnNames,
        HashSet<string> secondaryNames,
        List<ParsedRow> rows,
        HashSet<string> rowNames,
        string? sourceName,
        int lineNumber)
    {
        string? rowName = null;
        var bitsText = content;
        var colonIndex = content.IndexOf(':');
        if (colonIndex >= 0)
        {
            rowName = content[..colonIndex].Trim();
            if (rowName.Length == 0)
            {
                throw Error("row name cannot be empty.", sourceName, lineNumber, physicalLine, ":");
            }

            if (rowName is "columns" or "secondary" or "rows")
            {
                throw Error($"unexpected directive '{rowName}:'.", sourceName, lineNumber, physicalLine, rowName);
            }

            bitsText = content[(colonIndex + 1)..];
        }

        var bits = Tokens(bitsText);
        if (bits.Length != columnNames.Count)
        {
            throw Error($"row has {bits.Length} values; expected {columnNames.Count}.", sourceName, lineNumber, physicalLine, bitsText.Trim());
        }

        var indexes = new List<int>();
        var hasPrimary = false;
        for (var index = 0; index < bits.Length; index++)
        {
            if (bits[index] is not ("0" or "1"))
            {
                throw Error($"expected binary value 0 or 1, found '{bits[index]}'.", sourceName, lineNumber, physicalLine, bits[index]);
            }

            if (bits[index] == "1")
            {
                indexes.Add(index);
                hasPrimary |= !secondaryNames.Contains(columnNames[index]);
            }
        }

        if (indexes.Count == 0)
        {
            throw Error("row contains only zeroes.", sourceName, lineNumber, physicalLine, bitsText.Trim());
        }

        if (!hasPrimary)
        {
            throw Error("row contains no primary 1.", sourceName, lineNumber, physicalLine, bitsText.Trim());
        }

        var isAnonymous = rowName is null;
        rowName ??= CreateAnonymousName(rows.Count + 1, rowNames);
        if (!rowNames.Add(rowName))
        {
            if (!isAnonymous && RenameEarlierAnonymousRow(rows, rowName, rowNames))
            {
                rowNames.Add(rowName);
            }
            else
            {
                throw Error($"duplicate row name '{rowName}'.", sourceName, lineNumber, physicalLine, rowName);
            }
        }

        rows.Add(new ParsedRow(rowName, indexes.ToArray(), isAnonymous));
    }

    private static bool RenameEarlierAnonymousRow(List<ParsedRow> rows, string explicitName, HashSet<string> rowNames)
    {
        var index = rows.FindIndex(row => row.IsAnonymous && string.Equals(row.Name, explicitName, StringComparison.Ordinal));
        if (index < 0)
        {
            return false;
        }

        rowNames.Remove(explicitName);
        var replacement = CreateAnonymousName(rows.Count + 1, rowNames);
        rowNames.Add(replacement);
        rows[index] = rows[index] with { Name = replacement };
        return true;
    }

    private static string CreateAnonymousName(int ordinal, HashSet<string> existingNames)
    {
        string candidate;
        do
        {
            candidate = $"R{ordinal++}";
        }
        while (existingNames.Contains(candidate));
        return candidate;
    }

    private static string[] Tokens(string text) => text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

    private static MatrixParseException Error(
        string message,
        string? sourceName,
        int lineNumber,
        string physicalLine,
        string token)
    {
        var position = physicalLine.IndexOf(token, StringComparison.Ordinal);
        return new MatrixParseException(message, sourceName, lineNumber, position < 0 ? null : position + 1);
    }

    private sealed record ParsedRow(string Name, int[] ColumnIndexes, bool IsAnonymous);
}
