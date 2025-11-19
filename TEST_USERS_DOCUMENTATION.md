# Test Users with Subscriptions & Payments

## Seeded Test Users

All test users are **fully activated** and have **completed subscriptions**. You can login with them immediately!

### ?? Login Credentials

All users have the same password for testing: `Subscriber@123`

---

## ?? User 1: Basic Plan (Cash Payment)

**Email:** `ahmedrooshdi@gmail.com`  
**Password:** `Subscriber@123`  
**Role:** Subscriber

### Subscription Details:
- **Plan:** Basic (100 EGP/month)
- **Status:** Active
- **Started:** 30 days ago
- **Expires:** In 30 days
- **Features:**
  - 720p (HD) resolution
  - 1 concurrent stream
  - 1 download device

### Payment History:
- **Payment Method:** Cash
- **Amount:** 100.00 EGP
- **Status:** Completed
- **Transaction ID:** CASH-[guid]
- **Date:** 30 days ago

### Notes:
- ? Email verified
- ? Password set
- ? Plan chosen
- ? Payment completed (Cash)
- ? Subscription active
- ? Onboarding completed
- ? No saved cards

---

## ?? User 2: Standard Plan (Card Payment)

**Email:** `ahmedtalaat20011@gmail.com`  
**Password:** `Subscriber@123`  
**Role:** Subscriber

### Subscription Details:
- **Plan:** Standard (170 EGP/month) ? **Most Popular**
- **Status:** Active
- **Started:** 15 days ago
- **Expires:** In 15 days
- **Features:**
  - 1080p (Full HD) resolution
  - 2 concurrent streams
  - 2 download devices

### Payment History:
- **Payment Method:** Visa ****4242
- **Amount:** 170.00 EGP
- **Status:** Completed
- **Transaction ID:** CARD-[guid]
- **Payment Gateway:** Stripe
- **Date:** 15 days ago

### Saved Cards:
1. **Visa ****4242** (Default) ?
   - Cardholder: Ahmed Talaat
   - Expiry: 12/2026
   - Billing: 123 Tahrir Street, Cairo, Egypt

2. **American Express ****1234**
   - Cardholder: Ahmed Talaat
   - Expiry: 03/2025
   - Billing: 123 Tahrir Street, Cairo, Egypt

### Notes:
- ? Email verified
- ? Password set
- ? Plan chosen
- ? Payment completed (Card)
- ? Subscription active
- ? Onboarding completed
- ? 2 saved cards

---

## ?? User 3: Premium Plan (Card Payment)

**Email:** `ahmed.elgamal.dev22@gmail.com`  
**Password:** `Subscriber@123`  
**Role:** Subscriber

### Subscription Details:
- **Plan:** Premium (240 EGP/month) ?? **Best Quality**
- **Status:** Active
- **Started:** 7 days ago
- **Expires:** In 23 days
- **Features:**
  - 4K (Ultra HD) + HDR resolution
  - Spatial Audio
  - 4 concurrent streams
  - 6 download devices

### Payment History:
- **Payment Method:** MasterCard ****5555
- **Amount:** 240.00 EGP
- **Status:** Completed
- **Transaction ID:** CARD-[guid]
- **Payment Gateway:** Stripe
- **Date:** 7 days ago

### Saved Cards:
1. **MasterCard ****5555** (Default) ?
   - Cardholder: Ahmed Elgamal
   - Expiry: 08/2027
   - Billing: 456 Mohandessin Road, Giza, Egypt

### Notes:
- ? Email verified
- ? Password set
- ? Plan chosen
- ? Payment completed (Card)
- ? Subscription active
- ? Onboarding completed
- ? 1 saved card

---

## ?? Testing Scenarios

### Scenario 1: Login with Basic Plan User (Cash)
```bash
POST /api/auth/login/password
{
  "email": "ahmedrooshdi@gmail.com",
  "password": "Subscriber@123"
}

? Expected: Successful login, JWT token returned
? User has Basic plan subscription
? No saved cards
? Payment history shows cash payment
```

### Scenario 2: Login with Standard Plan User (Card)
```bash
POST /api/auth/login/password
{
  "email": "ahmedtalaat20011@gmail.com",
  "password": "Subscriber@123"
}

? Expected: Successful login, JWT token returned
? User has Standard plan subscription
? 2 saved cards (Visa default, Amex secondary)
? Payment history shows card payment
```

### Scenario 3: Login with Premium Plan User (Card)
```bash
POST /api/auth/login/password
{
  "email": "ahmed.elgamal.dev22@gmail.com",
  "password": "Subscriber@123"
}

? Expected: Successful login, JWT token returned
? User has Premium plan subscription
? 1 saved card (MasterCard)
? Payment history shows card payment
```

### Scenario 4: View Subscription Status
```bash
GET /api/auth/onboarding/status
Authorization: Bearer <token>

Expected Response:
{
  "isSuccess": true,
  "data": {
    "isEmailVerified": true,
    "hasPassword": true,
    "hasChosenPlan": true,
  "hasCompletedOnboarding": true,
    "nextStep": "completed",
    "currentPlanName": "Basic" | "Standard" | "Premium"
  }
}
```

### Scenario 5: View Available Plans
```bash
GET /api/auth/plans

Expected Response:
{
  "isSuccess": true,
  "data": {
    "plans": [
      {
  "id": "guid",
        "name": "Basic",
        "displayName": "Basic",
        "description": "Good video quality in HD (720p)",
      "monthlyPrice": 100.00,
   "currency": "EGP",
        "resolution": "720p (HD)",
        "videoQuality": "Good",
      "hasHDR": false,
        "hasSpatialAudio": false,
        "maxConcurrentStreams": 1,
 "maxDownloadDevices": 1,
        "isPopular": false
      },
      // ... Standard (isPopular: true), Premium
    ]
  }
}
```

### Scenario 6: View Payment History
```bash
GET /api/auth/payment/history
Authorization: Bearer <token>

Expected Response:
{
  "isSuccess": true,
  "data": [
    {
      "id": "payment-guid",
      "createdAt": "2024-12-01T10:00:00Z",
      "paymentType": "Cash" | "Credit/Debit Card",
      "totalPrice": 100.00 | 170.00 | 240.00,
      "currency": "EGP",
      "status": "Completed",
"planName": "Basic" | "Standard" | "Premium",
 "transactionId": "CASH-guid" | "CARD-guid"
    }
  ]
}
```

### Scenario 7: View Saved Cards (User 2 & 3 only)
```bash
GET /api/auth/payment/cards
Authorization: Bearer <token>

Expected Response (User 2):
{
  "isSuccess": true,
  "data": [
    {
      "id": "card-guid",
      "cardHolderName": "Ahmed Talaat",
   "last4Digits": "4242",
      "brand": "Visa",
      "expiryMonth": 12,
      "expiryYear": 2026,
      "isDefault": true,
    "isExpired": false,
      "paymentGateway": "Stripe"
    },
    {
  "id": "card-guid-2",
   "cardHolderName": "Ahmed Talaat",
      "last4Digits": "1234",
      "brand": "American Express",
   "expiryMonth": 3,
      "expiryYear": 2025,
      "isDefault": false,
      "isExpired": false,
      "paymentGateway": "Stripe"
    }
  ]
}

Expected Response (User 1):
{
  "isSuccess": true,
  "data": [] // No cards (paid with cash)
}
```

### Scenario 8: Get Payment Types
```bash
GET /api/auth/payment/types

Expected Response:
{
  "isSuccess": true,
  "data": [
    {
      "id": "guid",
  "name": "Cash",
      "displayNameEn": "Cash",
      "displayNameAr": "????",
      "descriptionEn": "Pay with cash on delivery or at branch",
      "descriptionAr": "????? ????? ??? ??????? ?? ?? ?????"
    },
    {
      "id": "guid",
      "name": "Card",
      "displayNameEn": "Credit/Debit Card",
    "displayNameAr": "????? ??????/???",
      "descriptionEn": "Pay securely with Visa, MasterCard, or American Express",
"descriptionAr": "???? ????? ???????? Visa ?? MasterCard ?? American Express"
    }
  ]
}
```

---

## ?? Database Summary

### Users Table
```
3 Subscriber users (all activated and subscribed)
- ahmedrooshdi@gmail.com ? Basic Plan
- ahmedtalaat20011@gmail.com ? Standard Plan
- ahmed.elgamal.dev22@gmail.com ? Premium Plan
```

### SubscriptionPlans Table
```
3 Plans seeded:
- Basic: 100 EGP/month
- Standard: 170 EGP/month
- Premium: 240 EGP/month
```

### UserSubscriptions Table
```
3 Active subscriptions (1 per user)
All with Status = "Active"
All with valid date ranges (not expired)
```

### Payments Table
```
3 Completed payments:
- 1 Cash payment (User 1)
- 2 Card payments (User 2 & 3)
```

### UserCards Table
```
3 Cards total:
- User 2: 2 cards (Visa default, Amex)
- User 3: 1 card (MasterCard default)
- User 1: 0 cards (paid with cash)
```

### PaymentTypes Table
```
3 Payment types:
- Cash
- Card
- Wallet
```

### PlanTypes Table
```
3 Plan types:
- Basic
- Standard
- Premium
```

---

## ?? Quick Start

1. **Start the application:**
   ```bash
   cd Portal.WebApi
   dotnet run
   ```

2. **Navigate to Swagger:**
   ```
   https://localhost:5001/swagger
   ```

3. **Login with any test user:**
   ```
   POST /api/auth/login/password
   {
     "email": "ahmedrooshdi@gmail.com",
     "password": "Subscriber@123"
   }
   ```

4. **Copy the JWT token from response**

5. **Click "Authorize" in Swagger and paste token:**
   ```
   Bearer <your-token-here>
   ```

6. **Test any authorized endpoint!**

---

## ?? Seed Data Order

Seeders run in this order (in `Program.cs`):

1. ? **PlanTypeSeeder** - Seeds Basic, Standard, Premium types
2. ? **PaymentTypeSeeder** - Seeds Cash, Card, Wallet
3. ? **SubscriptionPlanSeeder** - Seeds 3 plans with features
4. ? **UserSubscriptionSeeder** - Creates subscriptions and payments for 3 users
5. ? **UserCardSeeder** - Adds saved cards for users who paid with card
6. ? **ProfileSeeder** - Creates user profiles (Netflix-style)

---

## ? What's Ready

- ? 3 fully activated subscriber users
- ? Each user has an active subscription
- ? Payment history recorded for all users
- ? Cards saved for users who paid with card
- ? All users can login immediately
- ? All subscriptions are active and not expired
- ? Onboarding completed for all users
- ? Ready for frontend integration

---

## ?? Next Steps for Testing

1. **Test Login Flow**
   - Login with each user
   - Verify JWT token generation
   - Check user claims

2. **Test Subscription Data**
   - Get onboarding status
   - View current plan
   - Check subscription expiry

3. **Test Payment Data**
   - View payment history
   - Check payment details
   - Verify transaction IDs

4. **Test Card Management**
   - Get saved cards (User 2 & 3)
   - Check default card
   - Verify card expiry status

5. **Test Plan Upgrade/Downgrade** (Future)
   - Change plan
   - Process payment
   - Update subscription

---

## ?? Security Notes

- ? All passwords are hashed using BCrypt
- ? Card numbers are NEVER stored (only last 4 digits + token)
- ? CVV is NEVER stored
- ? Payment gateway tokens are simulated (for production, integrate real gateway)
- ? JWT tokens expire after 1 hour (refresh tokens available)

---

**All test users are ready! Start testing! ??**
