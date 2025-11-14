using MediatR;
using Portal.Application.DTOs.Auth;

namespace Portal.Application.Queries.Auth
{
    public class GetAllUsersQuery : IRequest<List<UserListDto>>
    {
    }
}
