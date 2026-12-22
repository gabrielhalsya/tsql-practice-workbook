# Exercise 01 — Extend the vehicle model

**Goal:** practice encapsulation, inheritance, polymorphism, records, structs, and the factory pattern.

## Scenario

The fleet now needs an electric vehicle type. It has a daily rental rate, a one-time driver fee, and a charging surcharge per rental day.

## Tasks

1. Add an `Electric` member to `VehicleKind`.
2. Create an `ElectricVehicle` that validates all monetary inputs and implements the same pricing contract.
3. Add an immutable `ElectricVehicleDraft` record.
4. Teach `VehicleFactory` to create the new type.
5. Add tests for the normal price, zero quantity, negative price components, and registration normalization.
6. Confirm existing SUV, taxi, and jet tests still pass.

## Acceptance criteria

- Existing callers still use the `Vehicle` contract.
- The factory is the only place that chooses the concrete type from a draft.
- Money remains `decimal`.
- Invalid input fails at the construction or pricing boundary.
- The new test cases prove both expected output and rejection behavior.

## Break it

Try a blank registration, a negative surcharge, a zero-day rental, and a draft type the factory does not recognize. Explain which layer should reject each value.

## Explain it

Why is this factory useful here? At what point would another factory abstraction become unnecessary ceremony?
