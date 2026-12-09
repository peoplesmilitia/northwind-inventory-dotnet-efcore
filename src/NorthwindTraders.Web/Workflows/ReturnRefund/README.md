# Return / Refund Workflow -- Architecture Notes

**Written by:** Sukhmanpreet Singh

This file is yours. Nobody else on the team edits it. Answer each heading in 2 to 4 sentences,
about your own code, then delete the prompt text in _italics_. Step 9 of your workflow page,
**Lab 3 — Return / Refund**, explains what each heading needs. It is read with your code,
together with your part of the team `README.md`.

## The transaction

_Explain where the transaction in `ProcessReturnAsync` begins and ends, and which rows it writes:
each `OrderDetail`'s `Quantity`, its `IsRemoved` when it reaches 0, each `Product`'s `UnitsInStock`, and the `Order`'s `Subtotal`, `Gst` and `Total`. Then explain why your
validation checks run before `BeginTransactionAsync()`._

The transaction starts at line 68, using .BeginTransactionAsync() and it ends with . CommitAsync() at line 119. If it failes then it goes to catch where rollback is done and finally disposed in finally.
It writes changes the quantity left for an item in order, and it switch IsRemoved flag to true if quantity of an item after after return reaches 0.
It also increase the units in stock for that product by the amount of return and recalculate the total.

The validation checks run before transaction because running database query with invalid information is not good use of resources.
Another benefit is that the database keep the lock on data for shorter period, because nothing is waiting for task not related to transactions. Also, errors comes out predictable.

## Concurrency conflict handling

_Explain what your `DbUpdateConcurrencyException` catch does when another user saved the same
`Order` or `Product` first, and why it sits above your general `catch`._
It get the first entry that loses the race. Then gets all the database columns from current context using GetDatabaseValuesAsync. It adds the column name to a list whichever was edited by another user. If skip RowVersion, because this always change. All this happen in try catch so that if GetDatabaseValuesAsync throws then the error doesnt reach the page and crash it. Then it rollback the transaction , reset the tracker and send a friendly message using bys pattern.

## Error handling

_Name each error code `ProcessReturnAsync` can return, and when each one happens. Say what
your page shows the user for each._

- EmptyReturn => return with no lines and shows `Add at least one product to return.`
- InvalidQuantity => return quantity is 0 or negetive and shows `Product 1: quantity must be at least 1.`
- DuplciateProduct => if product appears in more than one line and shows `Product {returnLine.ProductId}: appears more than once.`
- EmptyOrder => it fires when the return would remove every active line and shows `This return would remove every line from order {orderId}. At least one line must stay on the order.`
- OrderNotFound => if the order is not found with orderId given and shows `Order 2 does not exist`
- ProductNotOnOrder => if the product is not found with that order and shows `Item with Id 5 not on this order`
- ReturnExceedsOrdered => if return amount exceeds the quantity available on order and shows `Cannot return more quantity for item with id 5 than ordered.`
- ConcurrencyConflict => if the two users edit same item, the next time user A try to return looses and find that order was changed since it was accessed earlier and shows `Order 2 was changed by another user. Change: (Gst, Subtotal, Total) Nothing was saved. Reload and try again.` or `Order 2 was changed by another user. Nothing was saved. Reload and try again.` It depends on if the try catch passes and get the changed properties.
- Internal => catch all message and shows `Return failed`

## One decision

_Describe one choice you made and one alternative you rejected, with the reason._
For duplicate line check, I have used HashSet<int>. First I tried to use HashSet<ReturnLine> but it didnt work because return line is a record and HashSet will compare every property in record, which coult never be same. And the main point is to find duplicate products mentioned in more than one line. So then I choose to go with HashSet<int> and use only product ids from lines list.
