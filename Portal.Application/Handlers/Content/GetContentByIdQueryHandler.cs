using AutoMapper;
using MediatR;
using Portal.Application.DTOs.Content;
using Portal.Application.Queries.Content;
using Portal.Domain.Interfaces;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.Content
{
    public class GetContentByIdQueryHandler : IRequestHandler<GetContentByIdQuery, ContentDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetContentByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ContentDto?> Handle(GetContentByIdQuery request, CancellationToken cancellationToken)
        {
            // 1️⃣ Fetch content by Id
            var content = await _unitOfWork.ContentRepository
                .GetByIdAsync(request.Id, cancellationToken, c => c.Episodes);

            if (content == null)
                return null;

            // 2️⃣ Map basic fields
            var dto = _mapper.Map<ContentDto>(content);

            // 3️⃣ Fetch ContentType
            var contentType = (await _unitOfWork.ContentTypeRepository
                .FindAsync(t => t.Id == content.ContentTypeId, cancellationToken))
                .FirstOrDefault();

            dto.TypeEn = contentType?.NameEn ?? "";
            dto.TypeAr = contentType?.NameAr ?? "";

            // 4️⃣ Fetch Content Categories
            var contentCategories = (await _unitOfWork.ContentCategoryRepository
                .FindAsync(cc => cc.ContentId == content.Id, cancellationToken))
                .ToList();

            var categoryIds = contentCategories.Select(cc => cc.CategoryId).ToList();
            foreach (var catId in categoryIds)
            {
                content.AddCategory(catId);
            }

            // 5️⃣ Fetch Categories details
            var categories = (await _unitOfWork.CategoryRepository
                .FindAsync(c => content.CategoryIds.Contains(c.Id), cancellationToken))
                .ToList();

            dto.CategoriesEn = categories.Select(c => c.NameEn).ToList();
            dto.CategoriesAr = categories.Select(c => c.NameAr).ToList();

            // 6️⃣ Fetch Languages
            var contentLanguages = (await _unitOfWork.ContentLanguageRepository
                .FindAsync(cl => cl.ContentId == content.Id, cancellationToken))
                .ToList();

            var allLookups = await _unitOfWork.LookupRepository.GetAllAsync(cancellationToken);
            var languageLookups = allLookups
                .Where(l => l.Type.Equals("Lang", StringComparison.OrdinalIgnoreCase))
                .ToDictionary(l => l.Id, l => l);

            dto.Languages = contentLanguages.Select(cl => new ContentLanguageDto
            {
                LanguageId = cl.LanguageId,
                LanguageNameEn = languageLookups.TryGetValue(cl.LanguageId, out var lang) ? lang.NameEn : "",
                LanguageNameAr = languageLookups.TryGetValue(cl.LanguageId, out lang) ? lang.NameAr : "",
                Type = cl.Type
            }).ToList();

            // 7️⃣ Map Episodes (if series)
            dto.Episodes = content.Episodes.Select(e => new EpisodeDto
            {
                Id = e.Id,
                TitleEn = e.TitleEn,
                TitleAr = e.TitleAr,
                EpisodeNumber = e.EpisodeNumber,
                VideoUrl = e.VideoUrl,
            }).ToList();

            return dto;
        }
    }
}
