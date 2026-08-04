using System.Diagnostics;
using DancingLinks.Dlx;
using DancingLinks.Problems;
using DancingLinks.Tracing;

namespace DancingLinks.Solving;

/// <summary>Solves generalized exact-cover problems with Algorithm X and Dancing Links.</summary>
public sealed class DancingLinksSolver
{
    /// <summary>Enumerates exact covers in deterministic search order.</summary>
    public SolveResult Solve(ExactCoverProblem problem, SolverOptions? options = null, ITraceSink? traceSink = null)
    {
        ArgumentNullException.ThrowIfNull(problem);
        var validation = ExactCoverProblemValidator.Validate(problem);
        if (!validation.IsValid)
        {
            var messages = validation.Diagnostics
                .Where(static item => item.Severity == ProblemDiagnosticSeverity.Error)
                .Select(static item => $"{item.Code}: {item.Message}");
            throw new ArgumentException(string.Join(Environment.NewLine, messages), nameof(problem));
        }

        return Solve(DlxMatrixBuilder.Build(problem), options, traceSink);
    }

    internal SolveResult Solve(DlxMatrix matrix, SolverOptions? options = null, ITraceSink? traceSink = null)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        options ??= new SolverOptions();
        ValidateOptions(options);

        var fingerprint = options.ValidateStructureBeforeAndAfterSearch
            ? DlxStructureFingerprint.Capture(matrix)
            : null;
        if (options.ValidateStructureBeforeAndAfterSearch)
        {
            DlxStructureValidator.Validate(matrix);
        }

        var stopwatch = Stopwatch.StartNew();
        var context = new SearchContext(matrix, options, traceSink ?? NullTraceSink.Instance);
        context.EmitSearchStarted();
        _ = Search(context, 0);

        if (options.ValidateStructureBeforeAndAfterSearch)
        {
            DlxStructureValidator.Validate(matrix);
            fingerprint!.AssertMatches(matrix);
        }

        context.CurrentDepth = 0;
        context.Emit(new SearchCompletedEvent(
            context.NextSequence(),
            0,
            context.Statistics.SolutionsFound,
            context.Statistics.RecursiveCalls));
        stopwatch.Stop();
        return new SolveResult(
            context.Solutions,
            new SolverStatistics(context.Statistics, stopwatch.Elapsed),
            context.StoppedBySolutionLimit);
    }

    private static SearchControl Search(SearchContext context, int depth)
    {
        context.Options.CancellationToken.ThrowIfCancellationRequested();
        context.CurrentDepth = depth;
        context.Statistics.RecursiveCalls++;
        context.Statistics.MaximumDepth = Math.Max(context.Statistics.MaximumDepth, depth);

        if (ReferenceEquals(context.Matrix.Root.Right, context.Matrix.Root))
        {
            context.AddSolution(depth);
            if (context.Options.MaximumSolutions is int maximum && context.Solutions.Count >= maximum)
            {
                context.StoppedBySolutionLimit = true;
                context.Emit(new SearchStoppedByLimitEvent(context.NextSequence(), depth, maximum));
                return SearchControl.Stop;
            }

            return SearchControl.Continue;
        }

        var column = SelectColumn(context);
        context.Emit(new ColumnSelectedEvent(
            context.NextSequence(),
            depth,
            column.Name,
            column.Size,
            context.Options.ColumnSelection));
        if (column.Size == 0)
        {
            context.Statistics.DeadEnds++;
            context.Emit(new DeadEndEvent(context.NextSequence(), depth, column.Name));
            return SearchControl.Continue;
        }

        context.CurrentDepth = depth;
        DlxOperations.Cover(column, context);
        try
        {
            for (var row = column.Down; !ReferenceEquals(row, column); row = row.Down)
            {
                context.Options.CancellationToken.ThrowIfCancellationRequested();
                context.PartialRows.Add(row.RowIndex);
                context.Statistics.CandidateRowsVisited++;
                context.CurrentDepth = depth;
                context.Emit(new RowSelectedEvent(
                    context.NextSequence(),
                    depth,
                    context.Matrix.Problem.Rows[row.RowIndex].Name));

                SearchControl control;
                try
                {
                    for (var node = row.Right; !ReferenceEquals(node, row); node = node.Right)
                    {
                        context.CurrentDepth = depth;
                        DlxOperations.Cover(node.Column, context);
                    }

                    control = Search(context, depth + 1);
                }
                finally
                {
                    context.CurrentDepth = depth;
                    for (var node = row.Left; !ReferenceEquals(node, row); node = node.Left)
                    {
                        DlxOperations.Uncover(node.Column, context);
                    }

                    context.PartialRows.RemoveAt(context.PartialRows.Count - 1);
                    context.Statistics.Backtracks++;
                    context.Emit(new RowBacktrackedEvent(
                        context.NextSequence(),
                        depth,
                        context.Matrix.Problem.Rows[row.RowIndex].Name));
                }

                if (control == SearchControl.Stop)
                {
                    return SearchControl.Stop;
                }
            }
        }
        finally
        {
            context.CurrentDepth = depth;
            DlxOperations.Uncover(column, context);
        }

        return SearchControl.Continue;
    }

    private static DlxColumnHeader SelectColumn(SearchContext context)
    {
        var first = (DlxColumnHeader)context.Matrix.Root.Right;
        if (context.Options.ColumnSelection == ColumnSelectionStrategy.First)
        {
            return first;
        }

        var selected = first;
        for (var node = first.Right; !ReferenceEquals(node, context.Matrix.Root); node = node.Right)
        {
            var candidate = (DlxColumnHeader)node;
            if (candidate.Size < selected.Size)
            {
                selected = candidate;
                if (selected.Size == 0)
                {
                    break;
                }
            }
        }

        return selected;
    }

    private static void ValidateOptions(SolverOptions options)
    {
        if (options.MaximumSolutions is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "MaximumSolutions must be greater than zero.");
        }

        if (!Enum.IsDefined(options.ColumnSelection))
        {
            throw new ArgumentOutOfRangeException(nameof(options), "Unknown column-selection strategy.");
        }

        if (!Enum.IsDefined(options.TraceLevel))
        {
            throw new ArgumentOutOfRangeException(nameof(options), "Unknown trace level.");
        }
    }

    private enum SearchControl
    {
        Continue,
        Stop,
    }

    private sealed class SearchContext : IDlxMutationObserver
    {
        private readonly ITraceSink traceSink;
        private long sequence;

        internal SearchContext(DlxMatrix matrix, SolverOptions options, ITraceSink traceSink)
        {
            Matrix = matrix;
            Options = options;
            this.traceSink = traceSink;
        }

        internal DlxMatrix Matrix { get; }
        internal SolverOptions Options { get; }
        internal StatisticsAccumulator Statistics { get; } = new();
        internal List<int> PartialRows { get; } = [];
        internal List<ExactCoverSolution> Solutions { get; } = [];
        internal int CurrentDepth { get; set; }
        internal bool StoppedBySolutionLimit { get; set; }

        internal long NextSequence() => Options.TraceLevel == Tracing.TraceLevel.None ? 0 : sequence + 1;

        internal void Emit(DlxTraceEvent traceEvent)
        {
            if (Options.TraceLevel == Tracing.TraceLevel.None)
            {
                return;
            }

            sequence++;
            traceSink.Write(traceEvent);
        }

        internal void EmitSearchStarted()
        {
            var primary = 0;
            foreach (var column in Matrix.Problem.Columns)
            {
                primary += column.Kind == ColumnKind.Primary ? 1 : 0;
            }
            Emit(new SearchStartedEvent(NextSequence(), 0, primary, Matrix.Problem.Columns.Count - primary, Matrix.Problem.Rows.Count));
        }

        internal void AddSolution(int depth)
        {
            var rows = new ExactCoverRow[PartialRows.Count];
            var names = new string[PartialRows.Count];
            for (var index = 0; index < PartialRows.Count; index++)
            {
                rows[index] = Matrix.Problem.Rows[PartialRows[index]];
                names[index] = rows[index].Name;
            }

            Statistics.SolutionsFound++;
            Solutions.Add(new ExactCoverSolution(Statistics.SolutionsFound, rows));
            Emit(new SolutionFoundEvent(NextSequence(), depth, Statistics.SolutionsFound, names));
        }

        public void ColumnCovered(DlxColumnHeader column)
        {
            Statistics.ColumnsCovered++;
            Emit(new ColumnCoveredEvent(NextSequence(), CurrentDepth, column.Name, column.Kind));
        }

        public void NodeRemoved(DlxNode node)
        {
            Statistics.NodesRemoved++;
            if (Options.TraceLevel == Tracing.TraceLevel.Detailed)
            {
                Emit(new NodeRemovedEvent(NextSequence(), CurrentDepth, Matrix.Problem.Rows[node.RowIndex].Name, node.Column.Name));
            }
        }

        public void NodeRestored(DlxNode node)
        {
            Statistics.NodesRestored++;
            if (Options.TraceLevel == Tracing.TraceLevel.Detailed)
            {
                Emit(new NodeRestoredEvent(NextSequence(), CurrentDepth, Matrix.Problem.Rows[node.RowIndex].Name, node.Column.Name));
            }
        }

        public void ColumnUncovered(DlxColumnHeader column)
        {
            Statistics.ColumnsUncovered++;
            Emit(new ColumnUncoveredEvent(NextSequence(), CurrentDepth, column.Name, column.Kind));
        }
    }
}
