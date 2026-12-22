# Exercise 04 — Query a fleet with LINQ

**Goal:** practice filters, projections, ordering, grouping, and deferred execution.

## Tasks

Given the fleet from `DemoData`:

1. Select vehicles with at least five seats.
2. Project each vehicle into an anonymous object containing registration, kind, and seat count.
3. Order by seat count descending, then registration ascending.
4. Group by vehicle kind and return a count for each group.
5. Convert one query into query syntax and another into method syntax.
6. Demonstrate deferred execution by changing a source collection before enumerating a query.

## Acceptance criteria

- The query returns the expected values for an empty fleet and a populated fleet.
- The projection does not mutate the source entities.
- Materialization with `ToArray` or `ToList` is deliberate.

## Break it

Enumerate the same query more than once. What happens if the source is mutable or expensive to enumerate? Explain when to materialize.

## Explain it

What is deferred execution? Does LINQ automatically make a query faster or parallel?
