using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.RevokeSession
{
    public class RevokeSessionCommandHandler : IRequestHandler<RevokeSessionCommand, ApiResponse<object>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RevokeSessionCommandHandler> _logger;

        public RevokeSessionCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<RevokeSessionCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ApiResponse<object>> Handle(
            RevokeSessionCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                // Get the refresh token to verify ownership
                var token = await _unitOfWork.RefreshTokenRepository
                    .GetByIdAsync(request.SessionId, cancellationToken);

                if (token == null)
                {
                    _logger.LogWarning(
                        "Session not found: {SessionId} for user: {UserId}",
                        request.SessionId,
                        request.UserId);

                    return ApiResponse<object>.Failure(
                        "NOT_FOUND",
                        "Session not found.");
                }

                // Verify the session belongs to the requesting user
                if (token.UserId != request.UserId)
                {
                    _logger.LogWarning(
                        "User {UserId} attempted to revoke session {SessionId} belonging to user {TokenUserId}",
                        request.UserId,
                        request.SessionId,
                        token.UserId);

                    return ApiResponse<object>.Failure(
                        "FORBIDDEN",
                        "You don't have permission to revoke this session.");
                }

                // Delete the session
                await _unitOfWork.RefreshTokenRepository.DeleteAsync(token, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "Session {SessionId} revoked successfully for user {UserId}",
                    request.SessionId,
                    request.UserId);

                return ApiResponse<object>.Success(new
                {
                    Message = "Session revoked successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error revoking session {SessionId} for user {UserId}",
                    request.SessionId,
                    request.UserId);

                return ApiResponse<object>.Failure(
                    "SERVER_ERROR",
                    "An error occurred while revoking the session.");
            }
        }
    }
}
