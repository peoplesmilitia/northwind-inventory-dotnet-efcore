# Receive Shipment Workflow -- Architecture Notes

**Written by:** Aviral Singh Chhachhiya

This file is yours. Nobody else on the team edits it. Answer each heading in 2 to 4 sentences,
about your own code, then delete the prompt text in *italics*. Step 9 of your workflow page,
**Lab 3 — Receive Shipment**, explains what each heading needs. It is read with your code,
together with your part of the team `README.md`.

## The transaction

The transaction in `ReceiveShipmentAsync` starts at `BeginTransactionAsync()` right after the basic input checks pass, and it ends at `CommitAsync()` once `SaveChangesAsync()` finishes. Inside the transaction, it creates one new `Shipment` row, adds one `ShipmentLine` row for each item, and adds the received quantity to `UnitsInStock` on each matching `Product` row. I run the input checks before `BeginTransactionAsync()` so bad requests fail right away without opening a transaction or locking database rows we do not need.

## Concurrency conflict handling

When another user updates and saves the same `Product` first, `SaveChangesAsync()` throws a `DbUpdateConcurrencyException`. My catch block rolls back the transaction with `RollbackSafelyAsync`, checks `GetDatabaseValuesAsync()` to see if the product was deleted or what the new stock is, clears the change tracker, and returns a `ConcurrencyConflict` error. It sits above the general `catch (Exception)` block because C# checks catch blocks from top to bottom, and `DbUpdateConcurrencyException` is a type of `Exception`. If it were below, the general catch would grab it first and return `ReceiveShipmentFailed` instead.

## Error handling

`ReceiveShipmentAsync` returns `EmptyShipment` when there are no items, `InvalidQuantity` when any quantity is zero or less, `InvalidCost` when any unit cost is zero or less, and `DuplicateProduct` when the same product is added twice. It also returns `SupplierNotFound` if the supplier does not exist, `ProductNotFound` if a product does not exist, `WrongSupplier` if a product belongs to a different supplier, `ConcurrencyConflict` if another user changed or deleted a product while saving, and `ReceiveShipmentFailed` if something else goes wrong. On the `/receive-shipment` page, each error shows up below the submit button in a red alert box with the error code and message, and the user keeps all the items they already added.

## One decision

I chose to block duplicate product IDs up front before opening the transaction and clear `_context.ChangeTracker` whenever the method finishes or fails instead of letting duplicate lines through and keeping tracked entities in memory. I rejected allowing duplicate lines and leaving entities tracked because updating the same `Product` twice in one request makes stock updates messy, and leftover tracked entities can hold old row versions on the next request. lines and leaving entities tracked because updating the same `Product` twice in one request makes stock updates messy, and leftover tracked entities can hold old row versions on the next request.