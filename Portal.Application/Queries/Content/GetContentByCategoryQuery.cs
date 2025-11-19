using MediatR;
using Portal.Application.DTOs.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Queries.Content
{
    public class GetContentByCategoryQuery : IRequest<PagedContentDto>
    {
        public Guid CategoryId { get; set; }
        public int PageSize { get; set; } = 10;
        public int PageCount { get; set; } = 1;
    }
}
