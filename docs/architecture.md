# Architecture

## 1. Context

The application transforms a sparse exact-cover problem into a toroidal linked structure, mutates that structure during depth-first search, then restores every mutation during backtracking.

```text
matrix text ──> parser ──> ExactCoverProblem ──> DlxMatrixBuilder
                                                  │
                                                  v
                                            DlxMatrix
                                                  │
                                                  v
                                          DancingLinksSolver
                                            │           │
                                            v           v
                                      solutions       trace events
                                            │           │
                                            └──── CLI formatting
```

N-Queens bypasses text parsing:

```text
N ──> NQueensProblemFactory ──> ExactCoverProblem ──> solver
                                                       │
                                                       v
                                             NQueensBoardRenderer
```

## 2. Project boundaries

### DancingLinks.Core

Owns:

- exact-cover domain types;
- parsing and validation;
- internal DLX structure;
- Algorithm X search;
- trace contracts and non-console formatters;
- N-Queens adapter;
- board rendering.

Must not own:

- process exit codes;
- CLI argument definitions;
- direct console access;
- environment-dependent paths;
- dependency injection setup.

### DancingLinks.Cli

Owns:

- `System.CommandLine` command definitions;
- file opening;
- stdout/stderr selection;
- trace destination creation;
- presentation;
- exit-code mapping;
- Ctrl+C cancellation wiring.

The CLI must contain no Algorithm X logic.

### DancingLinks.Core.Tests

Owns:

- unit tests;
- structural invariant tests through `InternalsVisibleTo`;
- representative CLI process/invocation tests;
- snapshots for stable text output where appropriate.

## 3. Dependency rule

```text
CLI -> Core
Tests -> Core
```

No cycles and no reverse reference.

## 4. Public versus internal design

Public API:

- immutable problem contracts;
- parser and validation facade;
- solver options/results;
- trace interface and event contracts;
- N-Queens factory/renderer.

Internal API:

- nodes;
- column headers;
- root header;
- matrix builder;
- cover/uncover mechanics;
- structure validator.

This prevents consumers from corrupting linked-list invariants.

## 5. Search lifecycle

A single call to `DancingLinksSolver.Solve` owns one mutable DLX matrix.

Recommended lifecycle:

1. validate problem;
2. build matrix;
3. initialize statistics and trace sequence;
4. recursively search;
5. fully unwind;
6. optionally validate final structure;
7. stop stopwatch;
8. return immutable result.

A solver instance should be stateless and reusable. Per-search state belongs in a private nested `SearchContext` or equivalent object.

## 6. Thread safety

- Public problem and result objects are safe to share after construction.
- A single search context is not thread-safe.
- Separate `Solve` calls may run concurrently because they build separate matrices.
- Trace sinks are called synchronously from the search thread.
- Parallel search is outside MVP scope.

## 7. Determinism

For identical problem, options, and cancellation behavior, the implementation must produce the same:

- solution order;
- selected-row order inside each solution;
- statistics counts;
- trace event order;
- textual trace.

Determinism comes from preserving declaration order and avoiding unordered collections in search decisions.

## 8. AOT compatibility

- Avoid reflection.
- Avoid runtime assembly scanning.
- Avoid dynamic code generation.
- Prefer explicit command construction.
- Keep JSON optional; if implemented, use source generation.
- Mark projects as AOT-compatible where valid.
- Native AOT publishing is a release check, not a requirement for `dotnet test`.

## 9. Observability boundary

Tracing is domain instrumentation, not application logging.

The trace answers:

- which column was selected;
- which row was tried;
- what was removed;
- what was restored;
- why a branch failed;
- when a solution was found.

General application logs, telemetry exporters, and logging frameworks are not needed.
