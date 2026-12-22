# Code review checklist

## Correctness

- [ ] Does the code satisfy the stated behavior?
- [ ] Are null, empty, duplicate, and out-of-range cases handled?
- [ ] Are calculations performed with an appropriate numeric type?
- [ ] Are errors explicit and actionable?

## Design

- [ ] Does each type have one clear responsibility?
- [ ] Are interfaces justified by a real variation point or boundary?
- [ ] Is inheritance modeling a genuine "is-a" relationship?
- [ ] Is state immutable where practical?
- [ ] Are abstractions simpler than the problem they solve?

## C# and .NET

- [ ] Are nullable annotations meaningful rather than suppressed?
- [ ] Are `async` calls awaited and cancellation propagated?
- [ ] Is shared mutable state protected correctly?
- [ ] Is LINQ enumeration intentional and not accidentally repeated?
- [ ] Are resources disposed when required?

## Tests and maintainability

- [ ] Do tests assert observable behavior rather than private implementation details?
- [ ] Are important branches and failure paths covered?
- [ ] Are names precise and consistent?
- [ ] Can another developer run the project using the README?
- [ ] Is the documentation honest about what the sample does not implement?
