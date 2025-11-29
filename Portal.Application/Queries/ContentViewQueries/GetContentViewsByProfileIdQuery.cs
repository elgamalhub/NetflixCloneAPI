using MediatR;
using Portal.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Portal.Application.Queries.ContentViewQueries
{
    public class GetContentViewsQuery : IRequest<List<ContentView>>
    {
        public Guid ProfileId { get; set; }
        public Guid? ContentId { get; set; }

        public GetContentViewsQuery(Guid profileId, Guid? contentId)
        {
            ProfileId = profileId;
            ContentId = contentId;
        }
    }
}