# Exercise 06 — Interview katas

Solve each problem without opening a previous solution. Write tests first or immediately after the first working implementation. For every kata, state time and space complexity.

## Warm-up

### 1. First non-repeating character

Given a string, return the first character that appears exactly once. Decide how to handle null, empty input, and casing. Target: O(n) time.

### 2. Valid parentheses

Given a string containing `()[]{}`, determine whether the brackets are balanced and correctly nested. Target: O(n) time and O(n) auxiliary space.

### 3. Two sum

Given an integer array and target, return the indices of two different elements whose values sum to the target. Define what to return when no solution exists. Target: O(n) expected time.

## Intermediate

### 4. Merge overlapping intervals

Given intervals `[start, end]`, merge all overlapping intervals. Clarify whether touching endpoints count as overlap. Target: O(n log n) time after sorting.

### 5. Longest substring without repeating characters

Return the length of the longest substring containing no repeated characters. Target: O(n) time using a sliding window.

### 6. Top K frequent values

Return the K most frequent integers. Define tie-breaking behavior. Discuss a heap-based approach and a bucket-based approach.

## Engineering judgment

### 7. Design a bounded worker

Design a component that processes many independent asynchronous jobs but runs no more than N at once. Explain cancellation, failure handling, and backpressure.

### 8. Design an in-memory cache

Define expiration, capacity, concurrency, and eviction behavior before choosing a data structure. Explain what would change if the cache had to be distributed.

## Required submission for every kata

- Problem restatement and assumptions.
- A straightforward approach and its complexity.
- The chosen implementation and why it is better for the stated constraints.
- Tests for normal, boundary, duplicate, and invalid cases.
- A two-minute verbal explanation.

Use [`../../docs/INTERVIEW-PLAYBOOK.md`](../../docs/INTERVIEW-PLAYBOOK.md) for the response structure and scoring rubric.
