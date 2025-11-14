using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Auth;
using Portal.Application.Interfaces;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;
    private readonly IEmailService _emailService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtService jwtService,
        IEmailService emailService,
        ILogger<AuthService> logger)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<ApiResponse<RegisterResponseDto>> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate input
            var validationErrors = ValidateRegistrationRequest(request);
            if (validationErrors.Any())
            {
                return ApiResponse<RegisterResponseDto>.ValidationFailure(validationErrors);
            }

            // Check if email already exists
            var existingUser = await _unitOfWork.UserRepository
                .FindAsync(u => u.Email == request.Email, cancellationToken);

            if (existingUser.Any())
            {
                return ApiResponse<RegisterResponseDto>.Failure("EMAIL_ALREADY_EXISTS", "Email is already registered.");
            }

            // Get role
            var roles = await _unitOfWork.RoleRepository
                .FindAsync(r => r.Name == request.Role, cancellationToken);
            var role = roles.FirstOrDefault();

            if (role == null)
            {
                return ApiResponse<RegisterResponseDto>.Failure("INVALID_ROLE", $"Role '{request.Role}' does not exist.");
            }

            // Hash password
            var passwordHash = _passwordHasher.HashPassword(request.Password);

            // Create user
            var user = new User(
                request.Email,
                passwordHash,
                request.FullName,
                request.PhoneNumber,
                request.Address
            );

            await _unitOfWork.UserRepository.AddAsync(user, cancellationToken);

            // Assign role
            var userRole = new UserRole(user.Id, role.Id);
            await _unitOfWork.UserRoleRepository.AddAsync(userRole, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Send welcome email
            await _emailService.SendWelcomeEmailAsync(user.Email, user.FullName, cancellationToken);

            // Send activation email with link
            var activationLink = $"http://localhost:49526/signup?activation=true;email={Uri.EscapeDataString(user.Email)}";
            await _emailService.SendActivationEmailAsync(user.Email, activationLink, cancellationToken);

            _logger.LogInformation("User {Email} registered successfully as {Role}", request.Email, request.Role);

            return ApiResponse<RegisterResponseDto>.Success(new RegisterResponseDto
            {
                Message = "Registration successful. Please login to continue.",
                UserId = user.Id
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering user {Email}", request.Email);
            return ApiResponse<RegisterResponseDto>.Failure("REGISTRATION_ERROR", "An error occurred during registration.");
        }
    }

    public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        try
        {
            // Find user by email with roles
            var users = await _unitOfWork.UserRepository
                .FindAsync(u => u.Email == request.Email, cancellationToken,
                   u => u.UserRoles);
            var user = users.FirstOrDefault();

            if (user == null)
            {
                return ApiResponse<LoginResponseDto>.Failure("INVALID_CREDENTIALS", "Invalid email or password.");
            }

            // Verify password
            if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                return ApiResponse<LoginResponseDto>.Failure("INVALID_CREDENTIALS", "Invalid email or password.");
            }

            // Check if user is active
            if (!user.IsActive)
            {
                return ApiResponse<LoginResponseDto>.Failure("ACCOUNT_DISABLED", "Your account has been disabled.");
            }

            // Generate OTP
            var otpCode = GenerateOtpCode();
            var otp = new OTP(user.Id, otpCode, 5); // 5 minutes expiry

            await _unitOfWork.OTPRepository.AddAsync(otp, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Send OTP via email
            await _emailService.SendOtpEmailAsync(user.Email, otpCode, cancellationToken);

            _logger.LogInformation("User {Email} logged in successfully, OTP sent", request.Email);

            return ApiResponse<LoginResponseDto>.Success(new LoginResponseDto
            {
                Message = "User Logged in Successfully and OTP Created Successfully and Email Sent TO user",
                Status = 200,
                Otp = otpCode // For development only - remove in production
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for user {Email}", request.Email);
            return ApiResponse<LoginResponseDto>.Failure("LOGIN_ERROR", "An error occurred during login.");
        }
    }

    public async Task<ApiResponse<VerifyOtpResponseDto>> VerifyOtpAsync(VerifyOtpRequestDto request, CancellationToken cancellationToken = default)
    {
        try
        {
            // Find user by email with roles
            var users = await _unitOfWork.UserRepository
                .FindAsync(u => u.Email == request.Email, cancellationToken,
                    u => u.UserRoles);
            var user = users.FirstOrDefault();

            if (user == null)
            {
                return ApiResponse<VerifyOtpResponseDto>.Failure("INVALID_CREDENTIALS", "Invalid email or password.");
            }

            // Verify password
            if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                return ApiResponse<VerifyOtpResponseDto>.Failure("INVALID_CREDENTIALS", "Invalid email or password.");
            }

            // Find valid OTP
            var otps = await _unitOfWork.OTPRepository
                .FindAsync(o => o.UserId == user.Id && !o.IsUsed, cancellationToken);
            var otp = otps.OrderByDescending(o => o.CreatedAt).FirstOrDefault();

            if (otp == null)
            {
                _logger.LogWarning("No unused OTP found for user {Email}", request.Email);
                return ApiResponse<VerifyOtpResponseDto>.Failure("INVALID_OTP", "No OTP found. Please login first to generate an OTP.");
            }

            // Log OTP details for debugging
            _logger.LogInformation("OTP found - Code: {Code}, IsUsed: {IsUsed}, IsExpired: {IsExpired}, ExpiryDate: {ExpiryDate}",
                otp.Code, otp.IsUsed, otp.IsExpired(), otp.ExpiryDate);

            if (!otp.IsValid(request.Otp))
            {
                _logger.LogWarning("OTP validation failed for user {Email}. Provided: {ProvidedOtp}, Expected: {ExpectedOtp}, IsExpired: {IsExpired}",
                    request.Email, request.Otp, otp.Code, otp.IsExpired());
                return ApiResponse<VerifyOtpResponseDto>.Failure("INVALID_OTP", "Invalid or expired OTP.");
            }

            // Mark OTP as used
            otp.MarkAsUsed();

            // Load roles for the user
            var userRoles = await _unitOfWork.UserRoleRepository
                .FindAsync(ur => ur.UserId == user.Id, cancellationToken);

            var roleIds = userRoles.Select(ur => ur.RoleId).ToList();
            var allRoles = await _unitOfWork.RoleRepository.GetAllAsync(cancellationToken);
            var roles = allRoles.Where(r => roleIds.Contains(r.Id)).Select(r => r.Name).ToList();

            // Generate tokens
            var accessToken = _jwtService.GenerateAccessToken(
                user.Id,
                user.Email,
                user.FullName,
                user.PhoneNumber,
                user.FullName,
                roles,
                new List<string>() // Permissions can be added later
            );

            var refreshTokenString = _jwtService.GenerateRefreshToken();
            var refreshToken = new RefreshToken(user.Id, refreshTokenString, 7); // 7 days expiry

            await _unitOfWork.RefreshTokenRepository.AddAsync(refreshToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User {Email} verified OTP successfully", request.Email);

            return ApiResponse<VerifyOtpResponseDto>.Success(new VerifyOtpResponseDto
            {
                AccessToken = accessToken,
                ExpiresIn = "3600", // 1 hour
                RefreshExpiresIn = "604800", // 7 days
                RefreshToken = refreshTokenString,
                TokenType = "Bearer",
                SessionState = Guid.NewGuid().ToString(),
                Scope = "openid profile email"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying OTP for user {Email}", request.Email);
            return ApiResponse<VerifyOtpResponseDto>.Failure("VERIFY_OTP_ERROR", "An error occurred while verifying OTP.");
        }
    }

    public async Task<ApiResponse<VerifyOtpResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default)
    {
        try
        {
            // Find refresh token with user
            var refreshTokens = await _unitOfWork.RefreshTokenRepository
                .FindAsync(rt => rt.Token == request.RefreshToken, cancellationToken,
                    rt => rt.User);
            var refreshToken = refreshTokens.FirstOrDefault();

            if (refreshToken == null || !refreshToken.IsActive())
            {
                return ApiResponse<VerifyOtpResponseDto>.Failure("INVALID_REFRESH_TOKEN", "Invalid or expired refresh token.");
            }

            var user = refreshToken.User;

            // Revoke old refresh token
            refreshToken.Revoke();

            // Load roles for the user
            var userRoles = await _unitOfWork.UserRoleRepository
                .FindAsync(ur => ur.UserId == user.Id, cancellationToken);

            var roleIds = userRoles.Select(ur => ur.RoleId).ToList();
            var allRoles = await _unitOfWork.RoleRepository.GetAllAsync(cancellationToken);
            var roles = allRoles.Where(r => roleIds.Contains(r.Id)).Select(r => r.Name).ToList();

            // Generate new tokens
            var accessToken = _jwtService.GenerateAccessToken(
                user.Id,
                user.Email,
                user.FullName,
                user.PhoneNumber,
                user.FullName,
                roles,
                new List<string>()
            );

            var newRefreshTokenString = _jwtService.GenerateRefreshToken();
            var newRefreshToken = new RefreshToken(user.Id, newRefreshTokenString, 7);

            await _unitOfWork.RefreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Refresh token renewed for user {UserId}", user.Id);

            return ApiResponse<VerifyOtpResponseDto>.Success(new VerifyOtpResponseDto
            {
                AccessToken = accessToken,
                ExpiresIn = "3600",
                RefreshExpiresIn = "604800",
                RefreshToken = newRefreshTokenString,
                TokenType = "Bearer",
                SessionState = Guid.NewGuid().ToString(),
                Scope = "openid profile email"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error refreshing token");
            return ApiResponse<VerifyOtpResponseDto>.Failure("REFRESH_TOKEN_ERROR", "An error occurred while refreshing token.");
        }
    }

    private List<ValidationErrorDto> ValidateRegistrationRequest(RegisterRequestDto request)
    {
        var errors = new List<ValidationErrorDto>();

        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            errors.Add(new ValidationErrorDto { Code = "FULLNAME_REQUIRED", Message = "Full name is required." });
        }

        if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains("@"))
        {
            errors.Add(new ValidationErrorDto { Code = "INVALID_EMAIL", Message = "Valid email is required." });
        }

        if (string.IsNullOrWhiteSpace(request.PhoneNumber))
        {
            errors.Add(new ValidationErrorDto { Code = "PHONE_REQUIRED", Message = "Phone number is required." });
        }

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
        {
            errors.Add(new ValidationErrorDto { Code = "WEAK_PASSWORD", Message = "Password must be at least 8 characters." });
        }

        if (request.Password != request.ConfirmPassword)
        {
            errors.Add(new ValidationErrorDto { Code = "PASSWORD_MISMATCH", Message = "Passwords do not match." });
        }

        if (request.Role != "Customer" && request.Role != "Seller")
        {
            errors.Add(new ValidationErrorDto { Code = "INVALID_ROLE", Message = "Role must be either 'Customer' or 'Seller'." });
        }

        return errors;
    }

    private string GenerateOtpCode()
    {
        var random = new Random();
        return random.Next(100000, 999999).ToString();
    }

    public async Task<ApiResponse<string>> SendActivationLinkAsync(SendActivationLinkRequestDto request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains("@"))
        {
            return ApiResponse<string>.Failure("INVALID_EMAIL", "Valid email is required.");
        }
        var activationLink = $"http://localhost:49526/signup?activation=true;email={Uri.EscapeDataString(request.Email)}";
        await _emailService.SendActivationEmailAsync(request.Email, activationLink, cancellationToken);
        _logger.LogInformation("Activation link sent to {Email}", request.Email);
        return ApiResponse<string>.Success("Activation link sent successfully.");
    }
}
