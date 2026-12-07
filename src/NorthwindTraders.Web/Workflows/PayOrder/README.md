# Pay Order Workflow -- Architecture Notes

**Written by:** Aidan Fong

This file is yours. Nobody else on the team edits it. Answer each heading in 2 to 4 sentences,
about your own code, then delete the prompt text in *italics*. Step 9 of your workflow page,
**Lab 3 — Pay Order**, explains what each heading needs. It is read with your code,
together with your part of the team `README.md`.

## The transaction

*Explain where the transaction in `PayOrderAsync` begins and ends, and which rows it writes:
the new `Payment` and the `Order`'s `AmountPaid`. Then explain why your
validation checks run before `BeginTransactionAsync()`.*

The transaction begins in the "try" block in pay order async and ends when it is commited with CommitAsync.
It writes a new "Payment" object with the OrderId, PaymentData, and Amount. It also adds the amount to the AmountPaid.
Before the BeginTransactionAsync(), the method validates the amount, which must be greater than zero and no more than 2 decimal places.

## Concurrency conflict handling

*Explain what your `DbUpdateConcurrencyException` catch does when another user saved the same
`Order` first, and why it sits above your general `catch`.*

DbUpdateConcurrencyException handles the situation when 2 people place a payment on the same order at the same time.
The exception rolls back the transaction and clears any changes. It then shows the user a semantic error message from 
the entry that "won" the race with the update. It sits above the general catch because it is a more specific exception,
so we would want to show the user specifically what happened rather than showing the default message.

## Error handling

*Name each error code `PayOrderAsync` can return, and when each one happens. Say what
your page shows the user for each.*

Error code: InvalidAmount
Triggers: When The payment amount is negative or has more than 2 decimal places
Shows: "The payment amount must be positive and have no more than 2 decimal places"

Error code: OrderNotFound
Triggers: When the inputted order id is not found in the db
Shows: "Order with ID {orderId} not found."

Error code: Overpayment
Triggers: When the user makes a payment that exceeds the balance owed
Shows: "The payment of {amount:C} is more than the balance owed of {order.Balance:C}."

Error code: ConcurrencyConflict
Triggers: When 2 users enter a payment for the same order at the same time
Shows: "Another user changed order #{orderId} at the same time. " +
$"It now shows paid {dbOrder.AmountPaid:C} and balance {dbOrder.Balance:C}."

## One decision

*Describe one choice you made and one alternative you rejected, with the reason.*

For my DbUpdateConcurrencyException, I chose to do an early return with the rollback, clear and message with the update
if the reading of the entry is successful. Otherwise, there is just a general message also with the rollback and clear.

I rejected the way the RestockService example did the DbUpdateConcurrencyException because it does not give a clear message
and update to what the order stands at now.