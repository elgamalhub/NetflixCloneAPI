using MediatR;

namespace Portal.Application.Queries.ContentReactionsQueryies
{
    public record GetListContentsQuery : IRequest<UserListDetailsDto?>
    {
        public Guid ListId { get; init; }
        public Guid? RequestingUserId { get; init; }
    }

    public record UserListDetailsDto
    {
        public Guid ListId { get; init; }
        public string NameEn { get; init; } = string.Empty;
        public string NameAr { get; init; } = string.Empty;
        public string? DescriptionEn { get; init; }
        public string? DescriptionAr { get; init; }
        public bool IsPublic { get; init; }
        public List<UserListContentItemDto> Items { get; init; } = new();
    }
    public record UserListContentItemDto
    {
        public Guid ItemId { get; init; }
        public Guid ContentId { get; init; }
        public string TitleEn { get; init; } = string.Empty;
        public string TitleAr { get; init; } = string.Empty;
        public string ThumbnailUrl { get; init; } = string.Empty;
        public string? Notes { get; init; }
        public int DisplayOrder { get; init; }
        public DateTime AddedAt { get; init; }
    }
}
