using MediatR;
using Portal.Application.DTOs.Content;
using Portal.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Queries.Content
{
    public class GetAllContentQuery : IRequest<(IEnumerable<ContentReadDto> Contents, int TotalCount)>
    {
        public FilterDto Filter { get; set; } = null!;
    }
}
