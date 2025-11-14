# Portal Application - .NET 9 Web API

A comprehensive multi-tenant portal application built with .NET 9, implementing Clean Architecture principles with authentication, authorization, and role-based access control.

## ?? Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Technologies Used](#technologies-used)
- [Getting Started](#getting-started)
- [Database Setup](#database-setup)
- [Authentication Flow](#authentication-flow)
- [API Endpoints](#api-endpoints)
- [Configuration](#configuration)
- [Development Guide](#development-guide)
- [Testing](#testing)

## ?? Overview

This portal application provides:
- ? JWT-based authentication with refresh tokens
- ? Two-Factor Authentication (OTP via email)
- ? Role-based authorization (Customer, Seller)
- ? Clean Architecture implementation
- ? Repository Pattern with Unit of Work
- ? RESTful API design
- ? Entity Framework Core with SQL Server
- ? AutoMapper for object mapping
- ? Swagger/OpenAPI documentation

## ??? Architecture

The application follows **Clean Architecture** principles with clear separation of concerns:

```
???????????????????????????????????????????????????????????
?   Portal.WebApi      ?
?       (Controllers, Program.cs)       ?
?    Presentation Layer   ?
???????????????????????????????????????????????????????????
        ?
         ?
???????????????????????????????????????????????????????????
? Portal.Application    ?
?        (DTOs, Interfaces, Use Cases, Mapping)           ?
?     Application Layer     ?
???????????????????????????????????????????????????????????
         ?
       ?
???????????????????????????????????????????????????????????
?  Portal.Domain      ?
?         (Entities, Domain Interfaces, Logic)      ?
?         Domain Layer          ?
???????????????????????????????????????????????????????????
          ?
         ?
???????????????????????????????????????????????????????????
?                Portal.Infrastructure  ?
?    (DbContext, Repositories, Services, Migrations)      ?
?       Infrastructure Layer  ?
???????????????????????????????????????????????????????????
           ?
       ?
???????????????????????????????????????????????????????????
?      Portal.Shared          ?
?     (Common DTOs, Exceptions, Utilities)         ?
?           Shared Layer       ?
???????????????????????????????????????????????????????????
```

## ?? Project Structure

### Portal.WebApi
The API entry point and presentation layer.

```
Portal.WebApi/
??? Controllers/
?   ??? AuthController.cs       # Authentication endpoints
?   ??? ProductsController.cs   # Product management endpoints
??? Program.cs          # Application bootstrap
??? appsettings.json           # Configuration
??? Portal.WebApi.csproj     # Project file
```

**Responsibilities:**
- HTTP request/response handling
- Routing and endpoint definitions
- Dependency injection setup
- Middleware configuration
- Swagger/OpenAPI configuration

### Portal.Application
Business logic orchestration and application services.

```
Portal.Application/
??? DTOs/
?   ??? Auth/
?   ?   ??? LoginDto.cs  # Login request/response
?   ?   ??? RegisterDto.cs      # Registration DTOs
?   ?   ??? VerifyOtpDto.cs     # OTP verification DTOs
?   ?   ??? RefreshTokenDto.cs  # Token refresh DTOs
? ?   ??? UserListDto.cs      # User listing DTO
?   ??? ProductDto.cs           # Product DTOs
??? Interfaces/
?   ??? IAuthService.cs# Auth service contract
?   ??? IJwtService.cs          # JWT service contract
?   ??? IPasswordHasher.cs      # Password hashing contract
?   ??? IEmailService.cs        # Email service contract
??? UseCases/
?   ??? CreateProductHandler.cs # Product use cases
??? Mapping/
?   ??? UserProfile.cs          # AutoMapper profiles
??? Portal.Application.csproj
```

**Responsibilities:**
- Define DTOs for data transfer
- Declare service interfaces
- Implement use cases and business workflows
- Object mapping configuration
- Validation logic

### Portal.Domain
Core business entities and domain logic.

```
Portal.Domain/
??? Entities/
?   ??? User.cs  # User entity
?   ??? Role.cs   # Role entity
?   ??? UserRole.cs           # User-Role junction
?   ??? RefreshToken.cs         # Refresh token entity
?   ??? OTP.cs     # OTP entity
?   ??? Product.cs              # Product entity
??? Interfaces/
?   ??? IRepository.cs        # Generic repository
?   ??? IUnitOfWork.cs          # Unit of work pattern
??? Portal.Domain.csproj
```

**Responsibilities:**
- Define domain entities
- Business rules and domain logic
- Repository abstractions
- Domain events (if applicable)

### Portal.Infrastructure
Data access and external service implementations.

```
Portal.Infrastructure/
??? Persistence/
?   ??? AppDbContext.cs    # EF Core DbContext
?   ??? AppDbContext.DbSets.cs  # DbSet definitions
?   ??? SeedData.cs        # Database seeding
?   ??? Configurations/
?    ??? UserConfiguration.cs
?     ??? RoleConfiguration.cs
?       ??? UserRoleConfiguration.cs
?       ??? RefreshTokenConfiguration.cs
?       ??? OTPConfiguration.cs
? ??? ProductConfiguration.cs
??? Repositories/
?   ??? Repository.cs           # Generic repository implementation
?   ??? UnitOfWork.cs           # Unit of work implementation
??? Services/
?   ??? AuthService.cs          # Authentication service
?   ??? JwtService.cs     # JWT token service
?   ??? PasswordHasherService.cs # Password hashing
?   ??? EmailService.cs         # Email service
??? Migrations/    # EF Core migrations
??? Portal.Infrastructure.csproj
```

**Responsibilities:**
- Database context and configurations
- Repository implementations
- External service integrations
- Data seeding and migrations

### Portal.Shared
Common utilities and cross-cutting concerns.

```
Portal.Shared/
??? DTOs/
?   ??? ApiResponse.cs      # Standard API response wrapper
??? Exceptions/
?   ??? DomainExceptions.cs     # Custom exceptions
??? Portal.Shared.csproj
```

**Responsibilities:**
- Shared DTOs across layers
- Common exceptions
- Utility classes
- Constants and enums

## ??? Technologies Used

| Category | Technology |
|----------|-----------|
| **Framework** | .NET 9.0 |
| **Language** | C# 13 |
| **Database** | SQL Server |
| **ORM** | Entity Framework Core 9.0 |
| **Authentication** | JWT Bearer Tokens |
| **API Documentation** | Swagger/Swashbuckle 6.10.2 |
| **Object Mapping** | AutoMapper 12.0.1 |
| **Security** | BCrypt.Net for password hashing |

## ?? Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads) (LocalDB, Express, or full version)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/) with C# extension
- [Git](https://git-scm.com/)

### Installation Steps

1. **Clone the repository**
   ```bash
 git clone <repository-url>
   cd portal
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Update connection string**
   
   Edit `Portal.WebApi/appsettings.json` and update the connection string:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=PortalDB;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

4. **Apply migrations**
   ```bash
   cd Portal.WebApi
   dotnet ef database update
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Access Swagger UI**
   
 Navigate to: `https://localhost:5001/swagger` or `http://localhost:5000/swagger`

## ??? Database Setup

### Connection String Configuration

The application uses SQL Server. Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=PortalDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

**Connection string formats:**

- **LocalDB**: `Server=(localdb)\\mssqllocaldb;Database=PortalDB;Trusted_Connection=True;`
- **SQL Express**: `Server=.\\SQLEXPRESS;Database=PortalDB;Trusted_Connection=True;`
- **Remote Server**: `Server=YOUR_SERVER;Database=PortalDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;`

### Database Migrations

The application automatically applies migrations in development mode. To manually manage migrations:

```bash
# Create a new migration
dotnet ef migrations add MigrationName --project Portal.Infrastructure --startup-project Portal.WebApi

# Update database
dotnet ef database update --project Portal.Infrastructure --startup-project Portal.WebApi

# Remove last migration
dotnet ef migrations remove --project Portal.Infrastructure --startup-project Portal.WebApi

# Generate SQL script
dotnet ef migrations script --project Portal.Infrastructure --startup-project Portal.WebApi
```

### Database Schema

The database includes the following tables:

- **Users**: User accounts with email, password hash, and profile info
- **Roles**: System roles (Customer, Seller)
- **UserRoles**: Many-to-many relationship between Users and Roles
- **RefreshTokens**: JWT refresh tokens for authentication
- **OTPs**: One-time passwords for two-factor authentication
- **Products**: Product catalog

### Seed Data

The application seeds default roles on startup:
- **Customer** - Regular user role
- **Seller** - Seller/vendor role

## ?? Authentication Flow

### Registration Flow

```mermaid
sequenceDiagram
    Client->>API: POST /api/auth/register
    API->>AuthService: RegisterAsync()
    AuthService->>Database: Create User
    AuthService->>Database: Assign Role
  AuthService-->>Client: 201 Created
```

### Login Flow (Two-Factor Authentication)

```mermaid
sequenceDiagram
    Client->>API: POST /api/auth/login
API->>AuthService: LoginAsync()
  AuthService->>Database: Validate Credentials
    AuthService->>EmailService: Send OTP
    AuthService->>Database: Store OTP
    AuthService-->>Client: OTP Sent Message
    
    Client->>API: POST /api/auth/verify-otp
    API->>AuthService: VerifyOtpAsync()
    AuthService->>Database: Validate OTP
    AuthService->>JwtService: Generate Tokens
    AuthService->>Database: Store Refresh Token
    AuthService-->>Client: Access & Refresh Tokens
```

### Token Refresh Flow

```mermaid
sequenceDiagram
    Client->>API: POST /api/auth/refresh-token
    API->>AuthService: RefreshTokenAsync()
    AuthService->>Database: Validate Refresh Token
    AuthService->>JwtService: Generate New Tokens
    AuthService->>Database: Update Refresh Token
    AuthService-->>Client: New Access & Refresh Tokens
```

## ?? API Endpoints

### Authentication Endpoints

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/register` | Register a new user | ? |
| POST | `/api/auth/login` | Login and request OTP | ? |
| POST | `/api/auth/verify-otp` | Verify OTP and get tokens | ? |
| POST | `/api/auth/refresh-token` | Refresh access token | ? |
| GET | `/api/auth/users` | Get all users | ? |

### Product Endpoints

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/products` | Get all products | ? |
| POST | `/api/products` | Create a product | ? |

*More endpoints to be documented as implemented*

## ?? Configuration

### JWT Settings

Configure JWT settings in `appsettings.json`:

```json
{
  "Jwt": {
    "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLongForHS256Algorithm",
    "Issuer": "Portal-auth-api",
    "Audience": "Portal-client",
    "AccessTokenExpiryMinutes": "60",
  "RefreshTokenExpiryDays": "7"
  }
}
```

**Important Security Notes:**
- Use a strong, random secret key (minimum 32 characters for HS256)
- Store secrets in environment variables or Azure Key Vault in production
- Never commit secrets to source control
- Use different keys for development and production

### Email Configuration

Update email settings for OTP delivery in `appsettings.json`:

```json
{
  "Email": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "your-email@gmail.com",
    "SenderPassword": "your-app-password"
  }
}
```

## ????? Development Guide

### For New Developers

Welcome! Here's how to understand and contribute to this project:

#### 1. **Understand the Architecture**

Start by reviewing the [Architecture](#architecture) section. The application follows Clean Architecture:

- **Domain** ? Core business entities (User, Product, Role)
- **Application** ? Business logic and DTOs
- **Infrastructure** ? Database and external services
- **WebApi** ? HTTP endpoints and configuration

#### 2. **Code Flow Example: User Registration**

Let's trace how user registration works:

1. **Request arrives** ? `AuthController.Register()` in `Portal.WebApi`
2. **Controller calls service** ? `IAuthService.RegisterAsync()` from `Portal.Application`
3. **Service implementation** ? `AuthService.RegisterAsync()` in `Portal.Infrastructure`
4. **Data access** ? Uses `IUnitOfWork` to access repositories
5. **Database operation** ? EF Core saves to SQL Server
6. **Response** ? Returns `ApiResponse<T>` wrapper

#### 3. **Adding a New Feature**

Follow this checklist:

**Step 1: Define Domain Entity** (if needed)
```csharp
// Portal.Domain/Entities/YourEntity.cs
public class YourEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    // Add properties
}
```

**Step 2: Create DTOs**
```csharp
// Portal.Application/DTOs/YourEntityDto.cs
public class YourEntityDto
{
    public string Name { get; set; }
}
```

**Step 3: Define Service Interface**
```csharp
// Portal.Application/Interfaces/IYourService.cs
public interface IYourService
{
    Task<ApiResponse<YourEntityDto>> GetAsync(int id);
}
```

**Step 4: Implement Service**
```csharp
// Portal.Infrastructure/Services/YourService.cs
public class YourService : IYourService
{
    private readonly IUnitOfWork _unitOfWork;
    
    public YourService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    
    public async Task<ApiResponse<YourEntityDto>> GetAsync(int id)
    {
        // Implementation
    }
}
```

**Step 5: Create Controller**
```csharp
// Portal.WebApi/Controllers/YourController.cs
[ApiController]
[Route("api/[controller]")]
public class YourController : ControllerBase
{
    private readonly IYourService _service;
 
    public YourController(IYourService service)
    {
        _service = service;
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
var result = await _service.GetAsync(id);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }
}
```

**Step 6: Register Services**
```csharp
// Portal.WebApi/Program.cs
builder.Services.AddScoped<IYourService, YourService>();
```

**Step 7: Add Migration** (if database changes)
```bash
dotnet ef migrations add AddYourEntity --project Portal.Infrastructure --startup-project Portal.WebApi
dotnet ef database update --project Portal.Infrastructure --startup-project Portal.WebApi
```

#### 4. **Coding Standards**

- Use async/await for all database operations
- Follow naming conventions (PascalCase for classes, camelCase for parameters)
- Add XML comments to public APIs
- Use cancellation tokens in async methods
- Return `ApiResponse<T>` from service methods
- Log important operations using `ILogger<T>`
- Validate input using data annotations

#### 5. **Common Patterns**

**Repository Pattern**
```csharp
// Access data through UnitOfWork
var users = await _unitOfWork.UserRepository.GetAllAsync(cancellationToken);
await _unitOfWork.SaveChangesAsync(cancellationToken);
```

**API Response Pattern**
```csharp
// Success
return ApiResponse<UserDto>.Success(userDto, "User retrieved successfully");

// Failure
return ApiResponse<UserDto>.Failure("User not found");
```

**Exception Handling**
```csharp
try
{
    // Operation
}
catch (Exception ex)
{
    _logger.LogError(ex, "Error occurred");
    return ApiResponse<T>.Failure("An error occurred");
}
```

#### 6. **Debugging Tips**

- Set breakpoints in controllers and services
- Check SQL queries in the Output window (DbContext logging)
- Use Swagger UI for testing endpoints
- Check application logs for errors
- Validate JWT tokens at [jwt.io](https://jwt.io)

#### 7. **Testing Workflow**

1. Start the application (`dotnet run`)
2. Open Swagger UI (`https://localhost:5001/swagger`)
3. Test authentication flow (see [AUTH_TESTING.md](./AUTH_TESTING.md))
4. Verify database changes in SQL Server Management Studio
5. Check logs in console output

## ?? Testing

### Manual Testing

Use Swagger UI for manual testing. See [AUTH_TESTING.md](./AUTH_TESTING.md) for detailed authentication testing guide.

### Unit Testing (To Be Implemented)

```bash
# Run all tests
dotnet test

# Run tests with coverage
dotnet test /p:CollectCoverage=true
```

## ?? Building for Production

```bash
# Restore dependencies
dotnet restore

# Build in Release mode
dotnet build --configuration Release

# Publish for deployment
dotnet publish --configuration Release --output ./publish
```

## ?? Troubleshooting

### Common Issues

**1. Database Connection Failed**
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure database exists or run migrations

**2. JWT Token Invalid**
- Check `Jwt:SecretKey` length (minimum 32 characters)
- Verify token hasn't expired
- Ensure clock skew settings

**3. Migration Errors**
- Delete `Migrations` folder and recreate
- Check entity configurations in `Portal.Infrastructure/Persistence/Configurations`
- Verify DbContext setup

**4. Swagger Not Loading**
- Check if running in Development mode
- Verify Swagger packages are installed
- Check `Program.cs` configuration

## ?? License

[Your License Here]

## ?? Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## ?? Contact

For questions or support, contact [Your Contact Info]

---

**Happy Coding! ??**
