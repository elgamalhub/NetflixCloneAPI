using MediatR;
using Portal.Application.DTOs.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Queries.Content
{
    public class GetAllContentByBrofileIDQuery:IRequest<GetAllContentByBrofileIDResult>
    {
        public Guid? ContentTypeId { get; init; }
        public Guid? ProfileId { get; init; }  // NEW: Filter by profile
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 20;
    }

    public record GetAllContentByBrofileIDResult(List<ContentBasedProfileDto> Contents, int TotalCount);
}
