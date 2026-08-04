# Algorithm X and Dancing Links specification

## 1. Exact cover

Given a binary matrix, select a subset of rows so every primary column contains exactly one selected `1`. Secondary columns may contain zero or one selected `1`.

## 2. Sparse toroidal representation

Create one data node for every `1`.

Each data node participates in:

- one circular horizontal row list;
- one circular vertical column list.

Each column has a header. Primary headers participate in a circular horizontal list rooted at `Root`. Secondary headers do not participate in that list.

```text
Root <-> P0 <-> P1 <-> P2 <-> Root

           P0
           |
           n
           |
           n
           |
           P0
```

A row is also circular:

```text
n0 <-> n1 <-> n2 <-> n0
```

## 3. Build algorithm

For every column in declaration order:

1. create a header;
2. self-link it vertically;
3. when primary, append it immediately before `Root`;
4. when secondary, self-link it horizontally.

For every row in declaration order:

1. create one node for each listed column index;
2. append each node immediately above the column header;
3. increment the column size;
4. link row nodes left/right in listed column order;
5. assign the original row index to every node.

Rows contain at least one node.

## 4. Column selection

### Smallest strategy

Walk active primary headers from `Root.Right` until `Root`.

Choose the header with minimum `Size`.

Tie rule: keep the first encountered header. Because active order derives from original column order, this is deterministic.

Optimization: stop scanning if size zero is found.

### First strategy

Choose `Root.Right`.

If `Root.Right == Root`, a solution has been found.

Secondary headers are never directly selected.

## 5. Cover

Pseudocode:

```text
cover(column):
    unlink column from horizontal header list

    for row = column.Down; row != column; row = row.Down:
        for node = row.Right; node != row; node = node.Right:
            unlink node from its vertical column
            node.Column.Size--
```

Pointer operations:

```text
column.Right.Left = column.Left
column.Left.Right = column.Right
```

For each data node:

```text
node.Down.Up = node.Up
node.Up.Down = node.Down
```

Important:

- Cover is also called for secondary columns selected by a row.
- A secondary header is horizontally self-linked, so the header unlink/relink is a no-op.
- Do not modify horizontal links of data nodes during cover.
- Do not clear removed links; they are required for restoration.

## 6. Uncover

Pseudocode:

```text
uncover(column):
    for row = column.Up; row != column; row = row.Up:
        for node = row.Left; node != row; node = node.Left:
            node.Column.Size++
            relink node into its vertical column

    relink column into horizontal header list
```

Pointer operations for each node:

```text
node.Down.Up = node
node.Up.Down = node
```

Header restoration:

```text
column.Right.Left = column
column.Left.Right = column
```

### Critical reverse-order invariant

Cover walks:

- rows downward;
- row nodes rightward.

Uncover must walk:

- rows upward;
- row nodes leftward.

Changing this order risks corrupting the structure when nested operations overlap.

## 7. Recursive search

Normative pseudocode:

```text
search(depth):
    cancellation.ThrowIfCancellationRequested()
    RecursiveCalls++
    MaximumDepth = max(MaximumDepth, depth)

    if Root.Right == Root:
        emit solution copied from partial rows
        if solution limit reached:
            return Stop
        return Continue

    column = select active primary column

    if column.Size == 0:
        DeadEnds++
        return Continue

    cover(column)

    try:
        for row = column.Down; row != column; row = row.Down:
            cancellation.ThrowIfCancellationRequested()

            partial.Add(row)
            CandidateRowsVisited++

            coveredByRow = []
            try:
                for node = row.Right; node != row; node = node.Right:
                    cover(node.Column)
                    coveredByRow.Add(node.Column)

                control = search(depth + 1)
            finally:
                for node = row.Left; node != row; node = node.Left:
                    uncover(node.Column)

                partial.RemoveLast()
                Backtracks++

            if control == Stop:
                return Stop
    finally:
        uncover(column)

    return Continue
```

The concrete code does not need `coveredByRow`; the row's circular links preserve the reverse walk. It is shown only to explain ownership.

## 8. Stop behavior

A solution limit must not short-circuit restoration.

When the last requested solution is found:

1. mark control as `Stop`;
2. return through every recursive frame;
3. execute all row-column uncover operations;
4. uncover each selected primary column;
5. only then return the final result.

Do not use an unchecked `return` from inside a mutation block.

## 9. Cancellation behavior

Cancellation may be checked:

- at search-frame entry;
- before trying each candidate row.

Every mutation must have an enclosing restoration path. If cancellation throws, `finally` blocks restore the entire structure before the exception escapes.

CLI maps cancellation to exit code 130.

## 10. Solution semantics

A solution is found when no active primary columns remain.

Secondary columns may remain vertically populated and horizontally detached from root; this does not prevent success.

The selected row list is copied into immutable result objects. Do not expose live nodes.

## 11. Edge cases

### No primary columns

The empty selected-row set is one valid solution.

### Primary column with no nodes

The problem is unsatisfiable. The branch ends immediately.

### Zero rows

- with primary columns: zero solutions;
- with no primary columns: one empty solution.

### Duplicate row patterns

Rows remain distinct choices. Solutions differing only by row identity remain distinct.

### Row with only secondary columns

It can never be selected directly because no secondary column is chosen. Such a row is useless for this generalized exact-cover formulation and should be rejected or warned by validation. For MVP, parser-created rows must touch at least one primary column; direct API validation should emit an error `EC009 RowContainsNoPrimaryColumn`.

Add this diagnostic to the implementation even though the base diagnostic list may be extended.

## 12. Structural validator

`DlxStructureValidator` must verify:

- `Left.Right` and `Right.Left` symmetry;
- `Up.Down` and `Down.Up` symmetry;
- all active header traversal returns to root;
- no secondary header appears in root traversal;
- vertical traversal returns to each header;
- observed active vertical count equals `Size`;
- every data node's `Column` is the traversed header;
- horizontal row traversal returns to start;
- every row node has the same `RowIndex`;
- traversal does not exceed a defensive maximum derived from node count.

Use reference identity for visited-node sets in tests/debug validation.

## 13. Restoration test fingerprint

Before search, tests should capture for every node:

```text
node -> (Left, Right, Up, Down, Column, RowIndex)
```

After complete search, solution-limit search, and cancellation unwind, compare every field by reference/value. No new node may replace an original node.
