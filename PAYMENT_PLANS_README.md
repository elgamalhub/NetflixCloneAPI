# Netflix Registration Flow - Payment & Plans System

## Overview
This implementation provides a complete Netflix-style registration flow with subscription plans, payment processing, and user account management.

## Registration Flow Steps

### 1. **Email Registration** (`POST /api/auth/register`)
- User enters email
- System sends activation link with token
- User is created but NOT activated yet

### 2. **Email Verification** (`GET /api/auth/verify-activation?token=xxx`)
- User clicks link in email
- Token is validated
- User proceeds to set password

### 3. **Set Password** (`POST /api/auth/set-password`)
```json
{
  "token": "activation-token",
  "password": "SecurePass123!",
  "confirmPassword": "SecurePass123!"
}
```
- User sets password
- Email is verified
- User can now choose a plan

### 4. **Choose Plan** (`POST /api/auth/activate/choose-plan`)
```json
{
  "token": "activation-token",
  "subscriptionPlanId": "guid"
}
```
- User selects: Basic, Standard, or Premium
- Moves to payment step

### 5. **Payment** (`POST /api/auth/payment/process`)
```json
{
  "subscriptionPlanId": "guid",
  "paymentTypeId": "guid",
  "offerCode": "SUMMER2024", // Optional
  "userCardId": "guid", // For card payments
  "notes": "First subscription"
}
```
- User completes payment (Cash or Card)
- Subscription is activated
- Registration is complete!

## Database Schema

### New Tables

#### 1. **PlanTypes**
Lookup table for plan categories
```
- Id (Guid, PK)
- Name (Basic, Standard, Premium)
- DisplayNameEn / DisplayNameAr
- DescriptionEn / DescriptionAr
- DisplayOrder (1, 2, 3)
- IsActive
```

#### 2. **SubscriptionPlans**
Actual subscription plans
```
- Id (Guid, PK)
- PlanTypeId (FK to PlanTypes)
- Name
- DisplayName
- DescriptionEn / DescriptionAr
- MonthlyPrice (decimal)
- Currency (EGP)
- Resolution (720p, 1080p, 4K)
- VideoQuality (Good, Great, Best)
- HasHDR (bool)
- HasSpatialAudio (bool)
- MaxConcurrentStreams (int)
- MaxDownloadDevices (int)
```

#### 3. **PaymentTypes**
Payment methods available
```
- Id (Guid, PK)
- Name (Cash, Card, Wallet)
- DisplayNameEn / DisplayNameAr
- DescriptionEn / DescriptionAr
- IsActive
```

#### 4. **Payments**
User payment records
```
- Id (Guid, PK)
- UserId (FK)
- PaymentTypeId (FK)
- SubscriptionPlanId (FK)
- OfferId (FK, nullable)
- TotalPrice
- Currency
- Status (Pending, Completed, Failed, Cancelled)
- TransactionId
- PaymentMethod
- PaymentGateway
- CreatedAt
- CompletedAt
- MetaData (JSON)
```

#### 5. **UserCards**
Saved payment cards (tokenized, secure)
```
- Id (Guid, PK)
- UserId (FK)
- CardHolderName
- Last4Digits (only last 4 digits stored!)
- Brand (Visa, MasterCard, etc.)
- ExpiryMonth / ExpiryYear
- Token (from payment gateway, NOT card number!)
- PaymentGateway (Stripe, PayPal, etc.)
- IsDefault
- IsActive
- BillingAddress fields
```

#### 6. **Offers**
Promotional offers and discounts
```
- Id (Guid, PK)
- Code (SUMMER2024)
- NameEn / NameAr
- DescriptionEn / DescriptionAr
- DiscountPercentage (0-100)
- DiscountAmount (fixed amount)
- MinimumPurchaseAmount
- StartDate / EndDate
- MaxUsageCount / CurrentUsageCount
- SubscriptionPlanId (optional, for plan-specific offers)
```

#### 7. **UserSubscriptions**
User's active subscription
```
- Id (Guid, PK)
- UserId (FK)
- SubscriptionPlanId (FK)
- StartDate
- EndDate
- IsActive
- Status (Active, Cancelled, Expired)
```

## API Endpoints

### Registration & Onboarding
```
POST   /api/auth/register          - Register with email
GET    /api/auth/verify-activation        - Verify email token
POST   /api/auth/set-password   - Set password
POST   /api/auth/resend-activation - Resend activation link
GET    /api/auth/plans            - Get available plans
POST   /api/auth/activate/choose-plan  - Choose subscription plan
GET    /api/auth/onboarding/status        - Check onboarding progress
```

### Payment
```
GET    /api/auth/payment/types - Get payment methods
POST   /api/auth/payment/process          - Process payment
POST   /api/auth/payment/cards            - Add payment card
GET    /api/auth/payment/cards            - Get saved cards
GET    /api/auth/payment/history          - Get payment history
```

### Authentication
```
POST   /api/auth/login/password - Login with password
POST   /api/auth/login/otp/request        - Request OTP
POST   /api/auth/login/otp/verify         - Verify OTP
POST   /api/auth/refresh      - Refresh token
POST   /api/auth/logout         - Logout
GET    /api/auth/sessions              - Get user sessions
DELETE /api/auth/sessions/{id}            - Revoke session
```

## Seed Data

### Plan Types
1. **Basic** - ????? (Display Order: 1)
2. **Standard** - ????? (Display Order: 2)
3. **Premium** - ???? (Display Order: 3)

### Subscription Plans
1. **Basic** - 100 EGP/month
   - 720p (HD)
   - 1 concurrent stream
   - 1 download device

2. **Standard** - 170 EGP/month (Most Popular)
   - 1080p (Full HD)
   - 2 concurrent streams
   - 2 download devices

3. **Premium** - 240 EGP/month
   - 4K (Ultra HD) + HDR
   - Spatial Audio
   - 4 concurrent streams
   - 6 download devices

### Payment Types
1. **Cash** - ????
2. **Card** - ????? ??????/???
3. **Wallet** - ????? ?????

## User Entity Updates

```csharp
public class User
{
    // ...existing properties...
    
    // NEW: Subscription tracking
    public bool HasCompletedOnboarding { get; set; } = false;
    public Guid? CurrentSubscriptionPlanId { get; set; }
    public UserSubscription? CurrentSubscription { get; set; }
    public UserRegistrationProgress? RegistrationProgress { get; set; }
}
```

## Security Considerations

### Card Storage
**NEVER store:**
- Full card numbers
- CVV/CVC codes
- Raw card data

**DO store:**
- Last 4 digits only
- Payment gateway token
- Tokenized card reference

### Payment Processing
For production:
1. Integrate with payment gateway (Stripe, PayPal, Fawry)
2. Use PCI-compliant tokenization
3. Implement 3D Secure
4. Add fraud detection
5. Use HTTPS only

## Example Flow

### Complete Registration Flow
```javascript
// 1. Register
POST /api/auth/register
{ "email": "user@example.com" }
? Email sent with activation link

// 2. Verify (user clicks link)
GET /api/auth/verify-activation?token=abc123
? Token validated, proceed to set password

// 3. Set Password
POST /api/auth/set-password
{
  "token": "abc123",
  "password": "SecurePass123!",
  "confirmPassword": "SecurePass123!"
}
? Password set, choose plan

// 4. Get Plans
GET /api/auth/plans
? Returns Basic, Standard, Premium

// 5. Choose Plan
POST /api/auth/activate/choose-plan
{
  "token": "abc123",
  "subscriptionPlanId": "plan-guid"
}
? Plan selected, proceed to payment

// 6. Get Payment Types
GET /api/auth/payment/types
? Returns Cash, Card, Wallet

// 7. Process Payment (Cash example)
POST /api/auth/payment/process
{
  "subscriptionPlanId": "plan-guid",
  "paymentTypeId": "cash-type-guid",
  "offerCode": "WELCOME10"
}
? Payment recorded, subscription activated!
```

## Migration

Run migration:
```bash
cd Portal.WebApi
dotnet ef migrations add AddPaymentAndPlansSystem --project ..\Portal.Infrastructure
dotnet ef database update --project ..\Portal.Infrastructure
```

## Testing

### 1. Test Registration Flow
```bash
# Register
curl -X POST https://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com"}'

# Check email for activation link
# Click link or use token

# Set password
curl -X POST https://localhost:5001/api/auth/set-password \
  -H "Content-Type: application/json" \
  -d '{
    "token":"your-token-here",
    "password":"Test123!",
    "confirmPassword":"Test123!"
  }'
```

### 2. Test Payment
```bash
# Login first
curl -X POST https://localhost:5001/api/auth/login/password \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test123!"}'

# Get payment types
curl -X GET https://localhost:5001/api/auth/payment/types \
  -H "Authorization: Bearer YOUR_TOKEN"

# Process payment
curl -X POST https://localhost:5001/api/auth/payment/process \
  -H "Authorization: Bearer YOUR_TOKEN" \
-H "Content-Type: application/json" \
  -d '{
    "subscriptionPlanId":"plan-guid",
    "paymentTypeId":"payment-type-guid"
  }'
```

## Future Enhancements

1. **Recurring Payments**
   - Auto-renewal
   - Subscription upgrades/downgrades
   - Billing cycle management

2. **Advanced Payment**
   - Multiple payment gateways
   - International payments
   - Payment retry logic

3. **Offers & Promotions**
   - Referral codes
   - First-time user discounts
   - Seasonal promotions

4. **Analytics**
   - Payment success rate
   - Popular plans
   - Conversion funnel tracking

## Notes

- All prices are in EGP (Egyptian Pounds)
- Subscriptions are monthly by default
- Cash payments require manual confirmation
- Card payments are tokenized for security
- Offers can be plan-specific or global
- All endpoints support multilingual responses (EN/AR)
