using AutoMapper;
using MediatR;
using Portal.Application.DTOs.Content;
using Portal.Application.Queries.Content;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.Content
{
    public class GetAllContentQueryHandler : IRequestHandler<GetAllContentQuery, PagedContentDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllContentQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PagedContentDto> Handle(GetAllContentQuery request, CancellationToken cancellationToken)
        {
            var filter = request.Filter;

            // 1️⃣ Fetch all content
            var allContents = await _unitOfWork.ContentRepository.GetAllAsync(cancellationToken);

            var queryable = allContents.AsQueryable();

            // 2️⃣ Apply search
            if (!string.IsNullOrWhiteSpace(filter.SearchText))
                queryable = queryable.Where(c =>
                    c.TitleEn.Contains(filter.SearchText) ||
                    c.TitleAr.Contains(filter.SearchText));

            // 3️⃣ Total count
            var totalCount = queryable.Count();

            // 4️⃣ Apply sorting
            queryable = filter.SortBy?.ToLower() switch
            {
                "titleen" => filter.IsDescending ? queryable.OrderByDescending(c => c.TitleEn) : queryable.OrderBy(c => c.TitleEn),
                "titlear" => filter.IsDescending ? queryable.OrderByDescending(c => c.TitleAr) : queryable.OrderBy(c => c.TitleAr),
                "releasedate" => filter.IsDescending ? queryable.OrderByDescending(c => c.ReleaseDate) : queryable.OrderBy(c => c.ReleaseDate),
                _ => filter.IsDescending ? queryable.OrderByDescending(c => c.Id) : queryable.OrderBy(c => c.Id)
            };

            // 5️⃣ Pagination
            var pagedContents = queryable
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToList();

            // 6️⃣ Map to DTOs
            var dtos = pagedContents.Select(c =>
            {
                var dto = _mapper.Map<ContentDto>(c);

                // Fetch ContentType from repository
                var contentType = _unitOfWork.ContentTypeRepository
                    .FindAsync(t => t.Id == c.ContentTypeId, cancellationToken).Result.FirstOrDefault();

                dto.TypeEn = contentType?.NameEn ?? "";
                dto.TypeAr = contentType?.NameAr ?? "";

                // Fetch Categories from repository using _categoryIds
                var categories = _unitOfWork.CategoryRepository
                    .FindAsync(cat => c.CategoryIds.Contains(cat.Id), cancellationToken).Result.ToList();

                dto.CategoriesEn = categories.Select(cat => cat.NameEn).ToList();
                dto.CategoriesAr = categories.Select(cat => cat.NameAr).ToList();

                // Map Episodes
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
                TotalCount = dtos.Count
            };
        }
    }
}