# C# Fieldcraft

**Think in models. Prove it with tests. Explain it like an engineer.**

A practical C# learning lab rebuilt from two study repositories: one focused on object-oriented design and a vehicle case study; the other focused on delegates, generics, lambdas, LINQ, threading, and useful language concepts.

This repository is both a learning path and a starter project. It is intentionally small enough to understand, but structured like a real codebase: a domain model, clear boundaries, runnable demonstrations, focused exercises, and automated tests.

## The Field Loop

Every topic follows the same five moves:

1. **SCAN** — read the goal, vocabulary, and existing example.
2. **PREDICT** — write down what you think the code will do before running it.
3. **IMPLEMENT** — solve the exercise without copying the demonstration.
4. **BREAK** — try invalid input, empty collections, boundary values, and failure paths.
5. **EXPLAIN** — state the trade-off, the complexity, and when you would use the idea at work.

The goal is not to collect syntax. The goal is to build reliable engineering judgment.

## Start here

### Requirements

- .NET 10 SDK
- Any editor or IDE that supports C# (Visual Studio, Rider, or Visual Studio Code with C# tooling)

.NET 10 is the LTS target used by this starter. Check Microsoft's [support policy](https://dotnet.microsoft.com/en-us/platform/support/policy) when choosing an SDK for a new machine.

### Run the demonstrations

```bash
dotnet restore
dotnet build
dotnet run --project src/CSharpFieldcraft -- --all
```

Run one topic at a time:

```bash
dotnet run --project src/CSharpFieldcraft -- --oop
dotnet run --project src/CSharpFieldcraft -- --generics
dotnet run --project src/CSharpFieldcraft -- --delegates
dotnet run --project src/CSharpFieldcraft -- --linq
dotnet run --project src/CSharpFieldcraft -- --async
dotnet run --project src/CSharpFieldcraft -- --language
```

Run the tests:

```bash
dotnet test
```

The executable defaults to `--all` when no argument is supplied. Use `--help` to list commands.

## Learning tracks

| Track | Main ideas | Where to go next |
|---|---|---|
| OOP and design | encapsulation, inheritance, polymorphism, interfaces, factory, records, value types | [`exercises/01-oop`](exercises/01-oop/README.md) |
| Generics and collections | constraints, interfaces, repository pattern, collection contracts | [`exercises/02-generics`](exercises/02-generics/README.md) |
| Delegates and events | `Action`, `Func`, `Predicate<T>`, custom delegates, event subscriptions | [`exercises/03-delegates-events`](exercises/03-delegates-events/README.md) |
| Lambdas and LINQ | deferred execution, filtering, projection, ordering, grouping | [`exercises/04-linq`](exercises/04-linq/README.md) |
| Concurrency | `Task`, `async`/`await`, cancellation, `Task.WhenAll`, `Interlocked` | [`exercises/05-async`](exercises/05-async/README.md) |
| Interview practice | problem solving, edge cases, complexity, verbal walkthroughs | [`exercises/06-interview-katas`](exercises/06-interview-katas/README.md) |

## Repository map

```text
CSharp-Fieldcraft/
├── docs/                         learning guides and engineering checklists
├── exercises/                    independent practice briefs
├── src/CSharpFieldcraft/          runnable demonstration application
│   ├── Demos/                     one entry point per topic
│   ├── Domain/Vehicles/            vehicle model and factory
│   ├── Domain/Contracts/           entity contract
│   ├── Repositories/               generic in-memory repository
│   └── Services/                   pricing and event examples
└── tests/CSharpFieldcraft.Tests/   automated tests for core behavior
```

## Design choices

- **One domain, many concepts.** The vehicle-rental case study gives OOP, factories, records, generics, LINQ, delegates, and pricing a shared context.
- **Use `decimal` for money.** Binary floating-point types are not used for currency calculations.
- **Validate at the boundary.** Invalid registrations, capacities, prices, and quantities fail early with explicit exceptions.
- **Prefer immutable inputs.** Factory drafts are records; vehicle capacity is a `readonly record struct`; domain properties are read-only.
- **Use modern async APIs.** A small joined `Thread` example teaches low-level lifecycle; `Task.Run`, cancellation tokens, `Task.WhenAll`, and `Interlocked` show the higher-level path. The demos never leave work unobserved.
- **Keep the sample honest.** The in-memory repository is deliberately not thread-safe and is not presented as a production persistence layer.
- **Keep dependencies modest.** The app has no third-party runtime dependencies. The test project uses xUnit.

## A useful learning rule

Do not treat a green test as proof that a design is good. Tests prove specific behaviors. Your job is also to inspect naming, ownership, error handling, coupling, and whether the abstraction earns its place.

Read [`docs/START-HERE.md`](docs/START-HERE.md) for the suggested route, [`docs/FIELD-LOOP.md`](docs/FIELD-LOOP.md) for the practice method, and [`docs/INTERVIEW-PLAYBOOK.md`](docs/INTERVIEW-PLAYBOOK.md) before interview drills.

## Source material

The project consolidates the concepts from `Advanced-CSharp-GB` and `CSharpOOPCaseGB`. It preserves their educational intent while reorganizing the code, modernizing the async examples, tightening validation, and correcting defects documented in [`docs/SOURCE-MIGRATION.md`](docs/SOURCE-MIGRATION.md).
