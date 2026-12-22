# Exercise 03 — Compose behavior with delegates and events

**Goal:** practice callable behavior, callbacks, and publisher/subscriber boundaries.

## Tasks

1. Add a `PricingRule` delegate that takes a subtotal and returns a new amount.
2. Implement a fixed discount and a percentage discount.
3. Allow a caller to pass a `Func<decimal, decimal>` into a pricing service without changing the vehicle classes.
4. Subscribe two handlers to `RentalDesk.VehicleRented` and verify that both receive the event.
5. Unsubscribe one handler and verify only the remaining handler is called.

## Acceptance criteria

- The pricing service does not know the implementation details of the discount.
- Event subscribers cannot invoke the event directly.
- Tests cover both invocation and unsubscription.
- A delegate with a return value is not used as though every multicast return value is collected.

## Break it

Try a null callback, a discount that returns a negative number, and a subscriber that throws. Decide which behavior belongs in the publisher and which belongs in the subscriber.

## Explain it

When would an event be clearer than passing an `Action<T>`? When would a plain method parameter be simpler than either?
