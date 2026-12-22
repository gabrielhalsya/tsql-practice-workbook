# Source migration notes

This repository consolidates the educational ideas from the two uploaded repositories rather than preserving their original project layout line for line.

## Material carried forward

| Original material | Rebuilt location |
|---|---|
| Vehicle base types, SUV, taxi, jet | `src/CSharpFieldcraft/Domain/Vehicles` |
| Vehicle factory and factory interface | `VehicleFactory.cs`, `IVehicleFactory.cs`, and immutable draft records |
| Vehicle record/struct discussion | `VehicleDraft` records and `VehicleCapacity` readonly record struct |
| Generic repository and constraints | `Repositories` and `GenericsDemo` |
| Delegates, `Action`, `Func`, `Predicate<T>` | `DelegatesDemo` |
| Lambda expressions and LINQ query/method syntax | `LinqDemo` and `DelegatesDemo` |
| Threads, thread pool, cancellation, thread safety | `AsyncDemo` and the concurrency exercises; a joined dedicated thread is contrasted with `Task.Run` scheduling |
| `is`, `as`, and value/reference concepts | `LanguageDemo` and the interview playbook |

## Important corrections and design upgrades

- The original lambda method named `IsEvenLambda` returned `number % 2 == 1`, which detects odd values. The rebuilt examples use predicates whose names and behavior agree.
- The original generic employee repository declared a type parameter but stored `Employee` directly. The rebuilt repository stores `T` and constrains `T` to an entity contract.
- The original multicast `Func<int, int, int>` example could be misread as returning every delegate result. A multicast delegate that returns a value returns the final invocation's result; the rebuilt delegate demo focuses on behavior composition and events.
- The original background-thread example changed `IsBackground` after starting the thread. Thread configuration should be set before `Start`.
- The original cancellation sample boxed a token into an object, cast it back, and did not join the worker before disposing the source. The rebuilt version uses cancellation-aware tasks and awaits completion.
- The original thread-pool sample queued work and then allowed the entry point to finish without waiting for that work. The rebuilt version awaits the operations it starts.
- The original unsynchronized counter was a race condition, not a reliable demonstration of a specific result. The rebuilt example uses `Interlocked` for an atomic increment.
- The original `as` example's branch messages and null checks were reversed. The rebuilt example tests the result that was actually produced.
- The original SUV factory passed rental and driver-fee values in the opposite order from the constructor's parameters. The rebuilt factory uses named input properties and tests the resulting values.
- The original vehicle model used nullable numeric fields and `double` for prices. The rebuilt model validates required values and uses `decimal` for currency-like amounts.
- The original `VehicleStruct` was declared as a class, and the original mutable `VehicleRecord` was described as immutable. The rebuilt code uses an actual `readonly record struct` value object and immutable record drafts; the docs explain that records are not automatically deeply immutable.
- The original generic vehicle counter depended on runtime filtering through `OfType<VehicleBase>`. The rebuilt generic repository uses a consistent entity contract, and LINQ filtering is demonstrated separately.

## Deliberate scope limits

This is a teaching starter, not a full rental platform. It has no database, API, authentication, payment processing, persistence transaction, pricing tax law, localization, or production observability. The in-memory repository is not thread-safe. The sample tax calculation is labeled illustrative and is not a jurisdiction-specific tax rule.
