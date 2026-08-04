# Test plan

## 1. Framework

- xUnit.net v3 stable.
- Target `net10.0`.
- Use built-in xUnit assertions.
- No mocking library is required.
- Enable test parallelism generally, but put console-redirection CLI tests in a nonparallel collection.

## 2. Test naming

Use:

```text
MethodName_State_ExpectedBehavior
```

Example:

```csharp
Cover_ThenUncover_RestoresEveryNodeByReference()
```

## 3. Problem model tests

Required:

- preserves column order;
- preserves row order;
- rejects null collections;
- rejects null elements;
- rejects empty names;
- rejects duplicate indexes within a row;
- rejects out-of-range indexes;
- allows zero rows;
- allows no primary columns;
- allows duplicate row patterns with distinct names;
- validator reports duplicate names;
- validator warns about uncoverable primary column;
- validator warns about duplicate row patterns;
- validator rejects row with no primary column.

## 4. Parser tests

Positive:

- parses canonical sample;
- ignores blank lines;
- ignores full-line comments;
- ignores inline comments;
- accepts tabs;
- parses secondary directive;
- accepts named rows;
- accepts anonymous rows;
- mixes named and anonymous rows without name collisions;
- preserves declaration order;
- reports warnings separately.

Negative theory cases:

- missing columns directive;
- duplicate columns directive;
- duplicate column name;
- secondary before columns;
- secondary after row;
- unknown secondary name;
- duplicate secondary name;
- invalid bit;
- short row;
- long row;
- duplicate row name;
- empty row name;
- all-zero row;
- row with only secondary columns;
- unexpected directive;
- no rows when required.

Verify line numbers for representative failures.

## 5. Matrix builder tests

For a small mixed problem, verify:

- root self-links when no primary columns;
- primary headers occur in declaration order;
- secondary headers are absent from root ring;
- each header's size;
- vertical order follows row declaration order;
- horizontal row order follows column index order;
- all links are bidirectionally symmetric;
- column pointers are correct;
- row indexes are correct;
- exact number of data nodes equals total number of `1` values.

## 6. Cover/uncover tests

### Simple column

- cover removes header from root;
- conflicting nodes disappear vertically;
- sizes decrement;
- uncover restores all.

### Secondary column

- cover/uncover does not affect root primary ring;
- conflicting rows are still removed/restored.

### Nested operations

- cover A, cover B, uncover B, uncover A;
- compare full reference fingerprint with original.

### Repetition

Run the same cover/uncover cycle many times and verify structure after each cycle.

## 7. Solver tests

### Empty primary set

Expected one empty solution.

### Zero-row problem with primary columns

Expected zero solutions.

### Canonical Knuth example

Use `samples/knuth-example.txt`.

Expected only solution:

```text
B, D, F
```

### No solution

Use `samples/no-solution.txt`.

Expected zero solutions and at least one dead end.

### Multiple solutions

Use `samples/multiple-solutions.txt`.

Expected four distinct solutions:

```text
A1, B1
A1, B2
A2, B1
A2, B2
```

Order must match deterministic search order.

### Secondary constraints

Use `samples/secondary-columns.txt`.

Expected:

```text
R1, R2
R3, R2
R3, R4
```

Verify no solution covers `X` twice.

### Heuristic equivalence

`Smallest` and `First` must produce the same solution set, although order and statistics may differ.

### Solution limit

- limit 1 returns one solution;
- `StoppedBySolutionLimit` true when more search could exist;
- matrix fully restored;
- cover/uncover and remove/restore counts balanced.

For a problem with exactly one solution and limit 1, `StoppedBySolutionLimit` may be true because the requested limit was reached. Define and test one consistent meaning. Recommended: true whenever enumeration stopped immediately after reaching the configured limit, without proving exhaustion.

### Cancellation

Use a custom trace sink that cancels after a deterministic event count.

Verify:

- `OperationCanceledException`;
- matrix fingerprint restored;
- balanced restoration events up to cancellation unwind where completed events are not expected.

### Reusability

Run the same solver instance twice and compare results.

### Determinism

Run same input/options multiple times; compare solution row names and non-time statistics.

## 8. Trace tests

Required tests from `docs/tracing.md`.

Canonical summary snapshot should normalize/elide elapsed time because elapsed is not an event property in the proposed event model.

Detailed trace must contain matching node removal/restoration pairs.

## 9. N-Queens factory tests

For multiple N:

```text
columns = 6N - 2
primary = 2N
secondary = 4N - 2
rows = N^2
ones = 4N^2
```

For `N = 1`, diagonal columns may overlap conceptually but remain two distinct constraint families; candidate has four nodes.

Test exact diagonal indexes for corner and center-like positions.

## 10. N-Queens solver counts

Theory:

```csharp
[InlineData(1, 1)]
[InlineData(2, 0)]
[InlineData(3, 0)]
[InlineData(4, 2)]
[InlineData(5, 10)]
[InlineData(6, 4)]
[InlineData(7, 40)]
[InlineData(8, 92)]
```

Do not use symmetry reduction.

## 11. N-Queens rendering tests

- 4x4 known solution snapshot;
- exactly N `Q` characters;
- correct line count and cell count;
- rejects duplicate square;
- rejects same row;
- rejects same column;
- rejects same diagonal;
- rejects out-of-range placement.

## 12. Statistics tests

For every completed search:

```text
ColumnsCovered == ColumnsUncovered
NodesRemoved == NodesRestored
SolutionsFound == Solutions.Count
MaximumDepth == maximum solution row count or deepest attempted row count
```

Do not assert exact elapsed duration.

Exact counts for the canonical sample may be asserted only after algorithm event/count definitions are frozen.

## 13. CLI tests

- root help lists three commands;
- solve canonical returns 0 and prints B/D/F;
- solve no-solution returns 3;
- validate malformed returns 2 and includes line number;
- validate warning returns 0;
- queens 4 returns 0 and reports two solutions;
- queens 2 returns 3;
- `--first` and `--max-solutions` conflict;
- invalid `--max-solutions 0`;
- trace goes to stderr by default;
- trace file contains expected heading;
- cancellation maps to 130 where testable;
- no stack trace for input error.

## 14. AOT compatibility check

CI or local release check:

```bash
dotnet publish src/DancingLinks.Cli/DancingLinks.Cli.csproj \
  -c Release \
  -r linux-x64 \
  --self-contained true \
  -p:PublishAot=true
```

This is not a unit test and may require native build prerequisites.

## 15. Coverage philosophy

Prioritize branch/invariant coverage over a numerical threshold.

Critical code that must be directly tested:

- every pointer assignment path;
- smallest-column ties;
- dead-end branch;
- solution branch;
- stop-by-limit unwind;
- cancellation unwind;
- primary/secondary distinction;
- parser line diagnostics.
