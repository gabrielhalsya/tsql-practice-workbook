# Exercise 05 — Make asynchronous work reliable

**Goal:** practice task coordination, cancellation, and shared-state safety.

## Tasks

1. Implement an asynchronous inspection method that accepts a `CancellationToken`.
2. Run several independent inspections with `Task.WhenAll`.
3. Propagate a caller-provided token through every asynchronous operation.
4. Handle `OperationCanceledException` at the orchestration boundary.
5. Compare an unsynchronized counter with `Interlocked.Increment` in a test or controlled experiment.
6. Add a concurrency limit so the program does not start an unbounded number of operations.

## Acceptance criteria

- All started tasks are awaited or otherwise observed.
- Cancellation is cooperative and does not rely on forcibly aborting a thread.
- Shared state is updated atomically or protected by a clear synchronization strategy.
- The normal path and cancellation path are both testable.

## Break it

Cancel before work starts, during the first operation, and after work completes. Confirm that each result is intentional and no task exception is lost.

## Explain it

Why does `async`/`await` not automatically mean parallel execution? When would `Task.Run` be appropriate, and when would it be unnecessary?
