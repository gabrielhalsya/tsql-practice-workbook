# The Field Loop

A repeatable method for turning a code example into durable skill.

## 1. SCAN

Read the problem statement, relevant model, and test names. Write down unfamiliar terms. Do not start by copying the solution.

## 2. PREDICT

Before execution, predict output, exceptions, state changes, and order of operations. Predictions make hidden assumptions visible.

## 3. IMPLEMENT

Build the smallest correct version. Keep one responsibility per method. Give the code names that explain intent without comments doing all the work.

## 4. BREAK

At minimum, test:

- null or missing input where applicable;
- empty input and a one-item input;
- zero, negative, minimum, and maximum values;
- duplicate or conflicting state;
- cancellation and failure paths for asynchronous code;
- behavior when the input type is unexpected.

A failure is useful when it reveals an unstated assumption. Turn that assumption into a test or an explicit contract.

## 5. EXPLAIN

Finish by answering:

1. What problem does this concept solve?
2. What trade-off does it introduce?
3. What is the time and space complexity of the important operation?
4. What would change in a production application?
5. What would make you reject this abstraction?

## Completion rule

A lab is complete only when the implementation works, tests cover the important contract, edge cases have been considered, and you can explain the design without reading the code line by line.
