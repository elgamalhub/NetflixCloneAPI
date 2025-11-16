using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.UserListComands
{
    public record UpdateUserListCommand : IRequest<UpdateUserListResult>
    {
        public Guid ListId { get; init; }
        public Guid UserId { get; init; }
        public string NameEn { get; init; } = string.Empty;
        public string NameAr { get; init; } = string.Empty;
        public string? DescriptionEn { get; init; }
        public string? DescriptionAr { get; init; }
        public bool IsPublic { get; init; }
    }

    public record UpdateUserListResult(bool Success, string Message);
}
