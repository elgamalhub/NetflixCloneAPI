# Authentication Testing Guide

This guide provides step-by-step instructions for testing the authentication flow of the Portal API using Swagger UI, Postman, or any HTTP client.

## ?? Table of Contents

- [Prerequisites](#prerequisites)
- [Authentication Flow Overview](#authentication-flow-overview)
- [Testing with Swagger UI](#testing-with-swagger-ui)
- [Testing with Postman](#testing-with-postman)
- [Testing with cURL](#testing-with-curl)
- [Common Test Scenarios](#common-test-scenarios)
- [Troubleshooting](#troubleshooting)

## ? Prerequisites

1. **Application Running**: Ensure the API is running
   ```bash
   cd Portal.WebApi
   dotnet run
   ```

2. **Access Swagger UI**: Navigate to `https://localhost:5001/swagger` or `http://localhost:5000/swagger`

3. **Database Ready**: Ensure migrations are applied and database is accessible

## ?? Authentication Flow Overview

The Portal API uses a **Two-Factor Authentication (2FA)** flow with OTP:

```
1. Register User ? 2. Login ? 3. Verify OTP ? 4. Use Access Token ? 5. Refresh Token
```

### Flow Diagram

```
????????????????
?  Register    ?
? /auth/register?
????????????????
       ?
       ?
????????????????        ????????????????
?    Login     ??????????  Email OTP   ?
? /auth/login  ?      ? Sent       ?
????????????????      ????????????????
  ?
       ?
????????????????
?  Verify OTP  ?
?/auth/verify-otp?????????? JWT Tokens (Access + Refresh)
????????????????
       ?
       ?
????????????????
? Access APIs  ? (Use Access Token in Header)
? /api/products?
????????????????
       ?
       ? (When Access Token Expires)
????????????????
?Refresh Token ?????????? New JWT Tokens
?/auth/refresh ?
????????????????
```

## ?? Testing with Swagger UI

### Step 1: Register a New User

1. Expand **POST /api/auth/register** endpoint
2. Click **"Try it out"**
3. Enter the request body:

```json
{
  "name": "John Doe",
  "email": "john.doe@example.com",
  "password": "SecurePass123!",
  "phoneNumber": "+1234567890",
  "address": "123 Main St, City, Country",
  "roleName": "Customer"
}
```

**Field Descriptions:**
- `name`: User's full name (required)
- `email`: Valid email address (required, must be unique)
- `password`: Strong password (required, min 8 characters)
- `phoneNumber`: Contact number (optional)
- `address`: Physical address (optional)
- `roleName`: Role assignment - `"Customer"` or `"Seller"` (required)

4. Click **"Execute"**
5. **Expected Response (201 Created)**:

```json
{
  "isSuccess": true,
  "data": {
  "userId": 1,
    "message": "User registered successfully. Please login to continue."
  },
  "message": "Success",
  "errors": []
}
```

**Possible Errors:**
- `400 Bad Request`: Email already exists, invalid input, weak password
- `500 Internal Server Error`: Database connection issue

---

### Step 2: Login with Credentials

1. Expand **POST /api/auth/login** endpoint
2. Click **"Try it out"**
3. Enter login credentials:

```json
{
  "email": "john.doe@example.com",
  "password": "SecurePass123!"
}
```

4. Click **"Execute"**
5. **Expected Response (200 OK)**:

```json
{
  "isSuccess": true,
  "data": {
    "message": "OTP sent to your email. Please verify to complete login.",
    "otpExpiresAt": "2024-01-15T10:35:00Z"
  },
  "message": "Success",
  "errors": []
}
```

**What Happens:**
- System validates email and password
- Generates a 6-digit OTP
- Sends OTP to user's email
- Stores OTP in database with 5-minute expiry

**Check Your Email:**
- Subject: "Your OTP Code"
- Body: Contains 6-digit code (e.g., `123456`)

**Possible Errors:**
- `401 Unauthorized`: Invalid email or password
- `400 Bad Request`: Missing required fields

---

### Step 3: Verify OTP

? **Important**: Complete this step within 5 minutes of receiving the OTP!

1. Expand **POST /api/auth/verify-otp** endpoint
2. Click **"Try it out"**
3. Enter OTP code:

```json
{
  "email": "john.doe@example.com",
  "otpCode": "123456"
}
```

4. Click **"Execute"**
5. **Expected Response (200 OK)**:

```json
{
  "isSuccess": true,
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresAt": "2024-01-15T11:30:00Z",
 "user": {
    "id": 1,
      "name": "John Doe",
      "email": "john.doe@example.com",
"roles": ["Customer"]
    }
  },
  "message": "Login successful",
  "errors": []
}
```

**Save These Tokens!**
- `accessToken`: Use for API requests (valid for 60 minutes)
- `refreshToken`: Use to get new access token (valid for 7 days)

**Possible Errors:**
- `401 Unauthorized`: Invalid OTP, OTP expired, or OTP already used
- `400 Bad Request`: Missing email or OTP code

---

### Step 4: Authorize Swagger with JWT Token

Now that you have an access token, authorize Swagger to use it:

1. Scroll to top of Swagger page
2. Click the **green "Authorize" button** ?? (or lock icon)
3. In the "Value" field, enter:
   ```
   Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
   ```
   ?? **Important**: Include the word `Bearer` followed by a space, then paste your access token

4. Click **"Authorize"**
5. Click **"Close"**

You'll see the lock icon change to **locked** ??, indicating you're authenticated.

---

### Step 5: Test Protected Endpoints

Now test endpoints that require authentication:

#### Get All Users

1. Expand **GET /api/auth/users** endpoint
2. Click **"Try it out"**
3. Click **"Execute"**
4. **Expected Response (200 OK)**:

```json
{
  "isSuccess": true,
"data": [
    {
      "name": "John Doe",
      "email": "john.doe@example.com",
      "phoneNumber": "+1234567890",
      "address": "123 Main St, City, Country"
    }
  ],
  "message": "Success",
  "errors": []
}
```

#### Create a Product (if authenticated)

1. Expand **POST /api/products** endpoint
2. Click **"Try it out"**
3. Enter product data:

```json
{
  "name": "Sample Product",
  "description": "A great product",
  "price": 99.99,
  "stockQuantity": 100
}
```

4. Click **"Execute"**
5. **Expected Response (201 Created)**: Product created successfully

**Authorization Error?**
If you get `401 Unauthorized`:
- Token may have expired (re-login and get new token)
- Token not properly formatted in Authorization header
- Token missing or invalid

---

### Step 6: Refresh Access Token

When your access token expires (after 60 minutes), use the refresh token:

1. Expand **POST /api/auth/refresh-token** endpoint
2. Click **"Try it out"**
3. Enter your refresh token:

```json
{
  "refreshToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

4. Click **"Execute"**
5. **Expected Response (200 OK)**:

```json
{
  "isSuccess": true,
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresAt": "2024-01-15T12:30:00Z"
  },
  "message": "Token refreshed successfully",
  "errors": []
}
```

**Important Notes:**
- Both tokens are refreshed (you get new access + refresh tokens)
- Old tokens are invalidated
- Update your Authorization header with the new access token

**Possible Errors:**
- `401 Unauthorized`: Invalid or expired refresh token
- `400 Bad Request`: Refresh token revoked or not found

---

## ?? Testing with Postman

### Setup Postman Collection

#### 1. Create a New Collection

1. Open Postman
2. Click **"New"** ? **"Collection"**
3. Name it **"Portal API"**
4. Add a variable `baseUrl` with value: `https://localhost:5001` or `http://localhost:5000`

#### 2. Configure Collection Authorization

1. Click on your collection
2. Go to **"Authorization"** tab
3. Type: **Bearer Token**
4. Token: `{{accessToken}}` (we'll set this variable later)

### Test Endpoints

#### Register User

**Request:**
```
POST {{baseUrl}}/api/auth/register
Content-Type: application/json

{
  "name": "Jane Smith",
  "email": "jane.smith@example.com",
  "password": "SecurePass123!",
  "phoneNumber": "+1234567891",
  "address": "456 Oak Ave, Town, Country",
  "roleName": "Seller"
}
```

**Tests Script** (add in "Tests" tab):
```javascript
if (pm.response.code === 201) {
    const response = pm.response.json();
    console.log("User registered with ID:", response.data.userId);
}
```

#### Login

**Request:**
```
POST {{baseUrl}}/api/auth/login
Content-Type: application/json

{
  "email": "jane.smith@example.com",
  "password": "SecurePass123!"
}
```

**Tests Script**:
```javascript
if (pm.response.code === 200) {
    console.log("OTP sent! Check your email for the code.");
}
```

#### Verify OTP

**Request:**
```
POST {{baseUrl}}/api/auth/verify-otp
Content-Type: application/json

{
  "email": "jane.smith@example.com",
  "otpCode": "123456"
}
```

**Tests Script** (saves tokens automatically):
```javascript
if (pm.response.code === 200) {
    const response = pm.response.json();
    
    // Save tokens to collection variables
    pm.collectionVariables.set("accessToken", response.data.accessToken);
    pm.collectionVariables.set("refreshToken", response.data.refreshToken);
    
    console.log("? Access token saved!");
    console.log("Token expires at:", response.data.expiresAt);
}
```

#### Get All Users

**Request:**
```
GET {{baseUrl}}/api/auth/users
Authorization: Bearer {{accessToken}}
```

This will automatically use the saved access token!

#### Refresh Token

**Request:**
```
POST {{baseUrl}}/api/auth/refresh-token
Content-Type: application/json

{
  "refreshToken": "{{refreshToken}}"
}
```

**Tests Script**:
```javascript
if (pm.response.code === 200) {
    const response = pm.response.json();
    
 // Update tokens
    pm.collectionVariables.set("accessToken", response.data.accessToken);
    pm.collectionVariables.set("refreshToken", response.data.refreshToken);
 
    console.log("? Tokens refreshed!");
}
```

---

## ?? Testing with cURL

### Register User

```bash
curl -X POST "https://localhost:5001/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Alice Johnson",
    "email": "alice@example.com",
    "password": "SecurePass123!",
    "phoneNumber": "+1234567892",
 "address": "789 Pine St, Village, Country",
    "roleName": "Customer"
  }' \
  --insecure
```

### Login

```bash
curl -X POST "https://localhost:5001/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "alice@example.com",
    "password": "SecurePass123!"
  }' \
  --insecure
```

### Verify OTP

```bash
curl -X POST "https://localhost:5001/api/auth/verify-otp" \
  -H "Content-Type: application/json" \
  -d '{
  "email": "alice@example.com",
  "otpCode": "123456"
  }' \
  --insecure
```

### Get Users (with JWT)

```bash
curl -X GET "https://localhost:5001/api/auth/users" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN_HERE" \
  --insecure
```

### Refresh Token

```bash
curl -X POST "https://localhost:5001/api/auth/refresh-token" \
  -H "Content-Type: application/json" \
  -d '{
    "refreshToken": "YOUR_REFRESH_TOKEN_HERE"
  }' \
  --insecure
```

**Note**: Remove `--insecure` flag in production environments.

---

## ?? Common Test Scenarios

### Scenario 1: Successful Complete Flow

```
1. Register: jane@example.com ?
2. Login: jane@example.com ?
3. Check Email: OTP = 123456 ?
4. Verify OTP: 123456 ?
5. Get Tokens: Access + Refresh ?
6. Access API: GET /api/auth/users ?
```

### Scenario 2: Invalid Password

```
1. Register: john@example.com ?
2. Login: john@example.com with wrong password ?
   Response: 401 Unauthorized - "Invalid credentials"
```

### Scenario 3: Expired OTP

```
1. Register: sarah@example.com ?
2. Login: sarah@example.com ?
3. Wait 6+ minutes ?
4. Verify OTP: 123456 ?
   Response: 401 Unauthorized - "OTP expired or invalid"
5. Solution: Login again to get new OTP
```

### Scenario 4: Reusing OTP

```
1. Login: bob@example.com ?
2. Verify OTP: 123456 ? (First time - Success)
3. Verify OTP: 123456 again ?
   Response: 401 Unauthorized - "OTP already used"
4. Solution: Login again to get new OTP
```

### Scenario 5: Expired Access Token

```
1. Login and get tokens ?
2. Wait 61+ minutes ?
3. Access API with old token ?
   Response: 401 Unauthorized
4. Use refresh token to get new access token ?
5. Access API with new token ?
```

### Scenario 6: Different Roles

**Register as Customer:**
```json
{
  "email": "customer@example.com",
  "roleName": "Customer"
}
```

**Register as Seller:**
```json
{
  "email": "seller@example.com",
  "roleName": "Seller"
}
```

Both roles can access the same endpoints currently, but can be restricted later with `[Authorize(Roles = "Seller")]`.

---

## ?? Inspecting JWT Tokens

### Using jwt.io

1. Go to [https://jwt.io](https://jwt.io)
2. Paste your access token in the "Encoded" field
3. View decoded payload:

```json
{
  "sub": "1",
  "email": "john.doe@example.com",
  "name": "John Doe",
  "role": "Customer",
  "jti": "unique-token-id",
  "exp": 1705319400,
  "iss": "Portal-auth-api",
  "aud": "Portal-client"
}
```

**Token Claims:**
- `sub`: User ID
- `email`: User's email
- `name`: User's name
- `role`: User's role
- `exp`: Expiration timestamp (Unix epoch)
- `iss`: Token issuer
- `aud`: Token audience

### Using PowerShell

```powershell
$token = "YOUR_ACCESS_TOKEN"
$parts = $token.Split(".")
$payload = $parts[1]
$padding = "=" * (4 - ($payload.Length % 4))
$bytes = [Convert]::FromBase64String($payload + $padding)
[System.Text.Encoding]::UTF8.GetString($bytes)
```

---

## ?? Troubleshooting

### Issue 1: "401 Unauthorized" on Protected Endpoints

**Cause**: Missing, invalid, or expired token

**Solutions:**
- Ensure you've authorized Swagger with `Bearer YOUR_TOKEN`
- Check token expiration at [jwt.io](https://jwt.io)
- If expired, use refresh token to get new access token
- Verify `Authorization` header format: `Bearer <token>` (with space)

### Issue 2: "OTP Not Received"

**Cause**: Email service not configured or email in spam

**Solutions:**
- Check spam/junk folder
- Check console logs for OTP (logged in development mode)
- Verify email settings in `appsettings.json`
- Check email service logs
- Test email service connectivity

### Issue 3: "Database Connection Error"

**Cause**: SQL Server not running or incorrect connection string

**Solutions:**
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Test connection: `dotnet ef database update`
- Check firewall settings

### Issue 4: "400 Bad Request - Email Already Exists"

**Cause**: User with that email already registered

**Solutions:**
- Use different email
- Delete existing user from database
- Login with existing credentials instead

### Issue 5: "500 Internal Server Error"

**Cause**: Unhandled exception in the application

**Solutions:**
- Check application console for stack trace
- Review logs in Output window
- Check database connection
- Verify all required services are registered in `Program.cs`

### Issue 6: Swagger Shows "Fetch Error"

**Cause**: API not running or SSL certificate issue

**Solutions:**
- Verify API is running: `dotnet run`
- Check correct URL in browser
- Trust development certificate: `dotnet dev-certs https --trust`
- Try HTTP endpoint instead: `http://localhost:5000/swagger`

---

## ?? Token Lifetimes Summary

| Token Type | Default Lifetime | Renewable? | Storage |
|------------|------------------|------------|---------|
| **Access Token** | 60 minutes | No | Client memory (do not store in localStorage) |
| **Refresh Token** | 7 days | Yes | Secure HTTP-only cookie (recommended) |
| **OTP Code** | 5 minutes | No | Database (single use) |

---

## ??? Security Best Practices

1. **Never share tokens**: Tokens are like passwords
2. **Use HTTPS in production**: Encrypt all traffic
3. **Store tokens securely**: 
   - Use HTTP-only cookies for refresh tokens
   - Store access tokens in memory, not localStorage
4. **Rotate secrets regularly**: Change JWT secret key periodically
5. **Implement rate limiting**: Prevent brute force attacks
6. **Log authentication attempts**: Monitor for suspicious activity
7. **Use strong passwords**: Enforce password complexity
8. **Enable CORS properly**: Restrict allowed origins in production

---

## ?? Additional Resources

- [JWT Best Practices](https://tools.ietf.org/html/rfc8725)
- [OWASP Authentication Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html)
- [Microsoft Identity Platform](https://docs.microsoft.com/en-us/azure/active-directory/develop/)

---

## ?? Quick Reference Card

### Complete Authentication Flow (Copy-Paste Ready)

**1. Register**
```json
POST /api/auth/register
{
  "name": "Test User",
  "email": "test@example.com",
  "password": "SecurePass123!",
  "roleName": "Customer"
}
```

**2. Login**
```json
POST /api/auth/login
{
  "email": "test@example.com",
  "password": "SecurePass123!"
}
```

**3. Verify OTP** (check your email or console logs)
```json
POST /api/auth/verify-otp
{
  "email": "test@example.com",
  "otpCode": "123456"
}
```

**4. Access Protected Endpoint**
```
GET /api/auth/users
Authorization: Bearer YOUR_ACCESS_TOKEN
```

**5. Refresh Token** (when access token expires)
```json
POST /api/auth/refresh-token
{
  "refreshToken": "YOUR_REFRESH_TOKEN"
}
```

---

**Happy Testing! ??**

For issues or questions, refer to the main [README.md](./README.md) or contact the development team.
