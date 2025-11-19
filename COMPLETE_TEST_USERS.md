# ?? COMPLETE TEST USERS - Ready to Use!

## ?? Quick Reference

All users have password: **`Subscriber@123`**

| # | Email | Plan | Price | Payment | Cards | Status |
|---|-------|------|-------|---------|-------|--------|
| 1 | ahmedrooshdi@gmail.com | Basic | 100 EGP | Cash | 0 | ? Active |
| 2 | ahmedtalaat20011@gmail.com | Standard | 170 EGP | Card | 2 | ? Active |
| 3 | ahmed.elgamal.dev22@gmail.com | Premium | 240 EGP | Card | 1 | ? Active |

---

## ?? User 1: Basic Plan (Cash Payment)

### Login Credentials:
```
Email: ahmedrooshdi@gmail.com
Password: Subscriber@123
```

### User Details:
- **User ID:** `bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb`
- **Role:** Subscriber
- **Email Verified:** ? Yes
- **Onboarding Completed:** ? Yes

### Subscription Details:
- **Plan:** Basic
- **Price:** 100 EGP/month
- **Status:** Active
- **Started:** 30 days ago
- **Expires:** In 30 days
- **Features:**
  - 720p (HD) resolution
  - Good video quality
  - 1 concurrent stream
  - 1 download device

### Payment Details:
- **Payment Method:** Cash
- **Amount Paid:** 100.00 EGP
- **Status:** Completed
- **Transaction Date:** 30 days ago
- **Transaction ID:** CASH-[guid]

### Saved Cards:
- ? None (paid with cash)

### Profiles:
- ? Main Profile (Adult)
- ? Kids Profile (Kids)

---

## ?? User 2: Standard Plan (Card Payment)

### Login Credentials:
```
Email: ahmedtalaat20011@gmail.com
Password: Subscriber@123
```

### User Details:
- **User ID:** `dddddddd-dddd-dddd-dddd-dddddddddddd`
- **Role:** Subscriber
- **Email Verified:** ? Yes
- **Onboarding Completed:** ? Yes

### Subscription Details:
- **Plan:** Standard ? **Most Popular**
- **Price:** 170 EGP/month
- **Status:** Active
- **Started:** 15 days ago
- **Expires:** In 15 days
- **Features:**
  - 1080p (Full HD) resolution
  - Great video quality
  - 2 concurrent streams
  - 2 download devices

### Payment Details:
- **Payment Method:** Visa ****4242
- **Amount Paid:** 170.00 EGP
- **Status:** Completed
- **Transaction Date:** 15 days ago
- **Transaction ID:** CARD-[guid]
- **Payment Gateway:** Stripe

### Saved Cards:

#### Card 1 (Default):
```
Card Holder: Ahmed Talaat
Card Number: Visa ****4242
Expiry: 12/2026
Status: Active, Default
Billing: 123 Tahrir Street, Cairo, Egypt
```

#### Card 2:
```
Card Holder: Ahmed Talaat
Card Number: American Express ****1234
Expiry: 03/2025
Status: Active
Billing: 123 Tahrir Street, Cairo, Egypt
```

### Profiles:
- ? Ahmed's Profile (Adult)
- ? Kids Corner (Kids)

---

## ?? User 3: Premium Plan (Card Payment)

### Login Credentials:
```
Email: ahmed.elgamal.dev22@gmail.com
Password: Subscriber@123
```

### User Details:
- **User ID:** `eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee`
- **Role:** Subscriber
- **Email Verified:** ? Yes
- **Onboarding Completed:** ? Yes

### Subscription Details:
- **Plan:** Premium ?? **Best Quality**
- **Price:** 240 EGP/month
- **Status:** Active
- **Started:** 7 days ago
- **Expires:** In 23 days
- **Features:**
  - 4K (Ultra HD) + HDR
  - Best video quality
  - Spatial Audio
  - 4 concurrent streams
  - 6 download devices

### Payment Details:
- **Payment Method:** MasterCard ****5555
- **Amount Paid:** 240.00 EGP
- **Status:** Completed
- **Transaction Date:** 7 days ago
- **Transaction ID:** CARD-[guid]
- **Payment Gateway:** Stripe

### Saved Cards:

#### Card 1 (Default):
```
Card Holder: Ahmed Elgamal
Card Number: MasterCard ****5555
Expiry: 08/2027
Status: Active, Default
Billing: 456 Mohandessin Road, Giza, Egypt
```

### Profiles:
- ? Profile created (check ProfileSeeder for details)

---

## ?? Testing Scenarios

### Scenario 1: Login and Get User Info

```http
POST /api/auth/login/password
Content-Type: application/json

{
  "email": "ahmedrooshdi@gmail.com",
  "password": "Subscriber@123"
}
```

**Expected Response:**
```json
{
  "isSuccess": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIs...",
    "refreshToken": "...",
    "email": "ahmedrooshdi@gmail.com"
  }
}
```

---

### Scenario 2: Check Subscription Status

```http
GET /api/auth/onboarding/status
Authorization: Bearer {token}
```

**Expected Response:**
```json
{
  "isSuccess": true,
  "data": {
    "isEmailVerified": true,
    "hasPassword": true,
    "hasChosenPlan": true,
    "hasCompletedOnboarding": true,
    "nextStep": "completed",
    "currentPlanName": "Basic" // or "Standard" or "Premium"
  }
}
```

---

### Scenario 3: View Available Plans

```http
GET /api/auth/plans
```

**Expected Response:**
```json
{
  "isSuccess": true,
  "data": {
    "plans": [
      {
        "id": "...",
      "name": "Basic",
  "displayName": "Basic",
     "monthlyPrice": 100.00,
   "currency": "EGP",
        "resolution": "720p (HD)",
  "videoQuality": "Good",
        "maxConcurrentStreams": 1,
        "maxDownloadDevices": 1,
      "isPopular": false
      },
  {
        "id": "...",
        "name": "Standard",
        "displayName": "Standard",
        "monthlyPrice": 170.00,
        "currency": "EGP",
        "resolution": "1080p (Full HD)",
        "videoQuality": "Great",
 "maxConcurrentStreams": 2,
 "maxDownloadDevices": 2,
      "isPopular": true // ? Most Popular
   },
      {
        "id": "...",
        "name": "Premium",
        "displayName": "Premium",
      "monthlyPrice": 240.00,
        "currency": "EGP",
        "resolution": "4K (Ultra HD) + HDR",
        "videoQuality": "Best",
        "hasHDR": true,
     "hasSpatialAudio": true,
        "maxConcurrentStreams": 4,
        "maxDownloadDevices": 6,
 "isPopular": false
      }
    ]
  }
}
```

---

### Scenario 4: View Payment History

```http
GET /api/auth/payment/history
Authorization: Bearer {token}
```

**Expected Response (User 1 - Cash):**
```json
{
  "isSuccess": true,
  "data": [
    {
      "id": "...",
      "createdAt": "2024-11-18T10:00:00Z",
    "paymentType": "Cash",
"totalPrice": 100.00,
      "currency": "EGP",
      "status": "Completed",
      "planName": "Basic",
      "transactionId": "CASH-..."
    }
  ]
}
```

**Expected Response (User 2 - Card):**
```json
{
  "isSuccess": true,
  "data": [
    {
      "id": "...",
      "createdAt": "2024-12-03T10:00:00Z",
      "paymentType": "Credit/Debit Card",
      "totalPrice": 170.00,
      "currency": "EGP",
      "status": "Completed",
      "planName": "Standard",
      "transactionId": "CARD-..."
    }
  ]
}
```

---

### Scenario 5: View Saved Cards

```http
GET /api/auth/payment/cards
Authorization: Bearer {token}
```

**Expected Response (User 1):**
```json
{
  "isSuccess": true,
  "data": [] // No cards - paid with cash
}
```

**Expected Response (User 2):**
```json
{
  "isSuccess": true,
  "data": [
    {
      "id": "...",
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
      "id": "...",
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
```

**Expected Response (User 3):**
```json
{
  "isSuccess": true,
  "data": [
    {
   "id": "...",
  "cardHolderName": "Ahmed Elgamal",
      "last4Digits": "5555",
      "brand": "MasterCard",
      "expiryMonth": 8,
   "expiryYear": 2027,
  "isDefault": true,
      "isExpired": false,
      "paymentGateway": "Stripe"
    }
  ]
}
```

---

### Scenario 6: Get User Profiles

```http
GET /api/profile/user-profiles
Authorization: Bearer {token}
```

**Expected Response (User 1):**
```json
{
  "isSuccess": true,
  "data": {
    "profiles": [
    {
        "id": "...",
 "name": "Main Profile",
  "avatarUrl": "/avatars/adult-1.png",
        "profileType": "Adult",
        "isKidsProfile": false
   },
   {
    "id": "...",
 "name": "Kids",
        "avatarUrl": "/avatars/kid-1.png",
        "profileType": "Kids",
        "isKidsProfile": true
      }
    ]
}
}
```

---

### Scenario 7: Get Payment Types

```http
GET /api/auth/payment/types
```

**Expected Response:**
```json
{
  "isSuccess": true,
  "data": [
    {
      "id": "...",
      "name": "Cash",
      "displayNameEn": "Cash",
      "displayNameAr": "????",
    "descriptionEn": "Pay with cash on delivery or at branch",
      "descriptionAr": "????? ????? ??? ??????? ?? ?? ?????"
    },
    {
      "id": "...",
      "name": "Card",
      "displayNameEn": "Credit/Debit Card",
      "displayNameAr": "????? ??????/???",
      "descriptionEn": "Pay securely with Visa, MasterCard, or American Express",
      "descriptionAr": "???? ????? ???????? Visa ?? MasterCard ?? American Express"
    },
    {
      "id": "...",
      "name": "Wallet",
      "displayNameEn": "Digital Wallet",
      "displayNameAr": "????? ?????",
      "descriptionEn": "Pay using Fawry, Vodafone Cash, or other e-wallets",
   "descriptionAr": "???? ???????? ???? ?? ??????? ??? ?? ????? ????????? ????"
    }
  ]
}
```

---

## ?? Database Summary

### Seeded Data Overview:

| Table | Records | Details |
|-------|---------|---------|
| **Users** | 6 total | 3 Admins, 3 Subscribers |
| **SubscriberUsers** | 3 | All with active subscriptions |
| **SubscriptionPlans** | 3 | Basic, Standard, Premium |
| **UserSubscriptions** | 3 | One per subscriber |
| **Payments** | 3 | 1 Cash, 2 Card payments |
| **UserCards** | 3 | 2 for User 2, 1 for User 3 |
| **PlanTypes** | 3 | Basic, Standard, Premium types |
| **PaymentTypes** | 3 | Cash, Card, Wallet |
| **Profiles** | 4+ | 2 per subscriber user |

---

## ?? Quick Start Testing

### Step 1: Start the App
```bash
cd Portal.WebApi
dotnet run
```

### Step 2: Open Swagger
```
https://localhost:5001/swagger
```

### Step 3: Login with Any Test User
```
Email: ahmedrooshdi@gmail.com
Password: Subscriber@123
```

### Step 4: Copy JWT Token
Click "Authorize" button in Swagger and paste the token

### Step 5: Test Endpoints!
Try these endpoints:
- ? GET /api/auth/onboarding/status
- ? GET /api/auth/plans
- ? GET /api/auth/payment/history
- ? GET /api/auth/payment/cards
- ? GET /api/auth/payment/types
- ? GET /api/profile/user-profiles

---

## ?? What's Available to Test:

### ? Authentication
- Login with password
- Login with OTP
- Refresh tokens
- Session management

### ? Subscription Management
- View available plans
- Check current subscription
- View subscription history

### ? Payment System
- View payment history
- View payment methods
- Manage saved cards
- Process new payments

### ? Profile System
- View user profiles
- Select active profile
- Create new profiles

---

## ?? Admin Users (For Testing Admin Features)

### Admin 1:
```
Email: azmyahmedbasuony@gmail.com
Password: Admin@123
```

### Admin 2:
```
Email: khamiesm132@gmail.com
Password: Admin@123
```

### Admin 3:
```
Email: abdoe3303@gmail.com
Password: Admin@123
```

---

## ?? Notes

- All seeded data uses UTC timestamps
- Subscriptions have 30-day validity from creation
- Cards use simulated Stripe tokens (not real cards)
- All users are fully activated and verified
- All subscriptions are active and not expired

---

**All test users are ready! Happy testing! ??**
