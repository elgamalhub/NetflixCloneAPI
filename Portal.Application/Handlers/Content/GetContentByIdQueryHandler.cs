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
            var content = await _unitOfWork.ContentRepository.GetByIdAsync(request.Id, cancellationToken, c=>c.Episodes);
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
            // 3️⃣ Fetch Content Categories from ContentCategory table
            var contentCategories = (await _unitOfWork.ContentCategoryRepository
                .FindAsync(cc => cc.ContentId == content.Id, cancellationToken))
                .ToList();
            var categoryIds = contentCategories.Select(cc => cc.CategoryId).ToList();
            foreach (var catId in categoryIds)
            {
                content.AddCategory(catId);
            }
            // 4️⃣ Fetch Categories
            var categories = (await _unitOfWork.CategoryRepository
                .FindAsync(c => content.CategoryIds.Contains(c.Id), cancellationToken))
                .ToList();

            dto.CategoriesEn = categories.Select(c => c.NameEn).ToList();
            dto.CategoriesAr = categories.Select(c => c.NameAr).ToList();

            // 5️⃣ Map Episodes (if series)
            dto.Episodes = content.Episodes.Select(e => new EpisodeDto
            {
                Id = e.Id,
                TitleEn = e.TitleEn,
                TitleAr = e.TitleAr,
                EpisodeNumber = e.EpisodeNumber,
                VideoUrl = e.VideoUrl
            }).ToList();

            return dto;
        }
    }
}
