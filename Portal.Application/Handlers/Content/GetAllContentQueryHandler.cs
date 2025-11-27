using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Portal.Application.DTOs.Content;
using Portal.Application.Queries.Content;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;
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
            var allContents = await _unitOfWork.ContentRepository.GetAllAsync(cancellationToken, c=>c.Episodes);

            var queryable = allContents.AsQueryable();

            // 2️⃣ Apply search
            if (!string.IsNullOrWhiteSpace(filter.SearchText))
            {
                var search = Normalize(filter.SearchText);

                // Split into words for multi-word searching
                var words = search?.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                       .Select(w => w.ToLower());
                foreach (var word in words ?? Enumerable.Empty<string>())
                {
                    queryable = queryable.Where(c =>
                        c.TitleEn.ToLower().Contains(word) ||
                        c.TitleAr.ToLower().Contains(word)
                    );
                }
            }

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
            var allLookups = await _unitOfWork.LookupRepository.GetAllAsync(cancellationToken);
            var allLanguages = allLookups
                .Where(l => l.Type.Equals("Lang", StringComparison.OrdinalIgnoreCase))
                .ToList();
            var languageDict = allLanguages.ToDictionary(l => l.Id, l => l);


            // 5️⃣ Pagination
            var pagedContents = queryable
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToList();
            // get the categoriesIds for each content from contentCategory table
            var contentIds = pagedContents.Select(c => c.Id).ToList();
            var contentCategories = await _unitOfWork.ContentCategoryRepository
                .FindAsync(cc => contentIds.Contains(cc.ContentId), cancellationToken);
            var contentCategoryDict = contentCategories
                .GroupBy(cc => cc.ContentId)
                .ToDictionary(g => g.Key, g => g.Select(cc => cc.CategoryId).ToList());
            var allContentLanguages = await _unitOfWork.ContentLanguageRepository.GetAllAsync(cancellationToken);

            // Languages for this content

            // Assign categoryIds to each content
            
            var contentLanguages = new List<ContentLanguageDto>();
            foreach (var content in pagedContents)
            {
                if (contentCategoryDict.TryGetValue(content.Id, out var categoryIds))
                {
                    foreach (var categoryId in categoryIds)
                    {
                        content.AddCategory(categoryId);
                    }
                }

            }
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
                dto.Languages = allContentLanguages
                .Where(cl => cl.ContentId == c.Id)
                .Select(cl => new ContentLanguageDto
                {
                    LanguageId = cl.LanguageId,
                    LanguageNameEn = languageDict.GetValueOrDefault(cl.LanguageId)?.NameEn ?? "",
                    LanguageNameAr = languageDict.GetValueOrDefault(cl.LanguageId)?.NameAr ?? "",
                    Type = cl.Type
                })
                .ToList();
                return dto;
            }).ToList();

            return new PagedContentDto
            {
                Contents = dtos,
                TotalCount = totalCount
            };
        }
        string? Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            // Replace multiple spaces with a single space
            return Regex.Replace(text.Trim(), @"\s+", " ");
        }
    }
}