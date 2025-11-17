using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Features.Auth.Queries
{
    public class GetUserSessionsQueryHandler : IRequestHandler<GetUserSessionsQuery, ApiResponse<UserSessionsResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetUserSessionsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<UserSessionsResponseDto>> Handle(
            GetUserSessionsQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                var tokens = await _unitOfWork.RefreshTokenRepository
                    .GetUserActiveTokensAsync(request.UserId, cancellationToken);

                var sessions = tokens.Select(t => new SessionDto
                {
                    Id = t.Id,
                    IpAddress = t.IpAddress,
                    UserAgent = t.UserAgent,
                    CreatedAt = t.CreatedAt,
                    ExpiresAt = t.ExpiresAt,
                    IsCurrentSession = false // You can enhance this by comparing with current request token
                }).ToList();

                return ApiResponse<UserSessionsResponseDto>.Success(
                    new UserSessionsResponseDto { ActiveSessions = sessions });
            }
            catch (Exception ex)
            {
                return ApiResponse<UserSessionsResponseDto>.Failure(
                    "SERVER_ERROR",
                    "Failed to retrieve sessions.");
            }
        }
    }
}
