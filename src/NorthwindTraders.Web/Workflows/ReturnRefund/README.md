# Return / Refund Workflow -- Architecture Notes

**Written by:** [Your name]

This file is yours. Nobody else on the team edits it. Answer each heading in 2 to 4 sentences,
about your own code, then delete the prompt text in *italics*. Step 9 of your workflow page,
**Lab 3 — Return / Refund**, explains what each heading needs. It is read with your code,
together with your part of the team `README.md`.

## The transaction

*Explain where the transaction in `ProcessReturnAsync` begins and ends, and which rows it writes:
each `OrderDetail`'s `Quantity`, its `IsRemoved` when it reaches 0, each `Product`'s `UnitsInStock`, and the `Order`'s `Subtotal`, `Gst` and `Total`. Then explain why your
validation checks run before `BeginTransactionAsync()`.*

## Concurrency conflict handling

*Explain what your `DbUpdateConcurrencyException` catch does when another user saved the same
`Order` or `Product` first, and why it sits above your general `catch`.*

## Error handling

*Name each error code `ProcessReturnAsync` can return, and when each one happens. Say what
your page shows the user for each.*

## One decision

*Describe one choice you made and one alternative you rejected, with the reason.*
