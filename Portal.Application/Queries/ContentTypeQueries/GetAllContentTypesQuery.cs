using MediatR;

namespace Portal.Application.Queries.ContentTypeQueries
{
    public record GetAllContentTypesQuery : IRequest<List<ContentTypeDto>>;

    public record ContentTypeDto
    {
        public Guid Id { get; init; }
        public string NameEn { get; init; } = string.Empty;
        public string NameAr { get; init; } = string.Empty;
    }
}
