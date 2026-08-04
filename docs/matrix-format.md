# Binary matrix text format

## 1. Encoding

- UTF-8 text.
- One logical statement per line.
- Empty lines are ignored.
- A comment starts with `#` and continues to end of line.
- Parsing is culture invariant.

## 2. Grammar

Informal grammar:

```text
document          := columns-directive secondary-directive? rows-marker? row+
columns-directive := "columns:" name+
secondary-directive := "secondary:" name*
rows-marker       := "rows:"
row               := named-row | anonymous-row
named-row         := row-name ":" bit+
anonymous-row     := bit+
bit               := "0" | "1"
name              := non-whitespace token without ":"
row-name          := nonempty text before the first ":"
```

Whitespace between tokens may be spaces or tabs.

No quoted names are supported in MVP.

## 3. Required header

Example:

```text
columns: A B C D E F G
```

All columns are primary unless listed by `secondary:`.

## 4. Secondary columns

```text
columns: Row0 Row1 Col0 Col1 Diag0 Diag1
secondary: Diag0 Diag1
```

Rules:

- directive is optional;
- it must appear after `columns:` and before the first row;
- every listed name must exist;
- names may not repeat;
- order does not change declaration order;
- `secondary:` with no names is allowed but unnecessary.

## 5. Rows

Named:

```text
R1: 1 0 1 0
```

Anonymous:

```text
1 0 1 0
```

Anonymous rows receive deterministic names `R1`, `R2`, ... based on row ordinal. Generated names must not collide with explicit row names. If collision would occur, continue incrementing until a free name is found.

Mixing named and anonymous rows is allowed.

## 6. Complete example

```text
# Knuth-style exact-cover example
columns: 1 2 3 4 5 6 7
rows:
A: 1 0 0 1 0 0 1
B: 1 0 0 1 0 0 0
C: 0 0 0 1 1 0 1
D: 0 0 1 0 1 1 0
E: 0 1 1 0 0 1 1
F: 0 1 0 0 0 0 1
```

Expected exact cover:

```text
B, D, F
```

## 7. Example with secondary constraints

```text
columns: A B X
secondary: X

R1: 1 0 1
R2: 0 1 0
R3: 1 0 0
R4: 0 1 1
```

Valid solutions:

```text
R1, R2
R3, R2
R3, R4
```

`R1, R4` is invalid because secondary column `X` would be covered twice.

## 8. Validation errors

Parser errors must include:

- file path when available;
- one-based line number;
- one-based column number when practical;
- concise message;
- offending token when safe.

Required failures:

- missing `columns:` directive;
- repeated `columns:` directive;
- `secondary:` before `columns:`;
- `secondary:` after rows begin;
- unknown secondary column;
- duplicate column name;
- duplicate secondary name;
- row width differs from column count;
- bit other than `0` or `1`;
- duplicate row name;
- empty row name;
- row containing only zeroes;
- row containing no primary `1`;
- directive after rows begin;
- no rows, when parser option `RequireRows` is true.

## 9. Warnings

The parser may return warnings via validation:

- primary column has no `1`;
- duplicate row bit pattern;
- no primary columns.

Warnings do not make the document unparsable.

## 10. Parser API

Recommended API:

```csharp
public sealed class BinaryMatrixParser
{
    public ExactCoverProblem Parse(
        TextReader reader,
        MatrixParserOptions? options = null,
        string? sourceName = null);

    public ExactCoverProblem ParseFile(
        string path,
        MatrixParserOptions? options = null);
}
```

```csharp
public sealed record MatrixParserOptions
{
    public bool RequireRows { get; init; } = true;
}
```

The core `ParseFile` convenience method may use the file system, but the main parsing logic must work with `TextReader` for tests and reuse.

Alternative: keep file opening entirely in CLI and expose only `TextReader`. Either is acceptable if tests remain clean.

## 11. MatrixParseException

Required properties:

```csharp
public sealed class MatrixParseException : Exception
{
    public string? SourceName { get; }
    public int LineNumber { get; }
    public int? ColumnNumber { get; }
}
```

Example message:

```text
samples/bad.txt:5:9: expected binary value 0 or 1, found '2'.
```

## 12. Out of scope format features

Do not implement:

- CSV quoting;
- JSON/YAML input;
- sparse-name row syntax;
- weighted columns;
- colored secondary constraints;
- multiline rows;
- include directives.
