using MediatR;
using Portal.Domain.Entities;
using System;

namespace Portal.Application.Queries.ContentViewQueries
{
    public class GetContentViewByIdQuery : IRequest<ContentView>
    {
        public Guid Id { get; set; }

        public GetContentViewByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}