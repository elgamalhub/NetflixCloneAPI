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
    public class GetContentByCategoryQueryHandler : IRequestHandler<GetContentByCategoryQuery, PagedContentDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetContentByCategoryQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PagedContentDto> Handle(GetContentByCategoryQuery request, CancellationToken cancellationToken)
        {
            // 1) Get contentIds that belong to this category using the join table
            var contentIds = (await _unitOfWork.ContentCategoryRepository
                .FindAsync(cc => cc.CategoryId == request.CategoryId, cancellationToken))
                .Select(cc => cc.ContentId)
                .ToList();

            if (!contentIds.Any())
                return new PagedContentDto
                {
                    Contents = new List<ContentDto>(),
                    TotalCount = 0
                };
            
            // 2) Load the content
            var contents = await _unitOfWork.ContentRepository
                .FindAsync(c => contentIds.Contains(c.Id), cancellationToken, c=>c.Episodes);
            // apply pagination 

            contents = contents
                .Skip((request.PageCount - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var dtos = new List<ContentDto>();

            foreach (var c in contents)
            {
                var dto = _mapper.Map<ContentDto>(c);

                // Load Type
                var type = (await _unitOfWork.ContentTypeRepository.FindAsync(
                    t => t.Id == c.ContentTypeId,
                    cancellationToken)).FirstOrDefault();

                dto.TypeEn = type?.NameEn ?? "";
                dto.TypeAr = type?.NameAr ?? "";

                //Load Categories
                var catIds = (await _unitOfWork.ContentCategoryRepository
    .FindAsync(cc => cc.ContentId == c.Id, cancellationToken))
    .Select(cc => cc.CategoryId)
    .ToList();

                var categoriesForThisContent = (await _unitOfWork.CategoryRepository
                    .FindAsync(cat => catIds.Contains(cat.Id), cancellationToken))
                    .ToList();

                dto.CategoriesEn = categoriesForThisContent.Select(cat => cat.NameEn).ToList();
                dto.CategoriesAr = categoriesForThisContent.Select(cat => cat.NameAr).ToList();
                // Episodes
                dto.Episodes = c.Episodes.Select(e => new EpisodeDto
                {
                    Id = e.Id,
                    TitleEn = e.TitleEn,
                    TitleAr = e.TitleAr,
                    EpisodeNumber = e.EpisodeNumber,
                    VideoUrl = e.VideoUrl
                }).ToList();

                dtos.Add(dto);
            }

            return new PagedContentDto
            {
                Contents = dtos,
                TotalCount = contentIds.Count
            };
        }

    }
}