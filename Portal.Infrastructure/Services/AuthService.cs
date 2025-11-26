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

            // Get Subscriber role (default role for new users)
            var subscriberRole = (await _unitOfWork.RoleRepository
                .FindAsync(r => r.Name == "Subscriber", cancellationToken))
                .FirstOrDefault();
      
 if (subscriberRole == null)
       {
      _logger.LogError("Subscriber role not found in database");
      return ApiResponse<RegisterResponseDto>.Failure(
        "CONFIGURATION_ERROR", 
        "System configuration error. Please contact support.");
            }

            // Create user with Subscriber role
            var user = new User(email, subscriberRole.Id);
            
        await _unitOfWork.UserRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Generate activation token
            var token = _jwtService.GenerateActivationToken(user.Email);
       var activationToken = new UserToken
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
        await _mediator.Publish(new UserRegisteredEvent(user.Email, token), cancellationToken);

       _logger.LogInformation("User registered successfully: {Email}, Token: {Token}", email, token);

            return ApiResponse<RegisterResponseDto>.Success(
           new RegisterResponseDto 
     { 
        Message = "Activation link sent to email.",
              Token = token // Include token for testing in Swagger
    });
        }
 catch (Exception ex)
        {
       _logger.LogError(ex, "Error registering user with email {Email}", email);
          return ApiResponse<RegisterResponseDto>.Failure("SERVER_ERROR", $"An error occurred while processing your request: {ex.Message}");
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
                .GetByIdAsync(activationToken.UserId.Value, cancellationToken);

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

                    Message = "Token is valid. Please set your password.",
                    Email = user.Email,
                    PhoneNumber = user.phoneNumber ?? string.Empty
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
                .GetByIdAsync(activationToken.UserId.Value, cancellationToken);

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
            var token = _jwtService.GenerateActivationToken(user.Email);

            var activationToken = new UserToken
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
                new UserRegisteredEvent(user.Email, token),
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
            return ApiResponse<RegisterResponseDto>. Failure(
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
        CancellationToken cancellationToken = default,
        bool isAdminLogin = false // new flag for admin login
    )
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

            // NEW: Check if payment is completed (skip for admin login)
            if (!isAdminLogin && !user.HasCompletedPayment)
            {
                _logger.LogWarning("Login attempt for user without completed payment: {Email}", email);
                return ApiResponse<LoginResponseDto>.Failure(
                    "PAYMENT_REQUIRED",
                    "Please complete your payment to activate your subscription before logging in.");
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
            var userRole = user.Role;

            // Generate JWT tokens
            var accessToken = _jwtService.GenerateAccessToken(
                user.Id,
                user.Email,
                userRole.Name);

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
                    PhoneNumber = user.phoneNumber ?? string.Empty,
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

        return ApiResponse<string>.Success($"OTP sent to email. Your OTP is: {otpCode}");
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

            // Get user with Role eagerly loaded
            var users = await _unitOfWork.UserRepository.FindAsync(
                u => u.Email == email,
                cancellationToken,
                u => u.Role // Eager load Role navigation property
            );
            var user = users.FirstOrDefault();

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
      
         // NEW: Check if payment is completed
            if (!user.HasCompletedPayment)
  {
         _logger.LogWarning("OTP login attempt for user without completed payment: {Email}", email);
   return ApiResponse<LoginResponseDto>.Failure(
         "PAYMENT_REQUIRED",
        "Please complete your payment to activate your subscription before logging in.");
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

            // Get user role (single role)
            var userRole = user.Role;

            // Generate JWT tokens
            var accessToken = _jwtService.GenerateAccessToken(
                user.Id,
                user.Email,
                userRole.Name);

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
                    PhoneNumber = user.phoneNumber ?? string.Empty,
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

    #region Forgot Password & Reset Password

    public async Task<ApiResponse<ForgotPasswordResponseDto>> ForgotPasswordAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(email))
                return ApiResponse<ForgotPasswordResponseDto>.Failure(
                    "INVALID_EMAIL",
                    "Email is required.");

            email = email.Trim().ToLowerInvariant();

            // Get user
            var user = await _unitOfWork.UserRepository.GetByEmailAsync(email, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("Password reset attempt for non-existent email: {Email}", email);
                // Return success to prevent email enumeration
                return ApiResponse<ForgotPasswordResponseDto>.Success(
                    new ForgotPasswordResponseDto
                    {
                        Message = "If the email exists, a password reset link has been sent."
                    });
            }

            // Check if user is activated
            if (!user.IsEmailVerified)
            {
                _logger.LogWarning("Password reset attempt for unverified user: {Email}", email);
                return ApiResponse<ForgotPasswordResponseDto>.Failure(
                    "EMAIL_NOT_VERIFIED",
                    "Please verify your email first before resetting password.");
            }

            // Invalidate old reset tokens
            await _unitOfWork.ActivationTokenRepository
                .InvalidateUserTokensAsync(user.Id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Generate reset token
            var token = _jwtService.GenerateActivationToken(user.Email);

            var resetToken = new UserToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = token,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddHours(1), // Shorter expiry for reset tokens
                IsUsed = false
            };

            await _unitOfWork.ActivationTokenRepository.AddAsync(resetToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Password reset token generated for user: {Email}", email);

            // TODO: Publish event to send reset email
            // await _mediator.Publish(new PasswordResetRequestedEvent(user.Email, token), cancellationToken);

            return ApiResponse<ForgotPasswordResponseDto>.Success(
                new ForgotPasswordResponseDto
                {
                    Message = "If the email exists, a password reset link has been sent.",
                    Token = token // Include token for testing
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing password reset request for {Email}", email);
            return ApiResponse<ForgotPasswordResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while processing your request.");
        }
    }

    public async Task<ApiResponse<VerifyResetTokenResponseDto>> VerifyResetPasswordTokenAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                _logger.LogWarning("Reset token verification attempt with empty token");
                return ApiResponse<VerifyResetTokenResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Token is required.");
            }

            // Validate JWT token structure
            var tokenValidation = _jwtService.ValidateActivationToken(token);
            if (!tokenValidation.IsValid)
            {
                _logger.LogWarning("Invalid reset token format: {Error}", tokenValidation.ErrorMessage);
                return ApiResponse<VerifyResetTokenResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid reset token format.");
            }

            // Get valid token from database
            var resetToken = await _unitOfWork.ActivationTokenRepository
                .GetValidTokenAsync(token, cancellationToken);

            if (resetToken == null)
            {
                _logger.LogWarning("Reset token not found or invalid");
                return ApiResponse<VerifyResetTokenResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid or expired reset token.");
            }

            // Get user
            var user = await _unitOfWork.UserRepository
                .GetByIdAsync(resetToken.UserId.Value, cancellationToken);

            if (user == null)
            {
                _logger.LogError(
                    "User not found for reset token: {TokenId}, UserId: {UserId}",
                    resetToken.Id,
                    resetToken.UserId);
                return ApiResponse<VerifyResetTokenResponseDto>.Failure(
                    "USER_NOT_FOUND",
                    "User not found.");
            }

            _logger.LogInformation(
                "Reset token verified successfully for user: {Email}",
                user.Email);

            return ApiResponse<VerifyResetTokenResponseDto>.Success(
                new VerifyResetTokenResponseDto
                {
                    Message = "Token is valid. Please enter your new password.",
                    Email = user.Email
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying reset token");
            return ApiResponse<VerifyResetTokenResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while verifying the token.");
        }
    }

    public async Task<ApiResponse<ResetPasswordResponseDto>> ResetPasswordAsync(
        string email,
        string token,
        string newPassword,
        string confirmPassword,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(token))
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Token is required.");

            if (string.IsNullOrWhiteSpace(email))
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "INVALID_EMAIL",
                    "Email is required.");

            if (string.IsNullOrWhiteSpace(newPassword))
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "INVALID_PASSWORD",
                    "Password is required.");

            if (newPassword != confirmPassword)
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "PASSWORD_MISMATCH",
                    "Passwords do not match.");

            if (newPassword.Length < 8)
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "WEAK_PASSWORD",
                    "Password must be at least 8 characters long.");

            email = email.Trim().ToLowerInvariant();

            // Get valid token from database
            var resetToken = await _unitOfWork.ActivationTokenRepository
                .GetValidTokenAsync(token, cancellationToken);

            if (resetToken == null)
            {
                _logger.LogWarning("Invalid or expired token for password reset");
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid or expired reset token.");
            }

            // Get user
            var user = await _unitOfWork.UserRepository
                .GetByIdAsync(resetToken.UserId.Value, cancellationToken);

            if (user == null)
            {
                _logger.LogError(
                    "User not found for reset token: {TokenId}",
                    resetToken.Id);
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "USER_NOT_FOUND",
                    "User not found.");
            }

            // Verify email matches
            if (user.Email.ToLowerInvariant() != email)
            {
                _logger.LogWarning(
                    "Email mismatch in password reset. Token email: {TokenEmail}, Provided: {ProvidedEmail}",
                    user.Email,
                    email);
                return ApiResponse<ResetPasswordResponseDto>.Failure(
                    "INVALID_REQUEST",
                    "Invalid request.");
            }

            // Hash password and update
            var passwordHash = _passwordHasher.HashPassword(newPassword);
            user.UpdatePasswordHash(passwordHash);

            // Mark token as used
            resetToken.IsUsed = true;
            resetToken.UsedAt = DateTime.UtcNow;

            // Save changes
            await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.ActivationTokenRepository.UpdateAsync(
                resetToken,
                cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "User {Email} reset password successfully",
                user.Email);

            // TODO: Publish PasswordResetEvent - handler can send confirmation email
            // await _mediator.Publish(new PasswordResetEvent(user.Id, user.Email), cancellationToken);

            return ApiResponse<ResetPasswordResponseDto>.Success(
                new ResetPasswordResponseDto
                {
                    Message = "Password reset successfully. You can now login with your new password."
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting password");
            return ApiResponse<ResetPasswordResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while resetting the password.");
        }
    }

    #endregion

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
            var userRole = user.Role;

            var newAccessToken = _jwtService.GenerateAccessToken(
                user.Id,
                user.Email,
                userRole.Name);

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
        var token = _jwtService.GenerateActivationToken(user.Email);
        var activationToken = new UserToken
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
        await _mediator.Publish(new UserRegisteredEvent(user.Email, token), cancellationToken);

        return ApiResponse<RegisterResponseDto>.Success(
            new RegisterResponseDto { Message = "Activation link sent to email." });
    }
}

