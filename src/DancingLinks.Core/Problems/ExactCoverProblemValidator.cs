namespace DancingLinks.Problems;

/// <summary>Performs semantic validation of exact-cover problems.</summary>
public static class ExactCoverProblemValidator
{
    /// <summary>Validates a problem and returns deterministic diagnostics.</summary>
    public static ProblemValidationResult Validate(ExactCoverProblem problem)
    {
        ArgumentNullException.ThrowIfNull(problem);
        var diagnostics = new List<ProblemDiagnostic>();
        var columnNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var column in problem.Columns)
        {
            if (!columnNames.Add(column.Name))
            {
                diagnostics.Add(new("EC001", ProblemDiagnosticSeverity.Error, $"Duplicate column name '{column.Name}'.", column.Name));
            }
        }

        var rowNames = new HashSet<string>(StringComparer.Ordinal);
        var covered = new bool[problem.Columns.Count];
        var patterns = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var row in problem.Rows)
        {
            if (!rowNames.Add(row.Name))
            {
                diagnostics.Add(new("EC002", ProblemDiagnosticSeverity.Error, $"Duplicate row name '{row.Name}'.", row.Name));
            }

            if (row.ColumnIndexes.Count == 0)
            {
                diagnostics.Add(new("EC005", ProblemDiagnosticSeverity.Error, $"Row '{row.Name}' contains no columns.", row.Name));
                continue;
            }

            var hasPrimary = false;
            foreach (var index in row.ColumnIndexes)
            {
                covered[index] = true;
                hasPrimary |= problem.Columns[index].Kind == ColumnKind.Primary;
            }

            if (!hasPrimary)
            {
                diagnostics.Add(new("EC009", ProblemDiagnosticSeverity.Error, $"Row '{row.Name}' contains no primary column.", row.Name));
            }

            var pattern = string.Join(',', row.ColumnIndexes);
            if (patterns.TryGetValue(pattern, out var earlierRow))
            {
                diagnostics.Add(new("EC102", ProblemDiagnosticSeverity.Warning, $"Rows '{earlierRow}' and '{row.Name}' have the same column pattern.", row.Name));
            }
            else
            {
                patterns.Add(pattern, row.Name);
            }
        }

        var hasAnyPrimary = false;
        for (var index = 0; index < problem.Columns.Count; index++)
        {
            var column = problem.Columns[index];
            if (column.Kind != ColumnKind.Primary)
            {
                continue;
            }

            hasAnyPrimary = true;
            if (!covered[index])
            {
                diagnostics.Add(new("EC101", ProblemDiagnosticSeverity.Warning, $"Primary column '{column.Name}' has no candidate rows.", column.Name));
            }
        }

        if (!hasAnyPrimary)
        {
            diagnostics.Add(new("EC103", ProblemDiagnosticSeverity.Warning, "The problem contains no primary columns."));
        }

        return new ProblemValidationResult(diagnostics);
    }
}
