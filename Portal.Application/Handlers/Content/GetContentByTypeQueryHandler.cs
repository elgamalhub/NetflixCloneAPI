using AutoMapper;
using MediatR;
using Portal.Application.DTOs.Content;
using Portal.Application.Queries.Content;
using Portal.Domain.Interfaces;

namespace Portal.Application.Handlers.Content
{
    public class GetContentByTypeQueryHandler : IRequestHandler<GetContentByTypeQuery, IEnumerable<ContentReadDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetContentByTypeQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ContentReadDto>> Handle(GetContentByTypeQuery request, CancellationToken cancellationToken)
        {
            var contents = await _unitOfWork.ContentRepository.FindAsync(
                c => c.ContentTypeId == request.ContentTypeId,
                cancellationToken);

            var dtos = contents.Select(c =>
            {
                var dto = _mapper.Map<ContentReadDto>(c);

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

            return dtos;
        }
    }
}
