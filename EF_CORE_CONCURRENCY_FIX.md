# Entity Framework Concurrency Fix - Wallet Payment

## ?? Error Encountered

```json
{
    "error": {
        "code": "SERVER_ERROR",
        "message": "An error occurred while processing wallet payment: The database operation was expected to affect 1 row(s), but actually affected 0 row(s); data may have been modified or deleted since entities were loaded."
    }
}
```

**Error Type**: Optimistic Concurrency Exception  
**Root Cause**: Attempting to update entities that were never saved to the database

---

## ?? Root Cause Analysis

### The Problem

In the `ProcessWalletPaymentCommandHandler`, the code was:

1. **Creating** new Payment and WalletPayment entities with `AddAsync()`
2. **Modifying** them by calling `MarkAsCompleted()`
3. **Attempting to Update** them with `UpdateAsync()`

```csharp
// ? WRONG APPROACH
await _unitOfWork.PaymentRepository.AddAsync(payment, cancellationToken);  // Added as NEW
payment.MarkAsCompleted(transactionRef);                                    // Modified
await _unitOfWork.PaymentRepository.UpdateAsync(payment, cancellationToken); // ? ERROR!
```

### Why This Fails

Entity Framework Core tracks entity states:
- **Added**: Entity is new and will be inserted on SaveChanges
- **Modified**: Entity exists in DB and will be updated on SaveChanges
- **Unchanged**: Entity exists but no changes detected

When you call `AddAsync()`, EF Core marks the entity as **Added**.  
When you call `UpdateAsync()` on an **Added** entity, EF Core expects it to already exist in the database (because Update means modify existing row), but it doesn't exist yet, causing the "expected to affect 1 row but affected 0" error.

---

## ? Solution

### The Fix

**Remove unnecessary `UpdateAsync()` calls** for newly created entities. Entity Framework Core automatically tracks changes to entities, so you don't need to call `UpdateAsync()` after modifying them.

```csharp
// ? CORRECT APPROACH
await _unitOfWork.PaymentRepository.AddAsync(payment, cancellationToken);  // Added as NEW
payment.MarkAsCompleted(transactionRef);                                    // Modified (tracked automatically)
// NO UpdateAsync() needed! EF Core tracks the change

await _unitOfWork.SaveChangesAsync(cancellationToken);  // Both insert AND modifications saved
```

---

## ??? Changes Made

### File: `ProcessWalletPaymentCommandHandler.cs`

**Before:**
```csharp
await _unitOfWork.PaymentRepository.AddAsync(payment, cancellationToken);
await _unitOfWork.WalletPaymentRepository.AddAsync(walletPayment, cancellationToken);

var transactionRef = $"WALLET-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

payment.MarkAsCompleted(transactionRef);
walletPayment.MarkAsCompleted(transactionRef);

await _unitOfWork.PaymentRepository.UpdateAsync(payment, cancellationToken);        // ? WRONG
await _unitOfWork.WalletPaymentRepository.UpdateAsync(walletPayment, cancellationToken); // ? WRONG
```

**After:**
```csharp
await _unitOfWork.PaymentRepository.AddAsync(payment, cancellationToken);
await _unitOfWork.WalletPaymentRepository.AddAsync(walletPayment, cancellationToken);

var transactionRef = $"WALLET-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

// Mark as completed - EF Core will track these changes automatically
payment.MarkAsCompleted(transactionRef);
walletPayment.MarkAsCompleted(transactionRef);

// NO NEED to call UpdateAsync - entities are already tracked by EF Core!
// Changes will be saved when SaveChangesAsync is called
```

---

## ?? Understanding Entity Framework Core Change Tracking

### How EF Core Tracks Changes

1. **When you load an entity from the database** (e.g., `GetByIdAsync`), EF Core tracks it
2. **When you modify properties** on a tracked entity, EF Core detects the changes
3. **When you call `SaveChangesAsync()`**, EF Core generates SQL for all tracked changes

### Entity States Flow

```
New Entity
    ? AddAsync()
[Added State] ? Properties modified ? [Added + Modified Properties]
    ? SaveChangesAsync()
INSERT with all properties ? Database

Existing Entity
    ? GetByIdAsync()
[Unchanged State] ? Properties modified ? [Modified State]
    ? SaveChangesAsync()
UPDATE changed properties ? Database
```

### When to Use UpdateAsync()

**Use `UpdateAsync()` ONLY when:**
- ? Entity was loaded from database (e.g., `GetByIdAsync`, `FindAsync`)
- ? You want to explicitly mark an untracked entity as modified

**DO NOT use `UpdateAsync()` when:**
- ? Entity was just created with `AddAsync()`
- ? Entity is already tracked by EF Core context

---

## ?? Testing the Fix

### Test Request
```bash
curl 'https://localhost:55823/api/Auth/payment/wallet' \
  -H 'authorization: Bearer YOUR_JWT_TOKEN' \
  -H 'content-type: application/json' \
  --data-raw '{
    "subscriptionPlanId": "22222222-2222-2222-2222-222222222222",
    "phoneNumber": "01004303936",
    "walletProvider": "Fawry",
    "offerCode": "SDGTR"
  }' \
  --insecure
```

### Expected Success Response
```json
{
  "value": {
    "paymentId": "guid",
    "walletPaymentId": "guid",
    "status": "Completed",
    "amount": 99.99,
    "currency": "EGP",
    "phoneNumber": "01004303936",
    "walletProvider": "Fawry",
    "transactionReference": "WALLET-A1B2C3D4",
    "message": "Wallet payment processed successfully! Your subscription is now active.",
    "subscriptionActivated": true,
    "profileCreated": true
  },
  "isSuccess": true
}
```

---

## ?? Database Verification

After successful payment, verify records:

### 1. Payment Record
```sql
SELECT * FROM Payments 
WHERE UserId = 'your-user-id' 
ORDER BY CreatedAt DESC;
```

Expected:
- Status = "Completed"
- TransactionId = "WALLET-XXXXXXXX"
- CompletedAt is set

### 2. WalletPayment Record
```sql
SELECT * FROM WalletPayments 
WHERE UserId = 'your-user-id' 
ORDER BY CreatedAt DESC;
```

Expected:
- Status = "Completed"
- TransactionReference = "WALLET-XXXXXXXX"
- CompletedAt is set

### 3. Verify All Changes Saved
```sql
-- Should see payment, wallet payment, subscription, and profile all created
SELECT 
    (SELECT COUNT(*) FROM Payments WHERE UserId = 'your-user-id') as PaymentCount,
    (SELECT COUNT(*) FROM WalletPayments WHERE UserId = 'your-user-id') as WalletPaymentCount,
    (SELECT COUNT(*) FROM UserSubscriptions WHERE UserId = 'your-user-id' AND IsActive = 1) as ActiveSubscriptionCount,
    (SELECT COUNT(*) FROM Profiles WHERE UserId = 'your-user-id') as ProfileCount;
```

Expected result: All counts should be >= 1

---

## ?? Transaction Flow After Fix

```
1. Begin Transaction
   ?
2. Create Payment entity (AddAsync)
   ? Marked as [Added]
   ?
3. Create WalletPayment entity (AddAsync)
   ? Marked as [Added]
   ?
4. Call payment.MarkAsCompleted()
   ? EF Core tracks property changes on [Added] entity
   ?
5. Call walletPayment.MarkAsCompleted()
   ? EF Core tracks property changes on [Added] entity
   ?
6. Activate subscription (AddAsync for new subscription)
   ? Marked as [Added]
   ?
7. Create profile (AddAsync)
   ? Marked as [Added]
   ?
8. Update user (UpdateAsync - user was loaded from DB)
   ? Marked as [Modified]
   ?
9. SaveChangesAsync()
   ? Generates SQL for ALL tracked changes:
      - INSERT Payment
      - INSERT WalletPayment
      - INSERT UserSubscription
      - INSERT Profile
      - UPDATE User
   ?
10. Commit Transaction
    ? All changes saved atomically
```

---

## ?? Key Takeaways

### ? Do This
- Call `AddAsync()` for new entities
- Modify properties directly on tracked entities
- Call `SaveChangesAsync()` to persist all changes
- Use transactions for multiple related operations

### ? Don't Do This
- Don't call `UpdateAsync()` on entities you just added with `AddAsync()`
- Don't manually track state changes - let EF Core do it
- Don't call `SaveChangesAsync()` multiple times unnecessarily

### ?? Best Practice
```csharp
// Pattern for new entities
var entity = new MyEntity { /* properties */ };
await repository.AddAsync(entity);

// Modify properties - EF Core tracks automatically
entity.SomeProperty = newValue;
entity.SomeMethod(); // Methods that modify properties

// Save once at the end
await unitOfWork.SaveChangesAsync();
```

---

## ?? Similar Issues to Watch For

This same pattern can cause issues in other parts of your codebase. Look for:

```csharp
// ? Anti-pattern to avoid
await AddAsync(entity);
entity.ModifyState();
await UpdateAsync(entity); // WRONG - entity is already tracked!
```

Check these files for similar patterns:
- `ProcessCardPaymentCommandHandler.cs` (already correct)
- Any other payment processors
- Entity creation + immediate modification patterns

---

## ? Build Status
? **Build Successful** - All changes compile without errors

---

## ?? Further Reading

- [EF Core Change Tracking](https://learn.microsoft.com/en-us/ef/core/change-tracking/)
- [Understanding Entity States](https://learn.microsoft.com/en-us/ef/core/change-tracking/entity-entries)
- [Optimistic Concurrency](https://learn.microsoft.com/en-us/ef/core/saving/concurrency)

---

**Summary**: The fix removes unnecessary `UpdateAsync()` calls for newly created entities. Entity Framework Core automatically tracks changes to entities added via `AddAsync()`, so calling `UpdateAsync()` on them causes a concurrency error. Simply modify the properties and call `SaveChangesAsync()` to persist all changes.
