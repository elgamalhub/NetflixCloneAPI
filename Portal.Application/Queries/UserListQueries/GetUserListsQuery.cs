using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Queries.UserListQueries
{
    public record GetUserListsQuery(Guid UserId) : IRequest<List<UserListSummaryDto>>;

    public record UserListSummaryDto
    {
        public Guid Id { get; init; }
        public string NameEn { get; init; } = string.Empty;
        public string NameAr { get; init; } = string.Empty;
        public string? DescriptionEn { get; init; }
        public string? DescriptionAr { get; init; }
        public bool IsPublic { get; init; }
        public int ItemCount { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; }
    }
}
