using MediatR;
using Portal.Application.DTOs.Admin;
using Portal.Shared.DTOs;

namespace Portal.Application.Queries.Admin;

public class GetAllUsersQuery : IRequest<ApiResponse<PagedResultDto<UserListDto>>>
{
    public string? Search { get; init; }
    public string? Status { get; init; } // "active" | "suspended"
    public int Page { get; init; } = 1;
    public int Size { get; init; } = 20;
}