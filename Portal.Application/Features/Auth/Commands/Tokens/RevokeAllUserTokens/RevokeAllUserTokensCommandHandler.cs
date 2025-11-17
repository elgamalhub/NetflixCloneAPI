using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Commands.Tokens.RevokeAllUserTokens
{
    public class RevokeAllUserTokensCommandHandler : IRequestHandler<RevokeAllUserTokensCommand, ApiResponse<object>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RevokeAllUserTokensCommandHandler> _logger;

        public RevokeAllUserTokensCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<RevokeAllUserTokensCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ApiResponse<object>> Handle(
            RevokeAllUserTokensCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                await _unitOfWork.RefreshTokenRepository
                    .RevokeUserTokensAsync(request.UserId, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("All tokens revoked for user: {UserId}", request.UserId);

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
    }
}
