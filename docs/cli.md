# CLI specification

## 1. Executable

Project:

```text
DancingLinks.Cli
```

Human-facing command name:

```text
dlx
```

During development:

```bash
dotnet run --project src/DancingLinks.Cli -- <command>
```

## 2. Root

```text
dlx <command> [options]
```

Description:

```text
Solve exact-cover problems with Knuth's Algorithm X and Dancing Links.
```

Commands:

- `solve`
- `validate`
- `queens`

Built-in `--help` and `--version` must work.

## 3. Shared solver options

### `--first`

Stop after the first solution.

Equivalent to:

```text
--max-solutions 1
```

### `--max-solutions <number>`

- positive integer;
- omitted means enumerate all solutions;
- mutually exclusive with `--first`.

### `--heuristic <smallest|first>`

Default:

```text
smallest
```

### `--trace <none|summary|detailed>`

Default:

```text
none
```

### `--trace-output <path>`

- valid only when trace is not `none`;
- creates or overwrites the file;
- parent directory must already exist, or CLI may create it consistently and document behavior;
- `.md` selects Markdown sink;
- other extensions select text sink.

Recommended: create the parent directory when a nonempty directory component is supplied.

### `--validate-structure`

Run expensive linked-structure checks before and after search.

## 4. Solve command

```text
dlx solve <matrix-file> [options]
```

Argument:

```text
matrix-file
```

Must exist and be a regular readable file.

Examples:

```bash
dlx solve samples/knuth-example.txt
dlx solve samples/knuth-example.txt --first
dlx solve samples/knuth-example.txt --trace summary
dlx solve samples/knuth-example.txt --trace detailed --trace-output artifacts/trace.md
dlx solve samples/knuth-example.txt --heuristic first
```

Default output:

```text
Problem
  Columns: 7 primary, 0 secondary
  Rows: 6

Solution 1
  B
  D
  F

Statistics
  Solutions: 1
  Recursive calls: ...
  Candidate rows visited: ...
  Dead ends: ...
  Backtracks: ...
  Columns covered/uncovered: .../...
  Nodes removed/restored: .../...
  Maximum depth: 3
  Elapsed: ...
```

When no solution exists:

```text
No exact cover found.

Statistics
...
```

## 5. Validate command

```text
dlx validate <matrix-file>
```

Behavior:

- parse input;
- print problem dimensions;
- print warnings;
- do not solve;
- return success for structurally valid but unsatisfiable-looking input.

Example:

```text
Valid exact-cover matrix.
Columns: 2 primary, 0 secondary
Rows: 2

Warnings:
  EC101: Primary column 'B' has no candidate rows.
```

## 6. Queens command

```text
dlx queens <size> [options] [--render]
```

Argument:

```text
size
```

Must be an integer greater than zero.

Option:

```text
--render
```

When true, render each board. When false, print selected row names only.

Examples:

```bash
dlx queens 4 --render
dlx queens 8 --first --render
dlx queens 8 --max-solutions 10
dlx queens 8 --trace summary --trace-output artifacts/queens-8.md
```

Header:

```text
N-Queens: 8
Exact-cover columns: 46
  Primary: 16
  Secondary: 30
Candidate rows: 64
```

## 7. Output streams

### stdout

- normal command output;
- solutions;
- board rendering;
- statistics;
- validation success;
- generated help/version from System.CommandLine.

### stderr

- parser and validation errors;
- unexpected errors;
- trace when no trace file is specified;
- cancellation message.

No stack trace by default. An optional `--debug` flag is not required in MVP.

## 8. Exit codes

```csharp
internal enum CliExitCode
{
    Success = 0,
    UnexpectedError = 1,
    InvalidArgumentsOrInput = 2,
    NoSolution = 3,
    Cancelled = 130
}
```

Rules:

- `solve` and `queens` return `3` when search completes with zero solutions.
- `validate` returns `0` for valid input, even with warnings.
- malformed matrix returns `2`.
- invalid command values return `2` or System.CommandLine's parse-error code normalized to `2`.
- cancellation returns `130`.
- unexpected failure returns `1`.

## 9. Cancellation

Wire `Console.CancelKeyPress`:

1. set `e.Cancel = true`;
2. cancel a `CancellationTokenSource`;
3. let solver unwind;
4. print `Operation cancelled.`;
5. return 130.

Do not call `Environment.Exit` from a command handler.

## 10. System.CommandLine organization

Recommended:

```csharp
internal static class CliApplication
{
    internal static RootCommand CreateRootCommand();
}
```

Each command factory owns its arguments/options and action.

Use current 2.x APIs:

- `RootCommand`;
- `Command`;
- `Argument<T>`;
- `Option<T>`;
- `SetAction`;
- `ParseResult.GetValue`;
- `Parse(args).Invoke()` or async equivalent.

Do not use deprecated binder packages.

## 11. File overwrite behavior

`--trace-output` may overwrite an existing file. Document this in help.

Open the file only after input parsing succeeds. Dispose it even when search fails.

## 12. Culture

Use invariant formatting for numeric counts.

Elapsed output may use:

```text
2.731 ms
```

Exact elapsed text is not snapshot-tested.

## 13. CLI integration tests

Test command handlers without spawning a process where possible by creating the root command and invoking parsed arguments with in-memory writers or controlled console redirection.

At least one smoke test may invoke the built CLI process if reliable across the CI environment.
