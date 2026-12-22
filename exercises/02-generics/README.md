# Exercise 02 — Build a generic repository contract

**Goal:** understand generic constraints and collection boundaries.

## Tasks

1. Add a `Remove(Guid id)` method to `IRepository<T>` and `InMemoryRepository<T>`.
2. Add a `Count` property or method without exposing the internal dictionary.
3. Define the expected behavior for deleting a missing ID.
4. Write tests for successful deletion, missing deletion, and count changes.
5. Add a second entity type unrelated to vehicles and prove the repository still works.

## Acceptance criteria

- The repository remains generic; no vehicle-specific type appears in it.
- The `IEntity` constraint still guarantees identity is available.
- Tests do not depend on dictionary implementation details.

## Break it

Try adding an entity with `Guid.Empty` and adding two entities with the same ID. Decide whether deletion of a missing item should return `false` or throw; document the contract and test it.

## Explain it

What does the generic constraint let the repository do safely? What does it deliberately not guarantee, such as persistence or thread safety?
