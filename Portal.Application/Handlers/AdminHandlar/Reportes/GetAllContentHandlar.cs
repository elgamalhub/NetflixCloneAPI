using MediatR;
using Portal.Application.DTOs.AdminDTO;
using Portal.Application.DTOs.Content;
using Portal.Application.Queries.AdminQuries;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

public class GetAllContentHandler : IRequestHandler<ContentQueryRequest, ApiResponse<ContentWithCountDTO>>
{
    private readonly IUnitOfWork unitOfWork;

    public GetAllContentHandler(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<ContentWithCountDTO>> Handle(ContentQueryRequest request, CancellationToken cancellationToken)
    {
        var allContent = (await unitOfWork.ContentRepository.GetAllAsync(cancellationToken)).AsQueryable();

        
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            string term = request.SearchTerm.ToLower().Trim();
            allContent = allContent.Where(c =>
                (c.TitleEn ?? "").ToLower().Contains(term) ||
                (c.TitleAr ?? "").ToLower().Contains(term) ||
                (c.DescriptionEn ?? "").ToLower().Contains(term) ||
                (c.DescriptionAr ?? "").ToLower().Contains(term)
            );
        }

        var totalCount = allContent.Count();

        var pagedContent = allContent
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new ContentAdminDTO
            {
                Id = c.Id,
                TitleEn = c.TitleEn,
                TitleAr = c.TitleAr,
                DescriptionEn = c.DescriptionEn,
                DescriptionAr = c.DescriptionAr,
                ThumbnailUrl = c.ThumbnailUrl,
                BannerUrl = c.BannerUrl,
                Duration = c.Duration,
                VideoUrl = c.VideoUrl,
                ReleaseDate = c.ReleaseDate,
                AgeRating = c.AgeRating,
                Episodes = c.Episodes.Select(e => new EpisodeDto
                {
                    Id = e.Id,
                    TitleEn = e.TitleEn,
                    TitleAr = e.TitleAr,
                    VideoUrl = e.VideoUrl
                }).ToList()
            }).ToList();

        var result = new ContentWithCountDTO
        {
            Contents = pagedContent,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };

        return ApiResponse<ContentWithCountDTO>.Success(result);
    }
}
