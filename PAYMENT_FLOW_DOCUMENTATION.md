# Payment System - Cash & Card Flow

## Overview
The payment system supports **two payment types**:
1. **Cash** - User pays in cash, requires manual confirmation
2. **Card** - User pays with credit/debit card (online payment)

## Database Schema

### Core Tables

#### 1. **PaymentType** (Lookup Table)
Stores available payment methods.

```sql
PaymentTypes
?? Id (Guid, PK)
?? Name (Cash, Card, Wallet)
?? DisplayNameEn
?? DisplayNameAr
?? DescriptionEn
?? DescriptionAr
?? IsActive
```

**Seeded Data:**
- Cash (????)
- Card (????? ??????/???)
- Wallet (????? ?????)

#### 2. **Payment** (Transaction Records)
Stores all payment transactions.

```sql
Payments
?? Id (Guid, PK)
?? UserId (FK ? Users)
?? PaymentTypeId (FK ? PaymentTypes)
?? UserCardId (FK ? UserCards, nullable) ? NEW
?? SubscriptionPlanId (FK ? SubscriptionPlans, nullable)
?? OfferId (FK ? Offers, nullable)
?? TotalPrice (decimal)
?? Currency (EGP)
?? Status (Pending, Processing, Completed, Failed, Cancelled)
?? TransactionId (string, nullable)
?? PaymentMethod (string, e.g., "Visa ****1234")
?? PaymentGateway (string, e.g., "Stripe")
?? CreatedAt
?? CompletedAt
?? CancelledAt
?? MetaData (JSON)
```

#### 3. **UserCards** (Card Details - Tokenized)
Stores user's saved payment cards securely.

```sql
UserCards
?? Id (Guid, PK)
?? UserId (FK ? Users)
?? CardHolderName
?? Last4Digits (only last 4 digits!) ?
?? Brand (Visa, MasterCard, Amex)
?? ExpiryMonth
?? ExpiryYear
?? Token (payment gateway token, NOT card number!) ?
?? PaymentGateway (Stripe, PayPal, Fawry)
?? IsDefault
?? IsActive
?? IsExpired (computed property)
?? Billing Address fields
```

## Payment Flows

### Flow 1: Cash Payment

```mermaid
graph TD
    A[User Selects Plan] --> B[Choose Payment Type: Cash]
    B --> C[POST /api/auth/payment/process]
    C --> D[Create Payment Record]
  D --> E[Status: Pending]
    E --> F[Await Manual Confirmation]
    F --> G[Staff Confirms Payment]
    G --> H[Update Status: Completed]
    H --> I[Activate Subscription]
```

**API Request (Cash):**
```json
POST /api/auth/payment/process
Authorization: Bearer <token>
{
  "subscriptionPlanId": "plan-guid",
  "paymentTypeId": "cash-type-guid",
  "offerCode": "WELCOME10" // optional
}
```

**Response:**
```json
{
  "isSuccess": true,
  "data": {
    "paymentId": "payment-guid",
    "status": "Pending",
    "totalPrice": 100.00,
    "discountAmount": 10.00,
    "finalPrice": 90.00,
    "transactionId": null,
    "message": "Cash payment recorded. Please complete payment to activate subscription."
}
}
```

**Backend Logic (Cash):**
```csharp
// 1. Validate user, plan, payment type
// 2. Apply offer discount if provided
// 3. Create Payment record
var payment = new Payment
{
    UserId = userId,
    PaymentTypeId = cashTypeId,
    UserCardId = null, // No card for cash
    TotalPrice = finalPrice,
    Status = "Pending", // Awaits confirmation
    PaymentMethod = "Cash"
};

// 4. DO NOT activate subscription yet
// 5. Staff must manually confirm payment
```

### Flow 2: Card Payment

```mermaid
graph TD
    A[User Selects Plan] --> B[Choose Payment Type: Card]
    B --> C{Has Saved Card?}
    C -->|No| D[POST /api/auth/payment/cards - Add Card]
    C -->|Yes| E[Select Saved Card]
    D --> E
E --> F[POST /api/auth/payment/process]
    F --> G[Validate Card]
    G --> H[Create Payment Record]
    H --> I[Process with Payment Gateway]
    I --> J{Payment Success?}
    J -->|Yes| K[Status: Completed]
    J -->|No| L[Status: Failed]
    K --> M[Activate Subscription]
```

**Step 1: Add Card (First Time)**
```json
POST /api/auth/payment/cards
Authorization: Bearer <token>
{
  "cardHolderName": "John Doe",
  "cardNumber": "4111111111111111", // ?? Never stored!
  "cvv": "123", // ?? Never stored!
  "expiryMonth": 12,
"expiryYear": 2025,
  "setAsDefault": true
}
```

**Response:**
```json
{
  "isSuccess": true,
  "data": {
    "id": "card-guid",
 "cardHolderName": "John Doe",
    "last4Digits": "1111", // ? Only last 4 digits stored
    "brand": "Visa",
    "expiryMonth": 12,
  "expiryYear": 2025,
    "isDefault": true,
    "isExpired": false,
    "paymentGateway": "Simulated"
  }
}
```

**Step 2: Process Card Payment**
```json
POST /api/auth/payment/process
Authorization: Bearer <token>
{
  "subscriptionPlanId": "plan-guid",
  "paymentTypeId": "card-type-guid",
  "userCardId": "card-guid", // ? Required for card payments
  "offerCode": "WELCOME10" // optional
}
```

**Response:**
```json
{
  "isSuccess": true,
  "data": {
    "paymentId": "payment-guid",
    "status": "Completed",
    "totalPrice": 170.00,
    "discountAmount": 17.00,
  "finalPrice": 153.00,
    "transactionId": "CARD-payment-guid",
    "message": "Card payment processed successfully. Your subscription is now active!"
  }
}
```

**Backend Logic (Card):**
```csharp
// 1. Validate user, plan, payment type
// 2. VALIDATE CARD - required for card payments
if (paymentType.Name == "Card")
{
    if (!request.UserCardId.HasValue)
        return Error("CARD_REQUIRED", "Card selection is required");
        
    var card = await GetCard(request.UserCardId.Value);
if (card == null || card.IsExpired || card.UserId != userId)
        return Error("INVALID_CARD", "Card is not valid");
}

// 3. Create Payment record with card link
var payment = new Payment
{
    UserId = userId,
PaymentTypeId = cardTypeId,
    UserCardId = cardId, // ? Link to card
    TotalPrice = finalPrice,
    Status = "Processing",
  PaymentMethod = $"{card.Brand} ****{card.Last4Digits}",
    PaymentGateway = card.PaymentGateway
};

// 4. Process payment with gateway (Stripe/PayPal)
// In production: var result = await PaymentGateway.ChargeAsync(card.Token, amount);
// For now: Simulate success

// 5. If successful, mark as completed and activate subscription
payment.MarkAsCompleted($"CARD-{payment.Id}");
await ActivateSubscription(user, plan);
```

## Security Considerations

### ?? NEVER Store:
- ? Full card numbers
- ? CVV/CVC codes
- ? Raw card data

### ? DO Store:
- ? Last 4 digits only
- ? Payment gateway token (NOT card number)
- ? Card metadata (brand, expiry, holder name)

### Card Flow:
```
User enters card ? Sent to Payment Gateway ? Gateway returns token ? Store token
 ? Store last 4 digits
      ? NEVER store full number
```

## API Endpoints

### Payment Management
```
GET    /api/auth/payment/types      - Get available payment methods
POST   /api/auth/payment/process    - Process payment (cash or card)
GET    /api/auth/payment/history  - Get user's payment history
```

### Card Management
```
POST   /api/auth/payment/cards      - Add new card (tokenization happens here)
GET    /api/auth/payment/cards      - Get user's saved cards
DELETE /api/auth/payment/cards/{id} - Remove card
PUT    /api/auth/payment/cards/{id}/default - Set card as default
```

## Complete Example Flow

### Scenario: User Subscribes with Card Payment

```javascript
// 1. User registers and verifies email (already completed)

// 2. User chooses Standard plan
POST /api/auth/plans
? Returns: Basic (100 EGP), Standard (170 EGP), Premium (240 EGP)

// 3. Get payment types
GET /api/auth/payment/types
? Returns: Cash, Card, Wallet

// 4. User selects Card payment
// 5. Check if user has saved cards
GET /api/auth/payment/cards
? Returns: [] (no cards)

// 6. User adds a card
POST /api/auth/payment/cards
{
  "cardHolderName": "Ahmed Ali",
  "cardNumber": "4111111111111111",
  "cvv": "123",
  "expiryMonth": 12,
  "expiryYear": 2025,
  "setAsDefault": true
}
? Card tokenized and saved (only last 4 digits + token stored)

// 7. Process payment with the saved card
POST /api/auth/payment/process
{
  "subscriptionPlanId": "standard-plan-guid",
  "paymentTypeId": "card-type-guid",
  "userCardId": "card-guid",
  "offerCode": "FIRST10" // 10% discount
}
? Payment processed
? Subscription activated
? User can now access content!

// 8. View payment history
GET /api/auth/payment/history
? Returns all user's payments
```

## Payment Record Example

### Cash Payment Record:
```json
{
  "id": "payment-1-guid",
  "userId": "user-guid",
  "paymentTypeId": "cash-type-guid",
  "userCardId": null, // ? No card for cash
  "subscriptionPlanId": "basic-plan-guid",
  "totalPrice": 90.00,
  "currency": "EGP",
  "status": "Pending",
  "paymentMethod": "Cash",
  "transactionId": null,
  "createdAt": "2024-01-15T10:00:00Z"
}
```

### Card Payment Record:
```json
{
  "id": "payment-2-guid",
  "userId": "user-guid",
  "paymentTypeId": "card-type-guid",
  "userCardId": "card-guid", // ? Linked to user's card
  "subscriptionPlanId": "standard-plan-guid",
  "totalPrice": 153.00,
  "currency": "EGP",
  "status": "Completed",
  "paymentMethod": "Visa ****1234", // ? Brand + last 4 digits
  "paymentGateway": "Stripe",
  "transactionId": "CARD-payment-2-guid",
  "completedAt": "2024-01-15T10:05:00Z",
  "createdAt": "2024-01-15T10:00:00Z"
}
```

## Admin Panel View

For admins to manage cash payments:

```sql
-- View all pending cash payments
SELECT 
    p.Id,
    u.Email AS UserEmail,
    sp.DisplayName AS Plan,
    p.TotalPrice,
    p.CreatedAt,
    p.Status
FROM Payments p
JOIN Users u ON p.UserId = u.Id
JOIN SubscriptionPlans sp ON p.SubscriptionPlanId = sp.Id
JOIN PaymentTypes pt ON p.PaymentTypeId = pt.Id
WHERE pt.Name = 'Cash' AND p.Status = 'Pending'
ORDER BY p.CreatedAt DESC;
```

## Production Integration

For production, integrate with:
- **Stripe** (International cards)
- **PayPal** (Global payment)
- **Fawry** (Egypt local payment)
- **Vodafone Cash** (Mobile wallet)

Replace the simulated payment logic with actual gateway calls.

## Summary

? **Two payment types:** Cash (manual confirmation) and Card (automatic)
? **Payment table:** Stores all transactions with user, plan, payment type, and card details
? **UserCard table:** Securely stores tokenized card information
? **Relationship:** Payment links to UserCard when payment type is Card
? **Security:** Never stores full card numbers, only tokens and last 4 digits
? **Flow:** Clear distinction between cash (pending) and card (completed) payments
