using MediatR;
using Portal.Application.DTOs.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Queries.Content
{
    public class GetContentByCategoryQuery : IRequest<IEnumerable<ContentReadDto>>
    {
        public int CategoryId { get; set; }
    }
}
