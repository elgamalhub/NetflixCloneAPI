# ? SEED DATA COMPLETE - Ready to Test!

## ?? What Was Seeded

### ?? Users (6 Total)
- **3 Admins** (for admin panel testing)
- **3 Subscribers** (fully activated with subscriptions)

### ?? Complete Subscriber Data

#### Subscriber 1: ahmedrooshdi@gmail.com
- ? Basic Plan (100 EGP)
- ? Cash Payment (Completed)
- ? No Cards
- ? 2 Profiles (Main + Kids)

#### Subscriber 2: ahmedtalaat20011@gmail.com
- ? Standard Plan (170 EGP)
- ? Card Payment (Visa ****4242)
- ? 2 Saved Cards (Visa + Amex)
- ? 2 Profiles (Ahmed's + Kids Corner)

#### Subscriber 3: ahmed.elgamal.dev22@gmail.com
- ? Premium Plan (240 EGP)
- ? Card Payment (MasterCard ****5555)
- ? 1 Saved Card (MasterCard)
- ? Profiles created

---

## ??? Database Tables Seeded

| Table | Count | Content |
|-------|-------|---------|
| **PlanTypes** | 3 | Basic, Standard, Premium types |
| **SubscriptionPlans** | 3 | Full plan details with pricing |
| **PaymentTypes** | 3 | Cash, Card, Wallet |
| **Users** | 6 | 3 Admins + 3 Subscribers |
| **UserSubscriptions** | 3 | Active subscriptions for all subscribers |
| **Payments** | 3 | Payment records (1 cash + 2 card) |
| **UserCards** | 3 | Card details for card payers |
| **Profiles** | 4+ | User profiles for content access |
| **ProfileTypes** | 2 | Adult & Kids |
| **Roles** | 2 | Admin & Subscriber |
| **Categories** | 20+ | Content categories |
| **ContentTypes** | 4 | Movies, Shows, Games, New & Popular |
| **Emotions** | 6 | Love, Like, Haha, Wow, Sad, Angry |

---

## ?? How to Test

### 1. **Stop Your App** (if running)
Press `Ctrl+C` or stop debugging

### 2. **Restart the App**
```bash
cd Portal.WebApi
dotnet run
```

**The seeders will run automatically on startup!**

You'll see console logs:
```
? Seeded UserSubscriptions and Payments for 3 subscriber users
? Seeded UserCards for 2 subscriber users (3 cards total)
```

### 3. **Open Swagger**
```
https://localhost:5001/swagger
```

### 4. **Login with Test User**
```http
POST /api/auth/login/password
{
  "email": "ahmedrooshdi@gmail.com",
  "password": "Subscriber@123"
}
```

### 5. **Copy JWT Token**
- Click "Authorize" button in Swagger (?? icon at top right)
- Enter: `Bearer <paste-token-here>`
- Click "Authorize"

### 6. **Test Any Endpoint!**

---

## ?? Quick Test Checklist

Try these endpoints with each user:

### ? Basic Tests
- [ ] Login with password
- [ ] Get onboarding status
- [ ] View available plans
- [ ] Get payment history
- [ ] Get payment types

### ? Card-Specific (User 2 & 3 only)
- [ ] Get saved cards
- [ ] Check default card

### ? Profile Tests
- [ ] Get user profiles
- [ ] Select profile

---

## ?? Test Data Summary

### User 1: Basic Plan (Cash)
```
Email: ahmedrooshdi@gmail.com
Password: Subscriber@123
Plan: Basic (100 EGP)
Payment: Cash
Cards: None
Status: ? Active
```

### User 2: Standard Plan (Card with 2 cards)
```
Email: ahmedtalaat20011@gmail.com
Password: Subscriber@123
Plan: Standard (170 EGP)
Payment: Visa ****4242
Cards: 2 (Visa + Amex)
Status: ? Active
```

### User 3: Premium Plan (Card with 1 card)
```
Email: ahmed.elgamal.dev22@gmail.com
Password: Subscriber@123
Plan: Premium (240 EGP)
Payment: MasterCard ****5555
Cards: 1 (MasterCard)
Status: ? Active
```

---

## ?? Documentation Files

1. **COMPLETE_TEST_USERS.md** - Detailed user documentation
2. **Netflix_Clone_API_Tests.postman_collection.json** - Postman collection
3. **TEST_USERS_DOCUMENTATION.md** - Original test scenarios
4. **PAYMENT_FLOW_DOCUMENTATION.md** - Payment system details
5. **QUICK_START.md** - Quick start guide

---

## ?? Troubleshooting

### Seeders Not Running?
1. Make sure you're in Development environment
2. Check Program.cs has the seeder calls
3. Look for console output during startup

### Data Already Exists?
The seeders check if data exists and skip if already present. To reseed:
1. Delete the database
2. Run migrations: `dotnet ef database update`
3. Restart the app

### Can't Login?
1. Check password is exactly: `Subscriber@123`
2. Email should match exactly (case-sensitive)
3. Check user exists in database

---

## ?? You're All Set!

### What You Can Test:
- ? Complete registration flow
- ? Email verification
- ? Password setup
- ? Plan selection
- ? Payment processing (Cash & Card)
- ? Card management
- ? Payment history
- ? Profile system
- ? Subscription management

### All Users Are:
- ? Fully activated
- ? Email verified
- ? Password set
- ? Subscriptions active
- ? Payments completed
- ? Ready to use immediately

---

**Happy Testing! ??**

*All seed data is configured and ready. Just restart your app and start testing with the provided credentials.*
