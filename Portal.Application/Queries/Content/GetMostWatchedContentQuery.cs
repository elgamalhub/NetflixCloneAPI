using MediatR;
using Portal.Application.DTOs.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Queries.Content
{
    public class GetMostWatchedContentQuery : IRequest<IEnumerable<MostWatchedContentDto>>
    {
        // Number of items to return
        public int Top { get; set; } = 10;

        // Optional: only consider last X days
        public int? LastDays { get; set; }
    }
}
