# Start here

## The recommended sequence

### Stage 1 — Read the model before the syntax

Open `src/CSharpFieldcraft/Domain/Vehicles/Vehicle.cs`, then inspect `Suv`, `Taxi`, and `Jet`.

Be able to explain:
- Which state belongs in the base class?
- Which behavior varies by vehicle type?
- Why does `CalculatePrice` validate quantity before calling the derived implementation?
- Why is money represented by `decimal`?

Run `--oop` and compare your prediction with the output.

### Stage 2 — Follow object creation

Read `VehicleDraft`, `IVehicleFactory`, and `VehicleFactory`.

Trace one input record from construction to a validated domain object. Notice that the record communicates input data while the factory decides which concrete class to create.

### Stage 3 — Understand the generic boundary

Read `IEntity`, `IRepository<T>`, and `InMemoryRepository<T>`.

Explain the `where T : class, IEntity` constraint. Then inspect how the repository handles null entities, empty identities, duplicate identities, and missing IDs.

### Stage 4 — Learn behavior composition

Run `--delegates` and `--linq`.

Identify where a method group, lambda, `Predicate<T>`, `Func<T, TResult>`, `Action<T>`, and event subscription are used. Explain deferred execution in the LINQ example.

### Stage 5 — Understand concurrency deliberately

Run `--async` more than once. Compare the explicitly joined dedicated thread with `Task.Run`, then observe `Task.WhenAll`, cancellation, and `Interlocked.Increment`.

Do not assume that starting a task means work has completed. Trace every awaited operation and every cancellation path.

### Stage 6 — Practice without the solution in front of you

Choose an exercise folder. Write your own acceptance criteria and tests before implementation. Use the review checklist in `CODE-REVIEW-CHECKLIST.md` before calling the exercise done.

## Suggested weekly cadence

- Session 1: read and annotate one demo.
- Session 2: reproduce it from memory.
- Session 3: complete its exercise and add tests.
- Session 4: inject invalid inputs and repair edge cases.
- Session 5: explain the design aloud in five minutes, then solve one interview kata.

Adjust the pace to your schedule. Do not skip the explanation step; it exposes gaps that a passing test suite cannot.
