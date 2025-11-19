# ?? Netflix Clone - Complete Registration Flow Documentation

## ?? Overview

This document describes the complete user registration and onboarding flow for the Netflix Clone application, including email verification, password setup, plan selection, payment processing, and profile creation.

---

## ?? Complete Registration Flow

```mermaid
graph TD
    A[User Enters Email] --> B[Register API Call]
    B --> C[Email Verification Link Sent]
    C --> D[User Clicks Link]
    D --> E[Verify Token]
    E --> F[Set Password]
    F --> G[Choose Subscription Plan]
    G --> H[Complete Payment]
    H --> I{Payment Type?}
    I -->|Card| J[Payment Completed Instantly]
    I -->|Cash| K[Payment Pending - Manual Approval]
    J --> L[Login Enabled]
    K --> M[Login Blocked - Awaiting Payment]
    L --> N[Create/Select Profile]
    N --> O[Start Using Application]
```

---

## ?? Registration Steps

### Step 1: Register with Email
**Endpoint:** `POST /api/Auth/register`

**Request:**
```json
{
  "email": "user@example.com"
}
```

**Response:**
```json
{
  "isSuccess": true,
  "data": {
    "message": "Activation link sent to email.",
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." // For testing
  }
}
```

**What Happens:**
- ? Creates user account with `Subscriber` role
- ? Generates 24-hour activation token
- ? Sends email with activation link
- ? User status: `IsEmailVerified = false`, `IsActive = true`

**Database Changes:**
```sql
INSERT INTO Users (Id, Email, RoleId, IsEmailVerified, IsActive, HasCompletedPayment, HasCompletedOnboarding)
VALUES (newGuid, 'user@example.com', subscriberRoleId, 0, 1, 0, 0);

INSERT INTO UserActivationTokens (Id, UserId, Token, ExpiresAt, IsUsed)
VALUES (newGuid, userId, 'token...', dateAdd(hour, 24, now), 0);
```

---

### Step 2: Verify Activation Token
**Endpoint:** `GET /api/Auth/verify-activation?token={token}`

**Response:**
```json
{
  "isSuccess": true,
  "data": {
 "userId": "48b253dc-3b9f-459c-8074-2165e748d32d",
  "email": "user@example.com",
    "isValid": true,
    "message": "Token is valid. Please set your password."
  }
}
```

**What Happens:**
- ? Validates JWT token signature
- ? Checks token expiry (24 hours)
- ? Verifies token is not already used
- ? Confirms user exists

**No Database Changes** (validation only)

---

### Step 3: Set Password
**Endpoint:** `POST /api/Auth/set-password`

**Request:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "password": "SecurePass123!",
  "confirmPassword": "SecurePass123!"
}
```

**Response:**
```json
{
  "isSuccess": true,
  "data": {
    "message": "Account activated successfully. You can now login."
  }
}
```

**What Happens:**
- ? Validates password strength (min 8 characters)
- ? Hashes password using BCrypt
- ? Activates user email verification
- ? Marks activation token as used

**Database Changes:**
```sql
UPDATE Users 
SET PasswordHash = 'hashed...', 
    IsEmailVerified = 1, 
    IsActive = 1,
    ModifiedAt = now
WHERE Id = userId;

UPDATE UserActivationTokens 
SET IsUsed = 1, 
    UsedAt = now 
WHERE Token = 'token...';
```

---

### Step 4: Get Available Plans
**Endpoint:** `GET /api/Auth/plans`

**Response:**
```json
{
  "isSuccess": true,
  "data": {
    "plans": [
      {
        "id": "d727ef09-265c-4d48-b528-1896b27640a0",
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
      {
        "id": "plan-id-2",
    "name": "Standard",
    "displayName": "Standard",
    "description": "Great video quality in Full HD (1080p)",
    "monthlyPrice": 170.00,
        "currency": "EGP",
   "resolution": "1080p (Full HD)",
        "videoQuality": "Great",
"hasHDR": false,
        "hasSpatialAudio": false,
        "maxConcurrentStreams": 2,
        "maxDownloadDevices": 2,
        "isPopular": true
      },
      {
        "id": "plan-id-3",
        "name": "Premium",
        "displayName": "Premium",
        "description": "Best video quality in Ultra HD (4K) + HDR",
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

**No Authentication Required** - Public endpoint

---

### Step 5: Choose Subscription Plan
**Endpoint:** `POST /api/Auth/activate/choose-plan`

**Request:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "subscriptionPlanId": "d727ef09-265c-4d48-b528-1896b27640a0"
}
```

**Response:**
```json
{
  "isSuccess": true,
  "data": {
    "message": "Plan selected! Please complete payment of 170.00 EGP to activate your subscription.",
    "planName": "Standard",
    "accountActivated": false,
    "requiresPayment": true,
    "amount": 170.00,
    "currency": "EGP"
  }
}
```

**What Happens:**
- ? Validates activation token
- ? Validates chosen plan exists and is active
- ? Saves plan choice to user record
- ? **Does NOT create subscription yet** (waits for payment)
- ? **Does NOT complete onboarding** (waits for payment)
- ? User **CANNOT login yet** (payment required)

**Database Changes:**
```sql
UPDATE Users 
SET CurrentSubscriptionPlanId = 'plan-id',
    ModifiedAt = now
WHERE Id = userId;
-- Note: HasCompletedOnboarding remains 0 until payment

UPDATE UserActivationTokens 
SET IsUsed = 1, 
    UsedAt = now 
WHERE Token = 'token...';
```

---

### Step 6: Get Payment Types
**Endpoint:** `GET /api/Auth/payment/types`

**Response:**
```json
{
  "isSuccess": true,
  "data": [
    {
      "id": "payment-type-cash-id",
  "name": "Cash",
 "displayNameEn": "Cash",
      "displayNameAr": "????",
      "descriptionEn": "Pay with cash on delivery or at branch",
      "descriptionAr": "????? ????? ??? ??????? ?? ?? ?????"
    },
    {
      "id": "payment-type-card-id",
      "name": "Card",
  "displayNameEn": "Credit/Debit Card",
      "displayNameAr": "????? ??????/???",
      "descriptionEn": "Pay securely with Visa, MasterCard, or American Express",
      "descriptionAr": "???? ????? ???????? Visa ?? MasterCard ?? American Express"
    },
    {
  "id": "payment-type-wallet-id",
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

### Step 7: Process Payment (Critical Step!)
**Endpoint:** `POST /api/Auth/payment/process`

**Authentication:** Required (use activation token)

**Request (Card Payment):**
```json
{
  "subscriptionPlanId": "d727ef09-265c-4d48-b528-1896b27640a0",
  "paymentTypeId": "payment-type-card-id",
  "offerCode": "SAVE10",
  "userCardId": "card-id-visa-4242",
  "notes": "First subscription payment"
}
```

**Request (Cash Payment):**
```json
{
  "subscriptionPlanId": "d727ef09-265c-4d48-b528-1896b27640a0",
  "paymentTypeId": "payment-type-cash-id",
  "offerCode": null,
  "userCardId": null,
  "notes": "Will pay cash at branch"
}
```

**Response (Card - Success):**
```json
{
  "isSuccess": true,
  "data": {
    "paymentId": "123e4567-e89b-12d3-a456-426614174000",
    "status": "Completed",
    "totalPrice": 170.00,
    "discountAmount": 17.00,
  "finalPrice": 153.00,
    "transactionId": "CARD-123e4567-e89b-12d3-a456-426614174000",
    "message": "Card payment processed successfully. Your subscription is now active!",
    "paymentUrl": null
  }
}
```

**Response (Cash - Pending):**
```json
{
  "isSuccess": true,
  "data": {
    "paymentId": "payment-id",
    "status": "Pending",
    "totalPrice": 170.00,
    "discountAmount": 0,
    "finalPrice": 170.00,
    "transactionId": null,
    "message": "Cash payment recorded. Please complete payment to activate subscription.",
    "paymentUrl": null
  }
}
```

**What Happens (Card Payment):**
1. ? Gets plan price automatically (e.g., 170 EGP)
2. ? Applies discount if offer code valid (e.g., 10% = 17 EGP)
3. ? Calculates final price (170 - 17 = 153 EGP)
4. ? Validates selected card belongs to user
5. ? Creates payment record (Status: "Processing")
6. ? Simulates payment gateway call (would be real in production)
7. ? **Marks payment as completed**
8. ? **Creates UserSubscription** (IsActive = true, 30 days validity)
9. ? **Marks user payment completed** (`HasCompletedPayment = true`)
10. ? **Completes onboarding** (`HasCompletedOnboarding = true`)
11. ? **User can NOW login!** ?

**What Happens (Cash Payment):**
1. ? Creates payment record (Status: "Pending")
2. ? **Does NOT complete onboarding**
3. ? **User CANNOT login yet** (awaits admin confirmation)

**Database Changes (Card Payment):**
```sql
-- 1. Insert payment record
INSERT INTO Payments (Id, UserId, PaymentTypeId, UserCardId, SubscriptionPlanId, 
              OfferId, TotalPrice, Currency, Status, TransactionId, 
           PaymentMethod, PaymentGateway, CreatedAt, CompletedAt)
VALUES (newGuid, userId, paymentTypeId, cardId, planId, 
     offerId, 153.00, 'EGP', 'Completed', 'CARD-guid',
        'Visa ****4242', 'Stripe', now, now);

-- 2. Create subscription
INSERT INTO UserSubscriptions (Id, UserId, SubscriptionPlanId, StartDate, EndDate, 
   IsActive, Status, CreatedAt)
VALUES (newGuid, userId, planId, now, dateAdd(month, 1, now), 
        1, 'Active', now);

-- 3. Update user - COMPLETE ONBOARDING
UPDATE Users 
SET CurrentSubscriptionPlanId = planId,
    HasCompletedPayment = 1,      -- ? NEW
    HasCompletedOnboarding = 1,   -- ? NOW ALLOWED
    ModifiedAt = now
WHERE Id = userId;

-- 4. Update offer usage (if used)
UPDATE Offers 
SET CurrentUsageCount = CurrentUsageCount + 1 
WHERE Code = 'SAVE10';
```

---

### Step 8: Login (Now Enabled!)
**Endpoint:** `POST /api/Auth/login/password`

**Request:**
```json
{
  "email": "user@example.com",
  "password": "SecurePass123!"
}
```

**Response:**
```json
{
  "isSuccess": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "base64-encoded-refresh-token",
    "email": "user@example.com",
    "expiresAt": "2024-01-15T11:30:00Z"
  }
}
```

**Login Checks:**
```csharp
// 1. Email must be verified
if (!user.IsEmailVerified)
    return "EMAIL_NOT_VERIFIED";

// 2. ? NEW: Payment must be completed
if (!user.HasCompletedPayment)
    return "PAYMENT_REQUIRED";

// 3. Account must be active
if (!user.IsActive)
    return "ACCOUNT_DEACTIVATED";

// 4. Password must match
if (!VerifyPassword(password, user.PasswordHash))
    return "INVALID_CREDENTIALS";

// ? All checks passed - generate JWT tokens
```

**Database Changes:**
```sql
INSERT INTO RefreshTokens (Id, UserId, Token, ExpiresAt, CreatedAt, IpAddress, UserAgent)
VALUES (newGuid, userId, 'refresh-token', dateAdd(day, 7, now), now, '192.168.1.1', 'Mozilla...');
```

---

### Step 9: Create Profile (First Login)
**Endpoint:** `POST /api/Profile/create`

**Authentication:** Required (JWT from login)

**Request:**
```json
{
"name": "John Doe",
  "profileTypeId": "adult-profile-type-id",
  "avatarUrl": "/avatars/adult-1.png"
}
```

**Response:**
```json
{
  "isSuccess": true,
  "data": {
    "id": "profile-id",
    "name": "John Doe",
    "avatarUrl": "/avatars/adult-1.png",
    "profileType": "Adult",
    "isKidsProfile": false,
    "isActive": true
  }
}
```

**What Happens:**
- ? Creates adult profile for user
- ? User can now access content
- ? Registration flow complete! ??

**Database Changes:**
```sql
INSERT INTO Profiles (Id, UserId, Name, ProfileTypeId, AvatarUrl, IsActive, CreatedAt)
VALUES (newGuid, userId, 'John Doe', adultProfileTypeId, '/avatars/adult-1.png', 1, now);
```

---

## ?? Authentication States

| Step | IsEmailVerified | HasCompletedPayment | HasCompletedOnboarding | Can Login? |
|------|-----------------|---------------------|------------------------|------------|
| 1. Register | ? | ? | ? | ? |
| 2. Verify Token | ? | ? | ? | ? |
| 3. Set Password | ? | ? | ? | ? |
| 4. Choose Plan | ? | ? | ? | ? |
| 5. Pay (Card) | ? | ? | ? | ? |
| 5. Pay (Cash) | ? | ? | ? | ? |
| 6. Login | ? | ? | ? | ? |
| 7. Create Profile | ? | ? | ? | ? |

---

## ?? Payment Flow Details

### Card Payment (Instant Activation)
```
User submits payment
    ?
Validate card ownership
    ?
Create Payment record (Status: "Processing")
    ?
Call Payment Gateway (simulated in dev)
    ?
Payment Success
    ?
Update Payment (Status: "Completed", add TransactionId)
    ?
Create UserSubscription (IsActive: true)
    ?
Update User (HasCompletedPayment: true, HasCompletedOnboarding: true)
    ?
? User can LOGIN immediately
```

### Cash Payment (Manual Approval Required)
```
User submits payment intent
    ?
Create Payment record (Status: "Pending")
    ?
User goes to branch/delivery to pay cash
    ?
? User CANNOT login (payment not completed)
    ?
Admin confirms cash received
    ?
Admin updates Payment (Status: "Completed")
    ?
Admin creates UserSubscription
    ?
Admin updates User (HasCompletedPayment: true, HasCompletedOnboarding: true)
    ?
? User can NOW login
```

---

## ?? Database Schema

### Key Tables

#### Users Table
```sql
CREATE TABLE Users (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
Email NVARCHAR(256) NOT NULL UNIQUE,
  PasswordHash NVARCHAR(500) NOT NULL,
    RoleId UNIQUEIDENTIFIER NOT NULL,
    IsEmailVerified BIT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    HasCompletedPayment BIT NOT NULL DEFAULT 0,      -- ? NEW
    HasCompletedOnboarding BIT NOT NULL DEFAULT 0,
  CurrentSubscriptionPlanId UNIQUEIDENTIFIER NULL,
    CreatedAt DATETIME2 NOT NULL,
    ModifiedAt DATETIME2 NULL,
    FOREIGN KEY (RoleId) REFERENCES Roles(Id),
    FOREIGN KEY (CurrentSubscriptionPlanId) REFERENCES SubscriptionPlans(Id)
);
```

#### UserActivationTokens Table
```sql
CREATE TABLE UserActivationTokens (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL,
    Token NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    ExpiresAt DATETIME2 NOT NULL,
    IsUsed BIT NOT NULL DEFAULT 0,
    UsedAt DATETIME2 NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);
```

#### Payments Table
```sql
CREATE TABLE Payments (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL,
    PaymentTypeId UNIQUEIDENTIFIER NOT NULL,
    UserCardId UNIQUEIDENTIFIER NULL,
    SubscriptionPlanId UNIQUEIDENTIFIER NULL,
    OfferId UNIQUEIDENTIFIER NULL,
    TotalPrice DECIMAL(18,2) NOT NULL,
    Currency NVARCHAR(10) NOT NULL,
    Status NVARCHAR(50) NOT NULL, -- Pending, Processing, Completed, Failed
    TransactionId NVARCHAR(MAX) NULL,
    PaymentMethod NVARCHAR(MAX) NULL,
    PaymentGateway NVARCHAR(MAX) NULL,
    CreatedAt DATETIME2 NOT NULL,
    CompletedAt DATETIME2 NULL,
    CancelledAt DATETIME2 NULL,
MetaData NVARCHAR(MAX) NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id),
    FOREIGN KEY (PaymentTypeId) REFERENCES PaymentTypes(Id),
    FOREIGN KEY (UserCardId) REFERENCES UserCards(Id),
    FOREIGN KEY (SubscriptionPlanId) REFERENCES SubscriptionPlans(Id),
    FOREIGN KEY (OfferId) REFERENCES Offers(Id)
);
```

#### UserSubscriptions Table
```sql
CREATE TABLE UserSubscriptions (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL,
    SubscriptionPlanId UNIQUEIDENTIFIER NOT NULL,
    StartDate DATETIME2 NOT NULL,
    EndDate DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Active',
    CreatedAt DATETIME2 NOT NULL,
    CancelledAt DATETIME2 NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id),
    FOREIGN KEY (SubscriptionPlanId) REFERENCES SubscriptionPlans(Id)
);
```

---

## ?? Testing Scenarios

### Test User 1: Basic Plan (Cash Payment)
```
Email: ahmedrooshdi@gmail.com
Password: Subscriber@123
Plan: Basic (100 EGP)
Payment: Cash (Pre-completed for testing)
Status: ? Can login immediately
```

### Test User 2: Standard Plan (Card Payment)
```
Email: ahmedtalaat20011@gmail.com
Password: Subscriber@123
Plan: Standard (170 EGP)
Payment: Visa ****4242 (Pre-completed for testing)
Cards: 2 saved cards
Status: ? Can login immediately
```

### Test User 3: Premium Plan (Card Payment)
```
Email: ahmed.elgamal.dev22@gmail.com
Password: Subscriber@123
Plan: Premium (240 EGP)
Payment: MasterCard ****5555 (Pre-completed for testing)
Cards: 1 saved card
Status: ? Can login immediately
```

---

## ?? Error Codes

| Error Code | When It Occurs | How to Fix |
|------------|----------------|------------|
| `EMAIL_EXISTS` | Email already registered | Use different email or login |
| `INVALID_TOKEN` | Token expired or invalid | Request new activation link |
| `PASSWORD_REQUIRED` | Trying to choose plan without password | Complete Step 3 first |
| `INVALID_PLAN` | Plan doesn't exist or inactive | Choose valid plan from Step 4 |
| `PAYMENT_REQUIRED` | Trying to login without payment | Complete Step 7 first |
| `EMAIL_NOT_VERIFIED` | Email not verified yet | Complete Steps 2-3 first |
| `ACCOUNT_DEACTIVATED` | Account disabled by admin | Contact support |
| `CARD_REQUIRED` | Card payment without card | Select or add card first |
| `INVALID_CARD` | Card doesn't belong to user | Use own card |

---

## ?? API Endpoint Summary

| Step | Method | Endpoint | Auth Required |
|------|--------|----------|---------------|
| 1. Register | POST | `/api/Auth/register` | ? No |
| 2. Verify Token | GET | `/api/Auth/verify-activation` | ? No |
| 3. Set Password | POST | `/api/Auth/set-password` | ? No (uses token) |
| 4. Get Plans | GET | `/api/Auth/plans` | ? No |
| 5. Choose Plan | POST | `/api/Auth/activate/choose-plan` | ? No (uses token) |
| 6. Get Payment Types | GET | `/api/Auth/payment/types` | ? No |
| 7. Process Payment | POST | `/api/Auth/payment/process` | ? Yes |
| 8. Login | POST | `/api/Auth/login/password` | ? No |
| 9. Create Profile | POST | `/api/Profile/create` | ? Yes |

---

## ?? Frontend Integration Guide

### Step-by-Step Frontend Flow

```javascript
// Step 1: Register
const registerResponse = await fetch('/api/Auth/register', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({ email: 'user@example.com' })
});

// Step 2: User clicks email link ? Verify token
const verifyResponse = await fetch(`/api/Auth/verify-activation?token=${token}`);

// Step 3: Set password
const passwordResponse = await fetch('/api/Auth/set-password', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({
    token: token,
    password: 'SecurePass123!',
    confirmPassword: 'SecurePass123!'
  })
});

// Step 4: Get available plans
const plansResponse = await fetch('/api/Auth/plans');
const { data: { plans } } = await plansResponse.json();

// Step 5: Choose plan
const choosePlanResponse = await fetch('/api/Auth/activate/choose-plan', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({
    token: token,
    subscriptionPlanId: selectedPlan.id
  })
});

// Step 6: Get payment types
const paymentTypesResponse = await fetch('/api/Auth/payment/types');

// Step 7: Process payment
const paymentResponse = await fetch('/api/Auth/payment/process', {
  method: 'POST',
  headers: {
 'Content-Type': 'application/json',
    'Authorization': `Bearer ${activationToken}` // Use activation token
  },
  body: JSON.stringify({
    subscriptionPlanId: selectedPlan.id,
    paymentTypeId: selectedPaymentType.id,
    offerCode: discountCode,
    userCardId: selectedCard?.id,
    notes: 'First payment'
  })
});

const { data: paymentResult } = await paymentResponse.json();

if (paymentResult.status === 'Completed') {
  // Step 8: Login now enabled!
  const loginResponse = await fetch('/api/Auth/login/password', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      email: 'user@example.com',
      password: 'SecurePass123!'
    })
  });
  
  const { data: { token, refreshToken } } = await loginResponse.json();

  // Store tokens
  localStorage.setItem('accessToken', token);
  localStorage.setItem('refreshToken', refreshToken);
  
  // Step 9: Create profile
  const profileResponse = await fetch('/api/Profile/create', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
 'Authorization': `Bearer ${token}`
    },
    body: JSON.stringify({
      name: 'John Doe',
      profileTypeId: adultProfileTypeId,
      avatarUrl: '/avatars/adult-1.png'
    })
  });
  
  // ? Registration complete - redirect to home
  window.location.href = '/home';
}
```

---

## ?? Configuration

### Required Environment Variables

```env
# JWT Settings
Jwt__SecretKey=your-secret-key-at-least-32-characters-long
Jwt__Issuer=Portal-auth-api
Jwt__Audience=Portal-client
Jwt__AccessTokenExpiryMinutes=60

# Email Settings
EmailSettings__SmtpHost=smtp.gmail.com
EmailSettings__SmtpPort=587
EmailSettings__SmtpUser=your-email@gmail.com
EmailSettings__SmtpPass=your-app-password
EmailSettings__FromEmail=noreply@yourapp.com
EmailSettings__FromName=Netflix Clone

# Frontend URL (for activation links)
Frontend__BaseUrl=https://localhost:4200

# Database
ConnectionStrings__DefaultConnection=Server=...;Database=PortalDB_Dev;...
```

---

## ?? Notes

### Important Considerations

1. **Email Verification Required**: Users cannot login without verifying their email
2. **Payment Required**: Users cannot login without completing payment (NEW!)
3. **Token Expiry**: Activation tokens expire after 24 hours
4. **Password Requirements**: Minimum 8 characters (add more rules as needed)
5. **Payment Gateway**: Currently simulated - integrate real gateway in production
6. **Cash Payment**: Requires manual admin confirmation before user can login
7. **Card Payment**: Instant activation and login enabled
8. **Profile Required**: Users should create profile after first login for personalized experience

### Security Features

- ? BCrypt password hashing
- ? JWT token-based authentication
- ? Refresh token rotation
- ? Email verification required
- ? Payment verification required (NEW!)
- ? Token expiry (24 hours for activation, 7 days for refresh)
- ? One-time use activation tokens
- ? Card tokenization (stores token, not card number)
- ? Never stores CVV

---

## ?? Troubleshooting

### Common Issues

**Issue:** Login fails with "PAYMENT_REQUIRED"
```
Solution: Complete the payment process (Step 7) first.
The user must have HasCompletedPayment = true to login.
```

**Issue:** "Invalid or expired activation token"
```
Solution: 
1. Check token hasn't expired (24 hours)
2. Request new activation link via /api/Auth/resend-activation
```

**Issue:** "Email is already registered"
```
Solution: User already exists. Use /api/Auth/login/password instead.
```

**Issue:** Payment fails with "CARD_REQUIRED"
```
Solution: Add payment card first via /api/Auth/payment/cards
```

**Issue:** Cash payment completed but still can't login
```
Solution: Admin must manually confirm the cash payment in the admin panel.
The HasCompletedPayment flag must be set to true by admin.
```

---

## ?? Support

For issues or questions:
- Check application logs for detailed error messages
- Review this documentation
- Contact development team

---

## ?? License

This documentation is part of the Netflix Clone project.

---

**Last Updated:** January 2024  
**Version:** 1.0.0  
**Author:** Development Team
