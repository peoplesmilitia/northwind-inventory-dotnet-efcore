# Checkout Workflow -- Architecture Notes

**Written by:** Adam

## The transaction

The transaction in ProcessCheckoutAsync begins with BeginTransactionAsync() once the four up-front checks pass, and it ends at CommitAsync() 
right after a single SaveChangesAsync(). It writes the new Order with its Subtotal, Gst and Total, one new OrderDetail per cart item 
with its UnitPrice taken from Product.UnitPrice, and each Product's lowered UnitsInStock. The checks for EmptyCart, InvalidQuantity, 
DuplicateProduct and ProductDiscontinued run before the transaction because they need nothing 
written and no rollback: a bad cart is refused without opening a transaction at all

## Concurrency conflict handling

When another user saved the same Product first, the save still carries the old RowVersion, so it updates nothing and EF Core throws DbUpdateConcurrencyException.
My catch rolls back the transaction, calls ChangeTracker.Clear(), reads the products' current stock with an AsNoTracking() query so the message can say what changed, 
and returns a failure with the code ConcurrencyConflict. It does not retry, so the other user's stock is never overwritten. 
It sits above the general catch (Exception) because the first matching catch wins and a concurrency exception is also an Exception; in the other order, a conflict would be reported as CheckoutFailed

## Error handling

ProcessCheckoutAsync can return these codes. The page shows each one as Code: message in its single alert area, so the user sees which problem happened

EmptyCart =	The items list is empty
InvalidQuantity = Any quantity is zero or less
DuplicateProduct = The same product is on two lines
ProductDiscontinued = A product in the cart is discontinued
CustomerNotFound = The customer ID does not exist
ProductNotFound = A product ID in the cart does not exist
InsufficientStock =	An item asks for more than UnitsInStock
ConcurrencyConflict = Another user changed a product before this save
CheckoutFailed = Any other exception, such as a database error. The message says nothing was changed

The data page's GetCheckoutDataAsync returns ProductNotFound for an unknown product ID and DataLoadFailed for any other exception, 
and CheckoutData.razor shows them the same way. Both pages also catch any exception themselves, so no stack trace reaches the user

## One decision

I check and collect every product in a first loop, and only lower stock and build the order lines in a second loop. 
I rejected doing both in one loop because a failure on a later item, such as InsufficientStock on the third product, 
would leave the earlier products already changed in the change tracker and would need an extra ChangeTracker.Clear() to undo. 
With two loops, a failed check has changed nothing, so it can return straight away
