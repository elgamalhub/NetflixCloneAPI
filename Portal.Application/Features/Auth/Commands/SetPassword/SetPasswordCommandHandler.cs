using Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Auth;
using Portal.Application.Interfaces;
using Portal.Domain.Entities;
using Portal.Domain.Events;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.SetPassword
{
  public class SetPasswordCommandHandler
    : IRequestHandler<SetPasswordCommand, ApiResponse<SetPasswordResponseDto>>
    {
  private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
   private readonly ILogger<SetPasswordCommandHandler> _logger;
private readonly IJwtService _jwtService;
        private readonly INotificationService _notificationService;

        public SetPasswordCommandHandler(
     IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
ILogger<SetPasswordCommandHandler> logger,
        IJwtService jwtService,
            INotificationService notificationService)
   {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
      _logger = logger;
       _jwtService = jwtService;
            _notificationService = notificationService;
        }

        public async Task<ApiResponse<SetPasswordResponseDto>> Handle(
            SetPasswordCommand request,
       CancellationToken cancellationToken)
    {
      try
       {
  // Validate password and confirmPassword
      if (request.Password != request.ConfirmPassword)
    {
    return ApiResponse<SetPasswordResponseDto>.Failure(
   "PASSWORD_MISMATCH",
           "Passwords do not match.");
     }
         if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
         {
         return ApiResponse<SetPasswordResponseDto>.Failure(
       "WEAK_PASSWORD",
         "Password must be at least 8 characters long.");
      }

          // Normalize email
    var email = request.Email.Trim().ToLowerInvariant();

          // Find user by email
       var user = await _unitOfWork.UserRepository.GetByEmailAsync(email, cancellationToken);

       // SCENARIO 1: User doesn't exist yet -> Create new user (direct registration)
  if (user == null)
      {
    _logger.LogInformation("Creating new user during set password: {Email}", email);

        // Get Subscriber role (default role for new users)
        var roles = await _unitOfWork.RoleRepository.FindAsync(
       r => r.Name == "Subscriber", 
          cancellationToken);
     var subscriberRole = roles.FirstOrDefault();

    if (subscriberRole == null)
     {
            _logger.LogError("Subscriber role not found in database");
             return ApiResponse<SetPasswordResponseDto>.Failure(
            "CONFIGURATION_ERROR", 
                "System configuration error. Please contact support.");
  }

       // Create new user
         user = new Portal.Domain.Entities.User(email, subscriberRole.Id);
          
          // Hash and set password
                var passwordHash = _passwordHasher.HashPassword(request.Password);
     user.UpdatePasswordHash(passwordHash);
      user.VerifyEmail(); // Mark email as verified

          await _unitOfWork.UserRepository.AddAsync(user, cancellationToken);
      await _unitOfWork.SaveChangesAsync(cancellationToken);

    _logger.LogInformation("New user {Email} created with password successfully", email);
             
// Send notification to admins about new user activation
try
   {
       var activationTime = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC");
  var notificationMessage = $"User '{email}' activated their account at {activationTime}. Account is now active.";
         await _notificationService.SendToAdminsAsync(notificationMessage, cancellationToken);
     _logger.LogInformation("Admin notification sent for user activation: {Email}", email);
       }
        catch (Exception ex)
        {
     // Log but don't fail the activation if notification fails
        _logger.LogWarning(ex, "Failed to send admin notification for user activation: {Email}", email);
             }
                }
       // SCENARIO 2: User exists but password not set yet
    else if (string.IsNullOrEmpty(user.PasswordHash))
{
    _logger.LogInformation("Setting password for existing user: {Email}", email);

         // Hash and set password
      var passwordHash = _passwordHasher.HashPassword(request.Password);
           user.UpdatePasswordHash(passwordHash);
         user.VerifyEmail(); // Mark email as verified

       // Save changes
         await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);
               await _unitOfWork.SaveChangesAsync(cancellationToken);

             _logger.LogInformation("User {Email} set password successfully", email);
         
 // Send notification to admins about user activation
           try
         {
         var activationTime = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC");
          var notificationMessage = $"User '{email}' activated their account at {activationTime}. Account is now active.";
 await _notificationService.SendToAdminsAsync(notificationMessage, cancellationToken);
    _logger.LogInformation("Admin notification sent for user activation: {Email}", email);
            }
    catch (Exception ex)
           {
         // Log but don't fail the activation if notification fails
            _logger.LogWarning(ex, "Failed to send admin notification for user activation: {Email}", email);
       }
    }
           // SCENARIO 3: User exists and password already set
        else
      {
        _logger.LogWarning("Attempt to set password for user with existing password: {Email}", email);
     return ApiResponse<SetPasswordResponseDto>.Failure(
       "PASSWORD_ALREADY_SET",
  "Password already set for this account. Please login or reset your password.");
    }

 // Generate JWT tokens for authentication
    var userRole = user.Role?.Name ?? "Subscriber";
     var accessToken = _jwtService.GenerateAccessToken(user.Id, user.Email, userRole);
         var refreshTokenString = _jwtService.GenerateRefreshToken();

      // Save refresh token to database
            var refreshToken = new Portal.Domain.Entities.RefreshToken(user.Id, refreshTokenString, expiryDays: 7);
  await _unitOfWork.RefreshTokenRepository.AddAsync(refreshToken, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

         return ApiResponse<SetPasswordResponseDto>.Success(
          new SetPasswordResponseDto
       {
       Token = accessToken,
 Message = "Password set successfully. Please choose your subscription plan.",
     NextStep = "choose_plan",
   RefreshToken = refreshTokenString,
 ExpiresAt = DateTime.UtcNow.AddHours(1),
    Email = user.Email
   });
   }
            catch (Exception ex)
            {
         _logger.LogError(ex, "Error setting password for email {Email}", request.Email);
            return ApiResponse<SetPasswordResponseDto>.Failure(
        "SERVER_ERROR",
 "An error occurred while setting the password.");
            }
        }
    }
}
