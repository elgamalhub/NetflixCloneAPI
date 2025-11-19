# ?? QUICK REFERENCE - Test Users

## Login Credentials (All passwords: `Subscriber@123`)

| User | Email | Plan | Price | Payment | Cards |
|------|-------|------|-------|---------|-------|
| 1 | ahmedrooshdi@gmail.com | Basic | 100 EGP | Cash | 0 |
| 2 | ahmedtalaat20011@gmail.com | Standard | 170 EGP | Visa ****4242 | 2 |
| 3 | ahmed.elgamal.dev22@gmail.com | Premium | 240 EGP | MC ****5555 | 1 |

---

## ?? Quick Start (3 Steps)

### 1. Restart App
```bash
cd Portal.WebApi
dotnet run
```

### 2. Open Swagger
```
https://localhost:5001/swagger
```

### 3. Login
```json
POST /api/auth/login/password
{
  "email": "ahmedrooshdi@gmail.com",
  "password": "Subscriber@123"
}
```

---

## ?? Key Endpoints to Test

```
? GET  /api/auth/plans              - View plans
? GET  /api/auth/onboarding/status  - Check status
? GET  /api/auth/payment/history    - Payment history
? GET  /api/auth/payment/cards      - Saved cards
? GET  /api/auth/payment/types      - Payment methods
? GET  /api/profile/user-profiles   - User profiles
```

---

## ?? Card Details (For Reference Only - Already Seeded!)

### User 2 Cards:
- **Visa ****4242** (Default)
- **Amex ****1234**

### User 3 Card:
- **MasterCard ****5555** (Default)

---

## ? What's Ready

- ? 3 fully activated subscribers
- ? All with active subscriptions
- ? Payment history recorded
- ? Cards saved (where applicable)
- ? Profiles created
- ? Ready to test immediately

---

**All documentation in:**
- `COMPLETE_TEST_USERS.md` - Full details
- `SEED_DATA_COMPLETE.md` - Setup guide
- `Netflix_Clone_API_Tests.postman_collection.json` - Postman tests
