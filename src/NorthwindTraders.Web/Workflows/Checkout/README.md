# Checkout Workflow -- Architecture Notes

**Written by:** [Your name]

This file is yours. Nobody else on the team edits it. Answer each heading in 2 to 4 sentences,
about your own code, then delete the prompt text in *italics*. Step 9 of your workflow page,
**Lab 3 — Checkout**, explains what each heading needs. It is read with your code,
together with your part of the team `README.md`.

## The transaction

*Explain where the transaction in `ProcessCheckoutAsync` begins and ends, and which rows it writes:
the new `Order` with its `Subtotal`, `Gst` and `Total`, one new `OrderDetail` per item, and each `Product`'s `UnitsInStock`. Then explain why your
validation checks run before `BeginTransactionAsync()`.*

## Concurrency conflict handling

*Explain what your `DbUpdateConcurrencyException` catch does when another user saved the same
`Product` first, and why it sits above your general `catch`.*

## Error handling

*Name each error code `ProcessCheckoutAsync` can return, and when each one happens. Say what
your page shows the user for each.*

## One decision

*Describe one choice you made and one alternative you rejected, with the reason.*
