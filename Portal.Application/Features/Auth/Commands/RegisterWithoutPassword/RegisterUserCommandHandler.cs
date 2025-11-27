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

namespace Portal.Application.Features.Auth.Commands.Register
{
    public class RegisterCommandHandler
        : IRequestHandler<RegisterUserCommand, ApiResponse<RegisterResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtService _jwtService;
        private readonly IMediator _mediator;
        private readonly ILogger<RegisterCommandHandler> _logger;
        private readonly INotificationService _notificationService;

        public RegisterCommandHandler(
            IUnitOfWork unitOfWork,
            IJwtService jwtService,
            IMediator mediator,
            ILogger<RegisterCommandHandler> logger,
            INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _jwtService = jwtService;
            _mediator = mediator;
            _logger = logger;
            _notificationService = notificationService;
        }

        public async Task<ApiResponse<RegisterResponseDto>> Handle(
            RegisterUserCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                var email = request.Email.Trim().ToLowerInvariant();

                // Check if this email already has a registered user
                var existingUser = await _unitOfWork.UserRepository
                    .GetByEmailAsync(email, cancellationToken);

                if (existingUser != null)
                {
                    return ApiResponse<RegisterResponseDto>.Failure(
                        "EMAIL_EXISTS",
                        "This email is already registered.");
                }

                // Generate activation token
                var token = _jwtService.GenerateActivationToken(email);

                var activationToken = new UserToken
                {
                    Id = Guid.NewGuid(),
                    Token = token,
                    Email = email,
                    CreatedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddHours(24),
                    IsUsed = false
                };

                await _unitOfWork.ActivationTokenRepository.AddAsync(
                    activationToken,
                    cancellationToken
                );

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                // Publish event to send activation email
                await _mediator.Publish(
                    new UserRegisteredEvent(email, token),
                    cancellationToken);

                // Send notification to admins about new user registration
                try
                {
                    var registrationTime = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC");
                    var notificationMessage = $"New user registered: '{email}' at {registrationTime}. Awaiting email verification.";
                    await _notificationService.SendToAdminsAsync(notificationMessage, cancellationToken);
                    _logger.LogInformation("Admin notification sent for new user registration: {Email}", email);
                }
                catch (Exception ex)
                {
                    // Log but don't fail the registration if notification fails
                    _logger.LogWarning(ex, "Failed to send admin notification for user registration: {Email}", email);
                }

                return ApiResponse<RegisterResponseDto>.Success(
                    new RegisterResponseDto
                    {
                        Message = "Activation link sent to email.",
                        UserId = null // We did NOT create a user yet
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering email {Email}", request.Email);

                return ApiResponse<RegisterResponseDto>.Failure(
                    "SERVER_ERROR",
                    "An error occurred while registering.");
            }
        }
    }
}
