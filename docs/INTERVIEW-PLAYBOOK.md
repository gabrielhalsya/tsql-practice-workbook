# Interview playbook

A good interview answer is a short engineering argument supported by a working example.

## The answer structure

1. **Clarify:** restate the input, output, constraints, and ambiguous cases.
2. **Model:** choose the data structure or abstraction and explain why.
3. **Plan:** describe the algorithm before writing code.
4. **Implement:** produce readable code with deliberate names.
5. **Verify:** walk through a normal case, a boundary case, and an invalid case.
6. **Analyze:** state time and space complexity; mention meaningful trade-offs.

## C# topics to be ready to explain

| Topic | Explain clearly |
|---|---|
| `class` vs `struct` | reference semantics vs value semantics, copying, default values, and when not to use a struct |
| `record` | value-based equality and concise data modeling; a record is not automatically deeply immutable |
| interface vs abstract class | capability contract vs shared state or implementation |
| `virtual` / `override` | runtime polymorphism and the cost of expanding inheritance hierarchies |
| generics and constraints | type safety, reuse, and what the compiler can guarantee |
| delegate vs event | callable behavior vs publisher-controlled notification subscription |
| LINQ | composition, deferred execution, materialization, and repeated enumeration |
| `async` / `await` | asynchronous coordination, not automatic parallelism |
| `Task.WhenAll` | joining independent asynchronous operations and observing failures |
| cancellation token | cooperative cancellation and ownership of cancellation requests |
| `lock` / `Interlocked` | mutual exclusion vs atomic operations on supported values |
| exceptions | exceptional control flow, validation boundaries, and preserving useful context |

## What interviewers often look for

- Did you ask about constraints before choosing an algorithm?
- Can you state complexity accurately?
- Did you account for empty input, duplicates, and overflow?
- Is mutation controlled and ownership clear?
- Is the solution more complicated than the problem?
- Can you test the behavior without depending on console output?
- Can you name a real limitation of your design?

## Practice rubric

Score each category from 0 to 2:

- Correctness: 0 = incorrect, 1 = happy path only, 2 = important edge cases covered.
- Clarity: 0 = hard to follow, 1 = understandable, 2 = names and structure communicate intent.
- Reasoning: 0 = no plan, 1 = partial explanation, 2 = trade-offs and complexity are clear.
- Verification: 0 = no tests, 1 = a normal case, 2 = normal, boundary, and invalid cases.

A score of 6/8 is a useful minimum for a first pass. Repeat the problem later without looking at the previous solution.
