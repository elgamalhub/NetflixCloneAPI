using Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Crypto.Generators;
using Portal.Application.DTOs.Auth;
using Portal.Application.Interfaces;
using Portal.Domain.Entities;
using Portal.Domain.Events;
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
    private readonly IMediator _mediator;

    public AuthService(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtService jwtService,
        IEmailService emailService,
        ILogger<AuthService> logger,
        IMediator mediator)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _emailService = emailService;
        _logger = logger;
        _mediator = mediator;
    }



    #region Registration & Activation

    // DONE
    public async Task<ApiResponse<RegisterResponseDto>> CreateUserAndActivationTokenAsync(
    string email,
    CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(email))
                return ApiResponse<RegisterResponseDto>.Failure("INVALID_EMAIL", "Email is required.");

            email = email.Trim().ToLowerInvariant();

            var existingUser = await _unitOfWork.UserRepository.GetByEmailAsync(email, cancellationToken);
            if (existingUser is not null)
            {
                _logger.LogWarning("Registration attempt with existing email: {Email}", email);
                return ApiResponse<RegisterResponseDto>.Failure("EMAIL_EXISTS", "Email is already registered.");
            }

            var user = new User(email);
            await _unitOfWork.UserRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Generate activation token
            var token = _jwtService.GenerateActivationToken(user.Id, user.Email);
            var activationToken = new UserActivationToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = token,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddHours(24),
                IsUsed = false
            };
            await _unitOfWork.ActivationTokenRepository.AddAsync(activationToken, cancellationToken);

            // Save all changes first
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Publish Domain Event AFTER saving
            await _mediator.Publish(new UserRegisteredEvent(user.Id, user.Email, token), cancellationToken);

            return ApiResponse<RegisterResponseDto>.Success(
                new RegisterResponseDto { Message = "Activation link sent to email." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering user with email {Email}", email);
            return ApiResponse<RegisterResponseDto>.Failure("SERVER_ERROR", "An error occurred while processing your request.");
        }
    }


    public async Task<ApiResponse<VerifyActivationResponseDto>> VerifyActivationTokenAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                _logger.LogWarning("Verification attempt with empty token");
                return ApiResponse<VerifyActivationResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Token is required.");
            }

            // Validate JWT token structure and signature
            var tokenValidation = _jwtService.ValidateActivationToken(token);
            if (!tokenValidation.IsValid)
            {
                _logger.LogWarning("Invalid JWT token format: {Error}", tokenValidation.ErrorMessage);
                return ApiResponse<VerifyActivationResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid activation token format.");
            }

            // Get valid token from database (checks: exists, not used, not expired)
            var activationToken = await _unitOfWork.ActivationTokenRepository
                .GetValidTokenAsync(token, cancellationToken);

            if (activationToken == null)
            {
                _logger.LogWarning("Activation token not found or invalid");
                return ApiResponse<VerifyActivationResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid or expired activation token.");
            }

            // Get user
            var user = await _unitOfWork.UserRepository
                .GetByIdAsync(activationToken.UserId, cancellationToken);

            if (user == null)
            {
                _logger.LogError(
                    "User not found for activation token: {TokenId}, UserId: {UserId}",
                    activationToken.Id,
                    activationToken.UserId);
                return ApiResponse<VerifyActivationResponseDto>.Failure(
                    "USER_NOT_FOUND",
                    "User not found.");
            }

            // Check if user is already verified/activated
            if (user.IsEmailVerified)
            {
                _logger.LogWarning(
                    "Attempt to activate already verified user: {Email}",
                    user.Email);
                return ApiResponse<VerifyActivationResponseDto>.Failure(
                    "ALREADY_ACTIVATED",
                    "This account is already activated. Please login.");
            }

            // Verify user ID matches token
            if (user.Id != tokenValidation.UserId)
            {
                _logger.LogWarning(
                    "Token userId mismatch. Token: {TokenUserId}, User: {UserId}",
                    tokenValidation.UserId,
                    user.Id);
                return ApiResponse<VerifyActivationResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid activation token.");
            }

            _logger.LogInformation(
                "Activation token verified successfully for user: {Email}",
                user.Email);

            return ApiResponse<VerifyActivationResponseDto>.Success(
                new VerifyActivationResponseDto
                {
                    UserId = user.Id,
                    Email = user.Email,
                    IsValid = true,
                    Message = "Token is valid. Please set your password."
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying activation token");
            return ApiResponse<VerifyActivationResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while verifying the token.");
        }
    }

    #endregion

    public async Task<ApiResponse<SetPasswordResponseDto>> SetPasswordAsync(
        string token,
        string password,
        string confirmPassword,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(token))
                return ApiResponse<SetPasswordResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Token is required.");

            if (string.IsNullOrWhiteSpace(password))
                return ApiResponse<SetPasswordResponseDto>.Failure(
                    "INVALID_PASSWORD",
                    "Password is required.");

            if (password != confirmPassword)
                return ApiResponse<SetPasswordResponseDto>.Failure(
                    "PASSWORD_MISMATCH",
                    "Passwords do not match.");

            if (password.Length < 8)
                return ApiResponse<SetPasswordResponseDto>.Failure(
                    "WEAK_PASSWORD",
                    "Password must be at least 8 characters long.");

            // Get valid token from database
            var activationToken = await _unitOfWork.ActivationTokenRepository
                .GetValidTokenAsync(token, cancellationToken);

            if (activationToken == null)
            {
                _logger.LogWarning("Invalid or expired token for password setup");
                return ApiResponse<SetPasswordResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid or expired activation token.");
            }

            // Get user
            var user = await _unitOfWork.UserRepository
                .GetByIdAsync(activationToken.UserId, cancellationToken);

            if (user == null)
            {
                _logger.LogError(
                    "User not found for token: {TokenId}",
                    activationToken.Id);
                return ApiResponse<SetPasswordResponseDto>.Failure(
                    "USER_NOT_FOUND",
                    "User not found.");
            }

            // Check if already activated
            if (user.IsEmailVerified)
            {
                _logger.LogWarning(
                    "Attempt to set password for already activated user: {Email}",
                    user.Email);
                return ApiResponse<SetPasswordResponseDto>.Failure(
                    "ALREADY_ACTIVATED",
                    "This account is already activated.");
            }

            // Hash password and activate user using domain methods
            var passwordHash = _passwordHasher.HashPassword(password);
            user.UpdatePasswordHash(passwordHash);
            user.Activate(); // Sets IsEmailVerified = true, IsActive = true

            // Mark token as used
            activationToken.IsUsed = true;
            activationToken.UsedAt = DateTime.UtcNow;

            // Save changes
            await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.ActivationTokenRepository.UpdateAsync(
                activationToken,
                cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "User {Email} activated account successfully",
                user.Email);

            // Publish UserActivatedEvent - handler will send welcome email
            await _mediator.Publish(
                new UserActivatedEvent(user.Id, user.Email),
                cancellationToken);

            return ApiResponse<SetPasswordResponseDto>.Success(
                new SetPasswordResponseDto
                {
                    Message = "Account activated successfully. You can now login."
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting password for activation token");
            return ApiResponse<SetPasswordResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while setting the password.");
        }
    }

    public async Task<ApiResponse<RegisterResponseDto>> ResendActivationLinkAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(email))
                return ApiResponse<RegisterResponseDto>.Failure(
                    "INVALID_EMAIL",
                    "Email is required.");

            email = email.Trim().ToLowerInvariant();

            // Find user
            var user = await _unitOfWork.UserRepository
                .GetByEmailAsync(email, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning(
                    "Resend activation attempt for non-existent email: {Email}",
                    email);
                return ApiResponse<RegisterResponseDto>.Failure(
                    "USER_NOT_FOUND",
                    "User not found.");
            }

            // Check if already activated
            if (user.IsEmailVerified)
            {
                _logger.LogWarning(
                    "Resend activation attempt for already activated user: {Email}",
                    email);
                return ApiResponse<RegisterResponseDto>.Failure(
                    "ALREADY_ACTIVATED",
                    "This account is already activated.");
            }

            // Invalidate old tokens
            await _unitOfWork.ActivationTokenRepository
                .InvalidateUserTokensAsync(user.Id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Generate new token
            var token = _jwtService.GenerateActivationToken(user.Id, user.Email);

            var activationToken = new UserActivationToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = token,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddHours(24),
                IsUsed = false
            };

            await _unitOfWork.ActivationTokenRepository.AddAsync(
                activationToken,
                cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "New activation token sent to {Email}",
                email);

            // Publish event to send email
            await _mediator.Publish(
                new UserRegisteredEvent(user.Id, user.Email, token),
                cancellationToken);

            return ApiResponse<RegisterResponseDto>.Success(
                new RegisterResponseDto
                {
                    Message = "A new activation link has been sent to your email."
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resending activation link to {Email}", email);
            return ApiResponse<RegisterResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while processing your request.");
        }
    }

    
    #region Login
    public async Task<ApiResponse<LoginResponseDto>> LoginWithPasswordAsync(
        string email,
        string password,
        string? ipAddress = null,
        string? userAgent = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return ApiResponse<LoginResponseDto>.Failure(
                    "INVALID_CREDENTIALS",
                    "Email and password are required.");

            email = email.Trim().ToLowerInvariant();

            // Get user (no need to eager load UserRoles)
            var users = await _unitOfWork.UserRepository.FindAsync(
                u => u.Email == email,
                cancellationToken,
                u => u.Role // Eager load Role navigation property
            );
            var user = users.FirstOrDefault();

            if (user == null)
            {
                _logger.LogWarning("Login attempt for non-existent user: {Email}", email);
                return ApiResponse<LoginResponseDto>.Failure(
                    "INVALID_CREDENTIALS",
                    "Invalid email or password.");
            }

            // Check if email is verified
            if (!user.IsEmailVerified)
            {
                _logger.LogWarning("Login attempt for unverified user: {Email}", email);
                return ApiResponse<LoginResponseDto>.Failure(
                    "EMAIL_NOT_VERIFIED",
                    "Please verify your email first. Check your inbox for activation link.");
            }

            // Check if account is active
            if (!user.IsActive)
            {
                _logger.LogWarning("Login attempt for deactivated user: {Email}", email);
                return ApiResponse<LoginResponseDto>.Failure(
                    "ACCOUNT_DEACTIVATED",
                    "Your account has been deactivated. Please contact support.");
            }

            // Verify password
            if (string.IsNullOrEmpty(user.PasswordHash) ||
                !_passwordHasher.VerifyPassword(password, user.PasswordHash))
            {
                _logger.LogWarning("Failed password login attempt for user: {Email}", email);
                return ApiResponse<LoginResponseDto>.Failure(
                    "INVALID_CREDENTIALS",
                    "Invalid email or password.");
            }

            // Get user role (single role)
            var userRoles = user.Role != null ? new List<string> { user.Role.Name } : new List<string>();

            // Generate JWT tokens
            var accessToken = _jwtService.GenerateAccessToken(
                user.Id,
                user.Email,
                userRoles);

            var refreshTokenString = _jwtService.GenerateRefreshToken();

            // Save refresh token to database
            var refreshToken = new RefreshToken(user.Id, refreshTokenString, expiryDays: 7)
            {
                IpAddress = ipAddress,
                UserAgent = userAgent
            };

            await _unitOfWork.RefreshTokenRepository.AddAsync(refreshToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User {Email} logged in successfully with password", email);

            return ApiResponse<LoginResponseDto>.Success(
                new LoginResponseDto
                {
                    Token = accessToken,
                    RefreshToken = refreshTokenString,
                    Email = user.Email,
                    ExpiresAt = DateTime.UtcNow.AddHours(1) // Access token expiry
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password login for {Email}. Exception: {ExceptionMessage}", email, ex.Message);
            return ApiResponse<LoginResponseDto>.Failure(
                "SERVER_ERROR",
                $"An error occurred during login: {ex.Message}");
        }
    }

    public async Task<ApiResponse<string>> RequestOtpAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = (await _unitOfWork.UserRepository.FindAsync(u => u.Email == email, cancellationToken)).FirstOrDefault();
        if (user == null || !user.IsEmailVerified)
            return ApiResponse<string>.Failure("USER_NOT_FOUND", "User not found or not activated.");

        var otpCode = new Random().Next(100000, 999999).ToString();
        var otp = new OTP(user.Id, otpCode, 5);
        await _unitOfWork.OtpRepository.AddAsync(otp, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _emailService.SendOtpEmailAsync(user.Email, otpCode, cancellationToken);

        return ApiResponse<string>.Success("OTP sent to email.");
    }

    public async Task<ApiResponse<LoginResponseDto>> LoginWithOtpAsync(
        string email,
        string otpCode,
        string? ipAddress = null,
        string? userAgent = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(otpCode))
                return ApiResponse<LoginResponseDto>.Failure(
                    "INVALID_INPUT",
                    "Email and OTP code are required.");

            email = email.Trim().ToLowerInvariant();
            otpCode = otpCode.Trim();

            // Get user
            var user = await _unitOfWork.UserRepository
                .GetByEmailAsync(email, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("OTP login attempt for non-existent user: {Email}", email);
                return ApiResponse<LoginResponseDto>.Failure(
                    "INVALID_OTP",
                    "Invalid OTP code.");
            }

            // Get valid OTP
            var otp = await _unitOfWork.OtpRepository.GetValidOTPAsync(
                otpCode,
                "Login",
                cancellationToken);

            if (otp == null || otp.UserId != user.Id)
            {
                _logger.LogWarning("Invalid OTP login attempt for user: {Email}", email);
                return ApiResponse<LoginResponseDto>.Failure(
                    "INVALID_OTP",
                    "Invalid or expired OTP code.");
            }

            // Check if account is active
            if (!user.IsActive)
            {
                _logger.LogWarning("OTP login attempt for deactivated user: {Email}", email);
                return ApiResponse<LoginResponseDto>.Failure(
                    "ACCOUNT_DEACTIVATED",
                    "Your account has been deactivated.");
            }

            // Mark OTP as used
            otp.MarkAsUsed();

            await _unitOfWork.OtpRepository.UpdateAsync(otp, cancellationToken);

            // Get user roles
            var userRoles = user.UserRoles?.Select(ur => ur.Role.Name).ToList()
                ?? new List<string>();

            // Generate JWT tokens
            var accessToken = _jwtService.GenerateAccessToken(
                user.Id,
                user.Email,
                userRoles);

            var refreshTokenString = _jwtService.GenerateRefreshToken();

            // Save refresh token to database
            var refreshToken = new RefreshToken(user.Id, refreshTokenString, expiryDays: 7)
            {
                IpAddress = ipAddress,
                UserAgent = userAgent
            };

            await _unitOfWork.RefreshTokenRepository.AddAsync(refreshToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User {Email} logged in successfully with OTP", email);

            return ApiResponse<LoginResponseDto>.Success(
                new LoginResponseDto
                {
                    Token = accessToken,
                    RefreshToken = refreshTokenString,
                    Email = user.Email,
                    ExpiresAt = DateTime.UtcNow.AddHours(8)
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during OTP login for {Email}", email);
            return ApiResponse<LoginResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred during login.");
        }
    }

    public async Task<ApiResponse<RegisterResponseDto>> ResendActivationLinkAsync(
        string email,
        string activationUrl,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(email))
                return ApiResponse<RegisterResponseDto>.Failure("INVALID_EMAIL", "Email is required.");

            email = email.Trim().ToLowerInvariant();

            // Find user
            var users = await _unitOfWork.UserRepository
                .FindAsync(u => u.Email == email, cancellationToken);

            var user = users.FirstOrDefault();

            if (user == null)
            {
                _logger.LogWarning("Resend activation attempt for non-existent email: {Email}", email);
                return ApiResponse<RegisterResponseDto>.Failure("USER_NOT_FOUND", "User not found.");
            }

            if (user.IsEmailVerified)
            {
                _logger.LogWarning("Resend activation attempt for already activated user: {Email}", email);
                return ApiResponse<RegisterResponseDto>.Failure(
                    "ALREADY_ACTIVATED",
                    "This account is already activated.");
            }

            // Invalidate old tokens
            await _unitOfWork.ActivationTokenRepository.InvalidateUserTokensAsync(user.Id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Create and send new token
            return await CreateAndSendActivationToken(user, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resending activation link to {Email}", email);
            return ApiResponse<RegisterResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while processing your request.");
        }
    }

    public async Task<ApiResponse<RefreshTokenResponseDto>> RefreshTokenAsync(
        string refreshToken,
        string? ipAddress = null,
        string? userAgent = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return ApiResponse<RefreshTokenResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Refresh token is required.");

            // Get active refresh token from database
            var token = await _unitOfWork.RefreshTokenRepository
                .GetActiveTokenAsync(refreshToken, cancellationToken);

            if (token == null)
            {
                _logger.LogWarning("Invalid or expired refresh token attempt");
                return ApiResponse<RefreshTokenResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid or expired refresh token.");
            }

            var user = token.User;

            // Check if user is still active
            if (!user.IsActive)
            {
                _logger.LogWarning("Refresh token used for deactivated user: {Email}", user.Email);
                return ApiResponse<RefreshTokenResponseDto>.Failure(
                    "ACCOUNT_DEACTIVATED",
                    "Your account has been deactivated.");
            }

            // Generate new tokens
            var userRoles = user.UserRoles?.Select(ur => ur.Role.Name).ToList()
                ?? new List<string>();

            var newAccessToken = _jwtService.GenerateAccessToken(
                user.Id,
                user.Email,
                userRoles);

            var newRefreshTokenString = _jwtService.GenerateRefreshToken();

            // Create new refresh token
            var newRefreshToken = new RefreshToken(user.Id, newRefreshTokenString, expiryDays: 7)
            {
                IpAddress = ipAddress,
                UserAgent = userAgent
            };

            // Revoke old token and save new one
            token.Revoke(newRefreshTokenString);
            await _unitOfWork.RefreshTokenRepository.UpdateAsync(token, cancellationToken);
            await _unitOfWork.RefreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Refresh token rotated for user: {Email}", user.Email);

            return ApiResponse<RefreshTokenResponseDto>.Success(
                new RefreshTokenResponseDto
                {
                    Token = newAccessToken,
                    RefreshToken = newRefreshTokenString,
                    ExpiresAt = DateTime.UtcNow.AddHours(1)
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error refreshing token");
            return ApiResponse<RefreshTokenResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while refreshing token.");
        }
    }

    // UPDATED: Logout now revokes refresh token
    public async Task<ApiResponse<object>> LogoutAsync(
        string? refreshToken,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(refreshToken))
            {
                await _unitOfWork.RefreshTokenRepository
                    .RevokeTokenAsync(refreshToken, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            _logger.LogInformation("User logged out successfully");

            return ApiResponse<object>.Success(new
            {
                Message = "Logged out successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during logout");
            return ApiResponse<object>.Failure(
                "SERVER_ERROR",
                "An error occurred during logout.");
        }
    }


    // NEW: Revoke all user tokens (useful for "logout from all devices")
    public async Task<ApiResponse<object>> RevokeAllUserTokensAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _unitOfWork.RefreshTokenRepository
                .RevokeUserTokensAsync(userId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("All tokens revoked for user: {UserId}", userId);

            return ApiResponse<object>.Success(new
            {
                Message = "All sessions logged out successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error revoking all user tokens");
            return ApiResponse<object>.Failure(
                "SERVER_ERROR",
                "An error occurred while logging out all sessions.");
        }
    }
    #endregion

    private async Task<ApiResponse<RegisterResponseDto>> CreateAndSendActivationToken(
        User user,
        CancellationToken cancellationToken)
    {
        // Generate activation token
        var token = _jwtService.GenerateActivationToken(user.Id, user.Email);
        var activationToken = new UserActivationToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = token,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddHours(24),
            IsUsed = false
        };

        await _unitOfWork.ActivationTokenRepository.AddAsync(activationToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Publish Domain Event AFTER saving
        await _mediator.Publish(new UserRegisteredEvent(user.Id, user.Email, token), cancellationToken);

        return ApiResponse<RegisterResponseDto>.Success(
            new RegisterResponseDto { Message = "Activation link sent to email." });
    }
}


#region Old AuthService
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using Portal.Application.DTOs.Auth;
//using Portal.Application.Interfaces;
//using Portal.Domain.Entities;
//using Portal.Domain.Interfaces;
//using Portal.Shared.DTOs;

//namespace Portal.Infrastructure.Services;

//public class AuthService : IAuthService
//{
//    private readonly IUnitOfWork _unitOfWork;
//    private readonly IPasswordHasher _passwordHasher;
//    private readonly IJwtService _jwtService;
//    private readonly IEmailService _emailService;
//    private readonly ILogger<AuthService> _logger;

//    public AuthService(
//        IUnitOfWork unitOfWork,
//        IPasswordHasher passwordHasher,
//        IJwtService jwtService,
//        IEmailService emailService,
//        ILogger<AuthService> logger)
//    {
//        _unitOfWork = unitOfWork;
//        _passwordHasher = passwordHasher;
//        _jwtService = jwtService;
//        _emailService = emailService;
//        _logger = logger;
//    }

//    public async Task<ApiResponse<RegisterResponseDto>> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
//    {
//        try
//        {
//            // Validate input
//            var validationErrors = ValidateRegistrationRequest(request);
//            if (validationErrors.Any())
//            {
//                return ApiResponse<RegisterResponseDto>.ValidationFailure(validationErrors);
//            }

//            // Check if email already exists
//            var existingUser = await _unitOfWork.UserRepository
//                .FindAsync(u => u.Email == request.Email, cancellationToken);

//            if (existingUser.Any())
//            {
//                return ApiResponse<RegisterResponseDto>.Failure("EMAIL_ALREADY_EXISTS", "Email is already registered.");
//            }

//            // Get role
//            var roles = await _unitOfWork.RoleRepository
//                .FindAsync(r => r.Name == request.Role, cancellationToken);
//            var role = roles.FirstOrDefault();

//            if (role == null)
//            {
//                return ApiResponse<RegisterResponseDto>.Failure("INVALID_ROLE", $"Role '{request.Role}' does not exist.");
//            }

//            // Hash password
//            var passwordHash = _passwordHasher.HashPassword(request.Password);

//            // Create user
//            var user = new User(
//                request.Email,
//                passwordHash,
//                request.FullName,
//                request.PhoneNumber,
//                request.Address
//            );

//            await _unitOfWork.UserRepository.AddAsync(user, cancellationToken);

//            // Assign role
//            var userRole = new UserRole(user.Id, role.Id);
//            await _unitOfWork.UserRoleRepository.AddAsync(userRole, cancellationToken);

//            await _unitOfWork.SaveChangesAsync(cancellationToken);

//            // Send welcome email
//            await _emailService.SendWelcomeEmailAsync(user.Email, user.FullName, cancellationToken);

//            // Send activation email with link
//            var activationLink = $"activation=true;email={Uri.EscapeDataString(user.Email)}";
//            await _emailService.SendActivationEmailAsync(user.Email, activationLink, cancellationToken);

//            _logger.LogInformation("User {Email} registered successfully as {Role}", request.Email, request.Role);

//            return ApiResponse<RegisterResponseDto>.Success(new RegisterResponseDto
//            {
//                Message = "Registration successful. Please login to continue.",
//                UserId = user.Id
//            });
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, "Error registering user {Email}", request.Email);
//            return ApiResponse<RegisterResponseDto>.Failure("REGISTRATION_ERROR", "An error occurred during registration.");
//        }
//    }

//    public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
//    {
//        try
//        {
//            // Find user by email with roles
//            var users = await _unitOfWork.UserRepository
//                .FindAsync(u => u.Email == request.Email, cancellationToken,
//                   u => u.UserRoles);
//            var user = users.FirstOrDefault();

//            if (user == null)
//            {
//                return ApiResponse<LoginResponseDto>.Failure("INVALID_CREDENTIALS", "Invalid email or password.");
//            }

//            // Verify password
//            if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
//            {
//                return ApiResponse<LoginResponseDto>.Failure("INVALID_CREDENTIALS", "Invalid email or password.");
//            }

//            // Check if user is active
//            if (!user.IsActive)
//            {
//                return ApiResponse<LoginResponseDto>.Failure("ACCOUNT_DISABLED", "Your account has been disabled.");
//            }

//            // Generate OTP
//            var otpCode = GenerateOtpCode();
//            var otp = new OTP(user.Id, otpCode, 5); // 5 minutes expiry

//            await _unitOfWork.OTPRepository.AddAsync(otp, cancellationToken);
//            await _unitOfWork.SaveChangesAsync(cancellationToken);

//            // Send OTP via email
//          //  await _emailService.SendOtpEmailAsync(user.Email, otpCode, cancellationToken);

//            _logger.LogInformation("User {Email} logged in successfully, OTP sent", request.Email);

//            return ApiResponse<LoginResponseDto>.Success(new LoginResponseDto
//            {
//                Message = "User Logged in Successfully and OTP Created Successfully and Email Sent TO user",
//                Status = 200,
//                Otp = otpCode // For development only - remove in production
//            });
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, "Error during login for user {Email}", request.Email);
//            return ApiResponse<LoginResponseDto>.Failure("LOGIN_ERROR", "An error occurred during login.");
//        }
//    }

//    public async Task<ApiResponse<VerifyOtpResponseDto>> VerifyOtpAsync(VerifyOtpRequestDto request, CancellationToken cancellationToken = default)
//    {
//        try
//        {
//            // Find user by email with roles
//            var users = await _unitOfWork.UserRepository
//                .FindAsync(u => u.Email == request.Email, cancellationToken,
//                    u => u.UserRoles);
//            var user = users.FirstOrDefault();

//            if (user == null)
//            {
//                return ApiResponse<VerifyOtpResponseDto>.Failure("INVALID_CREDENTIALS", "Invalid email or password.");
//            }

//            // Verify password
//            if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
//            {
//                return ApiResponse<VerifyOtpResponseDto>.Failure("INVALID_CREDENTIALS", "Invalid email or password.");
//            }

//            // Find valid OTP
//            var otps = await _unitOfWork.OTPRepository
//                .FindAsync(o => o.UserId == user.Id && !o.IsUsed, cancellationToken);
//            var otp = otps.OrderByDescending(o => o.CreatedAt).FirstOrDefault();

//            if (otp == null)
//            {
//                _logger.LogWarning("No unused OTP found for user {Email}", request.Email);
//                return ApiResponse<VerifyOtpResponseDto>.Failure("INVALID_OTP", "No OTP found. Please login first to generate an OTP.");
//            }

//            // Log OTP details for debugging
//            _logger.LogInformation("OTP found - Code: {Code}, IsUsed: {IsUsed}, IsExpired: {IsExpired}, ExpiryDate: {ExpiryDate}",
//                otp.Code, otp.IsUsed, otp.IsExpired(), otp.ExpiryDate);

//            if (!otp.IsValid(request.Otp))
//            {
//                _logger.LogWarning("OTP validation failed for user {Email}. Provided: {ProvidedOtp}, Expected: {ExpectedOtp}, IsExpired: {IsExpired}",
//                    request.Email, request.Otp, otp.Code, otp.IsExpired());
//                return ApiResponse<VerifyOtpResponseDto>.Failure("INVALID_OTP", "Invalid or expired OTP.");
//            }

//            // Mark OTP as used
//            otp.MarkAsUsed();

//            // Load roles for the user
//            var userRoles = await _unitOfWork.UserRoleRepository
//                .FindAsync(ur => ur.UserId == user.Id, cancellationToken);

//            var roleIds = userRoles.Select(ur => ur.RoleId).ToList();
//            var allRoles = await _unitOfWork.RoleRepository.GetAllAsync(cancellationToken);
//            var roles = allRoles.Where(r => roleIds.Contains(r.Id)).Select(r => r.Name).ToList();

//            // Generate tokens
//            var accessToken = _jwtService.GenerateAccessToken(
//                user.Id,
//                user.Email,
//                user.FullName,
//                user.PhoneNumber,
//                user.FullName,
//                roles,
//                new List<string>() // Permissions can be added later
//            );

//            var refreshTokenString = _jwtService.GenerateRefreshToken();
//            var refreshToken = new RefreshToken(user.Id, refreshTokenString, 7); // 7 days expiry

//            await _unitOfWork.RefreshTokenRepository.AddAsync(refreshToken, cancellationToken);
//            await _unitOfWork.SaveChangesAsync(cancellationToken);

//            _logger.LogInformation("User {Email} verified OTP successfully", request.Email);

//            return ApiResponse<VerifyOtpResponseDto>.Success(new VerifyOtpResponseDto
//            {
//                AccessToken = accessToken,
//                ExpiresIn = "3600", // 1 hour
//                RefreshExpiresIn = "604800", // 7 days
//                RefreshToken = refreshTokenString,
//                TokenType = "Bearer",
//                SessionState = Guid.NewGuid().ToString(),
//
//
//                Scope = "openid profile email"
//            });
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, "Error verifying OTP for user {Email}", request.Email);
//            return ApiResponse<VerifyOtpResponseDto>.Failure("VERIFY_OTP_ERROR", "An error occurred while verifying OTP.");
//        }
//    }

//    public async Task<ApiResponse<VerifyOtpResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default)
//    {
//        try
//        {
//            // Find refresh token with user
//            var refreshTokens = await _unitOfWork.RefreshTokenRepository
//                .FindAsync(rt => rt.Token == request.RefreshToken, cancellationToken,
//                    rt => rt.User);
//            var refreshToken = refreshTokens.FirstOrDefault();

//            if (refreshToken == null || !refreshToken.IsActive())
//            {
//                return ApiResponse<VerifyOtpResponseDto>.Failure("INVALID_REFRESH_TOKEN", "Invalid or expired refresh token.");
//            }

//            var user = refreshToken.User;

//            // Revoke old refresh token
//            refreshToken.Revoke();

//            // Load roles for the user
//            var userRoles = await _unitOfWork.UserRoleRepository
//                .FindAsync(ur => ur.UserId == user.Id, cancellationToken);

//            var roleIds = userRoles.Select(ur => ur.RoleId).ToList();
//            var allRoles = await _unitOfWork.RoleRepository.GetAllAsync(cancellationToken);
//            var roles = allRoles.Where(r => roleIds.Contains(r.Id)).Select(r => r.Name).ToList();

//            // Generate new tokens
//            var accessToken = _jwtService.GenerateAccessToken(
//                user.Id,
//                user.Email,
//                user.FullName,
//                user.PhoneNumber,
//                user.FullName,
//                roles,
//                new List<string>()
//            );

//            var newRefreshTokenString = _jwtService.GenerateRefreshToken();
//            var newRefreshToken = new RefreshToken(user.Id, newRefreshTokenString, 7);

//            await _unitOfWork.RefreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
//            await _unitOfWork.SaveChangesAsync(cancellationToken);

//            _logger.LogInformation("Refresh token renewed for user {UserId}", user.Id);

//            return ApiResponse<VerifyOtpResponseDto>.Success(new VerifyOtpResponseDto
//            {
//                AccessToken = accessToken,
//                ExpiresIn = "3600",
//                RefreshExpiresIn = "604800",
//                RefreshToken = newRefreshTokenString,
//                TokenType = "Bearer",
//                SessionState = Guid.NewGuid().ToString(),
//                Scope = "openid profile email"
//            });
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, "Error refreshing token");
//            return ApiResponse<VerifyOtpResponseDto>.Failure("REFRESH_TOKEN_ERROR", "An error occurred while refreshing token.");
//        }
//    }

//    private List<ValidationErrorDto> ValidateRegistrationRequest(RegisterRequestDto request)
//    {
//        var errors = new List<ValidationErrorDto>();

//        if (string.IsNullOrWhiteSpace(request.FullName))
//        {
//            errors.Add(new ValidationErrorDto { Code = "FULLNAME_REQUIRED", Message = "Full name is required." });
//        }

//        if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains("@"))
//        {
//            errors.Add(new ValidationErrorDto { Code = "INVALID_EMAIL", Message = "Valid email is required." });
//        }

//        if (string.IsNullOrWhiteSpace(request.PhoneNumber))
//        {
//            errors.Add(new ValidationErrorDto { Code = "PHONE_REQUIRED", Message = "Phone number is required." });
//        }

//        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
//        {
//            errors.Add(new ValidationErrorDto { Code = "WEAK_PASSWORD", Message = "Password must be at least 8 characters." });
//        }

//        if (request.Password != request.ConfirmPassword)
//        {
//            errors.Add(new ValidationErrorDto { Code = "PASSWORD_MISMATCH", Message = "Passwords do not match." });
//        }

//        if (request.Role != "Customer" && request.Role != "Seller")
//        {
//            errors.Add(new ValidationErrorDto { Code = "INVALID_ROLE", Message = "Role must be either 'Customer' or 'Seller'." });
//        }

//        return errors;
//    }

//    private string GenerateOtpCode()
//    {
//        var random = new Random();
//        return random.Next(100000, 999999).ToString();
//    }

//    public async Task<ApiResponse<string>> SendActivationLinkAsync(SendActivationLinkRequestDto request, CancellationToken cancellationToken = default)
//    {
//        if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains("@"))
//        {
//            return ApiResponse<string>.Failure("INVALID_EMAIL", "Valid email is required.");
//        }
//        var activationLink = $"activation=true&email={Uri.EscapeDataString(request.Email)}";
//      //  await _emailService.SendActivationEmailAsync(request.Email, activationLink, cancellationToken);
//        _logger.LogInformation("Activation link sent to {Email}", request.Email);
//        return ApiResponse<string>.Success("Activation link sent successfully.");
//    }
//}
#endregion

