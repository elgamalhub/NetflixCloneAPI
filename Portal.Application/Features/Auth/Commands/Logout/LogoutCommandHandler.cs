using Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.Features.Auth.Commands.Logout
{
    public class LogoutCommandHandler : IRequestHandler<LogoutCommand, ApiResponse<object>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<LogoutCommandHandler> _logger;

        public LogoutCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<LogoutCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ApiResponse<object>> Handle(
            LogoutCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(request.RefreshToken))
                {
                    await _unitOfWork.RefreshTokenRepository
                        .RevokeTokenAsync(request.RefreshToken, cancellationToken);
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
    }
}
