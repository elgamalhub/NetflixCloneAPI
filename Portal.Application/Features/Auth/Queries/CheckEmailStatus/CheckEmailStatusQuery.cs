using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;

namespace Portal.Application.Features.Auth.Queries.CheckEmailStatus
{
    public record CheckEmailStatusQuery(string Email) : IRequest<ApiResponse<EmailStatusResponseDto>>;
}
