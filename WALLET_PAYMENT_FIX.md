# Wallet Payment Fix Documentation

## Problem Summary
The wallet payment endpoint `/api/Auth/payment/wallet` was failing with:
```json
{
    "error": {
        "code": "SERVER_ERROR",
        "message": "An error occurred while processing wallet payment."
    }
}
```

## Root Cause
**ProfileTypeId Mismatch**: The payment handlers were using a hardcoded ProfileTypeId that didn't exist in the database.

### The Issue:
- **ProfileSeeder.cs** originally used: `Guid.Parse("11111111-1111-1111-1111-111111111111")`
- **SeedData.cs** actually seeds: `Guid.Parse("A1111111-1111-1111-1111-111111111111")`
- **Payment handlers** were using the wrong GUID when creating profiles

This caused a foreign key constraint violation when trying to create a user profile during payment processing.

---

## Changes Made

### 1. ProcessWalletPaymentCommandHandler.cs
**Location**: `Portal.Application/UseCases/Payment/ProcessWalletPayment/ProcessWalletPaymentCommandHandler.cs`

**Changes**:
- ? Added correct ProfileTypeId constant: `A1111111-1111-1111-1111-111111111111`
- ? Updated `CreateDefaultProfileAsync()` to use the correct ProfileTypeId
- ? Added comprehensive error logging throughout the process
- ? Added transaction management for data consistency
- ? Added ProfileType validation before creating profiles
- ? Enhanced error messages with exception details

### 2. ProcessCardPaymentCommandHandler.cs
**Location**: `Portal.Application/UseCases/Payment/ProcessCardPayment/ProcessCardPaymentCommandHandler.cs`

**Changes**:
- ? Same fixes as wallet payment handler for consistency
- ? Better error handling in profile creation

### 3. ProfileSeeder.cs
**Location**: `Portal.Infrastructure/Persistence/Seeders/ProfileSeeder.cs`

**Changes**:
- ? Now references `SeedData.AdultProfileTypeId` and `SeedData.KidProfileTypeId`
- ? Ensures consistency across all seeders

---

## Expected Behavior After Fix

When calling the wallet payment endpoint, the following should happen:

### 1. **Payment Processing**
```
? Validate user exists
? Validate subscription plan is active
? Check wallet payment type is available
? Calculate final price (with discount if offer code provided)
```

### 2. **Database Operations (in transaction)**
```
? Create Payment record (Status: "Processing" ? "Completed")
? Create WalletPayment record
? Generate transaction reference (e.g., "WALLET-A1B2C3D4")
? Mark payment as completed
```

### 3. **Subscription Activation**
```
? Cancel any existing active subscription
? Create new UserSubscription record
? Set subscription dates (start: now, end: +1 month)
? Update user's CurrentSubscriptionPlanId
```

### 4. **Profile Creation**
```
? Verify ProfileType exists in database
? Check if user already has profiles (skip if exists)
? Create default "Adult" profile with email prefix as name
? Set avatar URL to "/avatars/default-adult.png"
```

### 5. **User Status Update**
```
? Mark user payment as completed
? Set HasCompletedOnboarding = true
? Update UserRegistrationProgress
? Save all changes
? Commit transaction
```

### 6. **Success Response**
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

## Testing Checklist

### Prerequisites
1. ? Database must have ProfileType seeded with ID: `A1111111-1111-1111-1111-111111111111`
2. ? Database must have "Wallet" PaymentType active
3. ? Valid subscription plan must exist

### Test Cases

#### Test 1: New User Wallet Payment
```bash
POST https://localhost:55823/api/Auth/payment/wallet
Authorization: Bearer <valid_jwt_token>
Content-Type: application/json

{
    "subscriptionPlanId": "fe3a33a4-9f07-44ff-9fd2-ae24d7d0c64b",
    "phoneNumber": "01004303936",
    "walletProvider": "Fawry",
    "offerCode": "SDGTR"
}
```

**Expected**: 
- ? Payment succeeds
- ? Subscription activated
- ? Profile created
- ? User can login and see profile

#### Test 2: Without Offer Code
```json
{
    "subscriptionPlanId": "fe3a33a4-9f07-44ff-9fd2-ae24d7d0c64b",
    "phoneNumber": "01004303936",
    "walletProvider": "Vodafone Cash"
}
```

**Expected**: 
- ? Full price charged
- ? Payment succeeds

#### Test 3: User with Existing Profile
- Make payment for a user who already has profiles
- **Expected**: Profile creation skipped, payment succeeds

#### Test 4: Invalid Subscription Plan
```json
{
    "subscriptionPlanId": "00000000-0000-0000-0000-000000000000",
    "phoneNumber": "01004303936",
    "walletProvider": "Fawry"
}
```

**Expected**: 
```json
{
    "error": {
        "code": "INVALID_PLAN",
        "message": "Selected subscription plan is not available."
    }
}
```

---

## Database Verification

After successful payment, verify these records exist:

### 1. Payments Table
```sql
SELECT * FROM Payments 
WHERE UserId = '<user_id>' 
ORDER BY CreatedAt DESC;
```

Expected fields:
- Status = "Completed"
- TransactionId starts with "WALLET-"
- PaymentGateway = wallet provider name

### 2. WalletPayments Table
```sql
SELECT * FROM WalletPayments 
WHERE UserId = '<user_id>' 
ORDER BY CreatedAt DESC;
```

Expected fields:
- Status = "Completed"
- TransactionReference starts with "WALLET-"

### 3. UserSubscriptions Table
```sql
SELECT * FROM UserSubscriptions 
WHERE UserId = '<user_id>' 
AND IsActive = 1;
```

Expected:
- Status = "Active"
- EndDate = StartDate + 1 month

### 4. Profiles Table
```sql
SELECT * FROM Profiles 
WHERE UserId = '<user_id>';
```

Expected:
- At least 1 profile exists
- ProfileTypeId = 'A1111111-1111-1111-1111-111111111111'

### 5. Users Table
```sql
SELECT 
    HasCompletedPayment, 
    HasCompletedOnboarding, 
    CurrentSubscriptionPlanId 
FROM Users 
WHERE Id = '<user_id>';
```

Expected:
- HasCompletedPayment = true
- HasCompletedOnboarding = true
- CurrentSubscriptionPlanId = plan GUID

---

## Troubleshooting

### Error: ProfileType not found
**Symptom**: Logs show "ProfileType A1111111-1111-1111-1111-111111111111 not found in database"

**Solution**: Run database seeder
```bash
dotnet ef database update
```

### Error: Wallet payment type not available
**Symptom**: Error code "WALLET_PAYMENT_NOT_AVAILABLE"

**Solution**: Verify PaymentTypes table has "Wallet" entry with IsActive = true

### Error: Transaction rollback
**Symptom**: "Error during transaction for user {UserId}, rolling back"

**Solution**: Check application logs for the specific error that caused rollback. Common causes:
- Foreign key constraint violation
- Null reference exception
- Database connection issue

### View Application Logs
```bash
# Check logs for detailed error information
# Logs will show:
# - Each step of the payment process
# - Validation results
# - Profile creation status
# - Exception details with inner exceptions
```

---

## API Flow Summary

```
1. User Authentication
   ??> JWT Token validated
   
2. Payment Request Validation
   ??> User exists?
   ??> Plan exists and active?
   ??> Wallet payment type available?
   ??> Offer code valid? (optional)
   
3. Begin Database Transaction
   ??> Create Payment record
   ??> Create WalletPayment record
   ??> Mark payment as completed
   ??> Activate subscription
   ?   ??> Cancel existing subscription (if any)
   ?   ??> Create new subscription
   ??> Create default profile
   ?   ??> Verify ProfileType exists
   ?   ??> Check for existing profiles
   ?   ??> Create new profile
   ??> Update user status
       ??> Mark payment completed
       ??> Mark onboarding completed
       ??> Update registration progress
       
4. Commit Transaction
   ??> Return success response

5. User Can Now Login
   ??> Access content with active subscription
```

---

## Logging Improvements

The updated code now logs:
- ? Start of payment process
- ? Each validation step
- ? Payment record creation
- ? Wallet payment record creation
- ? Transaction reference generation
- ? Subscription activation
- ? Profile creation attempts and results
- ? ProfileType validation
- ? User status updates
- ? Transaction commit/rollback
- ? Detailed exception messages with inner exceptions

---

## Next Steps

1. **Test the endpoint** with the curl command provided
2. **Check application logs** for detailed process information
3. **Verify database records** after successful payment
4. **Test user login** with the newly created profile

---

## Related Files Modified

1. `Portal.Application/UseCases/Payment/ProcessWalletPayment/ProcessWalletPaymentCommandHandler.cs`
2. `Portal.Application/UseCases/Payment/ProcessCardPayment/ProcessCardPaymentCommandHandler.cs`
3. `Portal.Infrastructure/Persistence/Seeders/ProfileSeeder.cs`

---

## Configuration Required

Ensure your `appsettings.json` has proper logging configuration:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Portal.Application.UseCases.Payment": "Debug"
    }
  }
}
```

This will provide detailed logs for payment processing.

---

## Success Criteria

? Payment endpoint returns 200 OK with success response  
? User subscription is activated in database  
? User profile is created with correct ProfileTypeId  
? User can login and access content  
? No errors in application logs  
? Transaction is atomic (all succeed or all rollback)  

---

**Note**: After implementing this fix, the payment flow should complete successfully, activate the subscription, and create a default profile for the user, allowing them to login and start using the platform.
