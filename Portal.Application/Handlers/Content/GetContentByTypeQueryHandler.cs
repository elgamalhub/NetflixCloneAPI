using AutoMapper;
using MediatR;
using Portal.Application.DTOs.Content;
using Portal.Application.Queries.Content;
using Portal.Domain.Interfaces;

namespace Portal.Application.Handlers.Content
{
    public class GetContentByTypeQueryHandler : IRequestHandler<GetContentByTypeQuery, PagedContentDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetContentByTypeQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PagedContentDto> Handle(GetContentByTypeQuery request, CancellationToken cancellationToken)
        {
            var contents = await _unitOfWork.ContentRepository.FindAsync(
                c => c.ContentTypeId == request.ContentTypeId,
                cancellationToken, c=>c.Episodes);
            var contentCounts = contents.Count();
            var PagenatedContent = contents.Skip((request.PageCount - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();
            // get the categoriesId from ContentCategory table
            // get the categoriesIds for each content from contentCategory table
            var contentIds = PagenatedContent.Select(c => c.Id).ToList();
            var contentCategories = await _unitOfWork.ContentCategoryRepository
                .FindAsync(cc => contentIds.Contains(cc.ContentId), cancellationToken);
            var contentCategoryDict = contentCategories
                .GroupBy(cc => cc.ContentId)
                .ToDictionary(g => g.Key, g => g.Select(cc => cc.CategoryId).ToList());
            // Assign categoryIds to each content
            foreach (var content in PagenatedContent)
            {
                if (contentCategoryDict.TryGetValue(content.Id, out var categoryIds))
                {
                    foreach (var categoryId in categoryIds)
                    {
                        content.AddCategory(categoryId);
                    }
                }
            }


            var dtos = PagenatedContent.Select(c =>
            {
                var dto = _mapper.Map<ContentDto>(c);

                // Type
                var contentType = _unitOfWork.ContentTypeRepository
                    .FindAsync(t => t.Id == c.ContentTypeId, cancellationToken).Result.FirstOrDefault();

                dto.TypeEn = contentType?.NameEn ?? "";
                dto.TypeAr = contentType?.NameAr ?? "";

                // Categories
                var categories = _unitOfWork.CategoryRepository
                    .FindAsync(cat => c.CategoryIds.Contains(cat.Id), cancellationToken).Result.ToList();

                dto.CategoriesEn = categories.Select(cat => cat.NameEn).ToList();
                dto.CategoriesAr = categories.Select(cat => cat.NameAr).ToList();

                // Episodes
                dto.Episodes = c.Episodes.Select(e => new EpisodeDto
                {
                    Id = e.Id,
                    TitleEn = e.TitleEn,
                    TitleAr = e.TitleAr,
                    EpisodeNumber = e.EpisodeNumber,
                    VideoUrl = e.VideoUrl
                }).ToList();

                return dto;
            }).ToList();

            return new PagedContentDto
            {
                Contents = dtos,
                TotalCount = contentCounts
            };
        }
    }
}
