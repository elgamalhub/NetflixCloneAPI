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

namespace Portal.Application.Features.Auth.Commands.VerifyActivation;

public class VerifyActivationCommandHandler
    : IRequestHandler<VerifyActivationCommand, ApiResponse<VerifyActivationResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;
    private readonly ILogger<VerifyActivationCommandHandler> _logger;
    private readonly IMediator _mediator;

    public VerifyActivationCommandHandler(
        IUnitOfWork unitOfWork,
        IJwtService jwtService,
        ILogger<VerifyActivationCommandHandler> logger,
        IMediator mediator)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _logger = logger;
        _mediator = mediator;
    }

    public async Task<ApiResponse<VerifyActivationResponseDto>> Handle(
        VerifyActivationCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Token))
            {
                return ApiResponse<VerifyActivationResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Token is required.");
            }

            var token = request.Token.Trim();

            var validation = _jwtService.ValidateActivationToken(token);
            if (!validation.IsValid)
            {
                return ApiResponse<VerifyActivationResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid activation token format.");
            }

            var activationToken = await _unitOfWork.ActivationTokenRepository
                .GetValidTokenAsync(token, cancellationToken);

            if (activationToken == null || !activationToken.IsValid())
            {
                return ApiResponse<VerifyActivationResponseDto>.Failure(
                    "INVALID_TOKEN",
                    "Invalid or expired activation token.");
            }

            var defaultRole = await _unitOfWork.RoleRepository.GetByNameAsync("Subscriber", cancellationToken);
            if (defaultRole == null)
                throw new Exception("Default role 'Subscriber' not found in DB.");

            var user = new User(activationToken.Email, defaultRole.Id);
            user.VerifyEmail();

            await _unitOfWork.UserRepository.AddAsync(user);

            activationToken.UserId = user.Id;
            activationToken.MarkAsUsed();

            await _unitOfWork.ActivationTokenRepository.UpdateAsync(activationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Generate access token (valid JWT for API calls)
            var accessToken = _jwtService.GenerateAccessToken(
                user.Id,
                user.Email,
                defaultRole.Name);

            // Generate refresh token
            var refreshTokenString = _jwtService.GenerateRefreshToken();
            var refreshToken = new RefreshToken(user.Id, refreshTokenString, expiryDays: 7);
            await _unitOfWork.RefreshTokenRepository.AddAsync(refreshToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Fire event to send welcome email
            await _mediator.Publish(
                new UserActivatedEvent(user.Id, user.Email),
                cancellationToken);

            _logger.LogInformation("User {Email} activated successfully", user.Email);

            return ApiResponse<VerifyActivationResponseDto>.Success(
                new VerifyActivationResponseDto
                {
                    Token = accessToken,
                    RefreshToken = refreshTokenString,
                    ExpiresAt = DateTime.UtcNow.AddHours(1),
                    Message = "Account activated successfully. You can now choose your plan."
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
}
