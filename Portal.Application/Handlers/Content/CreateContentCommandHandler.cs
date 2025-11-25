using MediatR;
using Portal.Application.Commands.Content;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;

namespace Portal.Application.Handlers.Content
{
    public class CreateContentCommandHandler : IRequestHandler<CreateContentCommand, Guid>
    {
        private readonly IUnitOfWork _uow;

        public CreateContentCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Guid> Handle(CreateContentCommand request, CancellationToken cancellationToken)
        {
            var id = Guid.NewGuid();

            var content = new Domain.Entities.Content(
                id,
                request.TitleEn,
                request.TitleAr,
                request.DescriptionEn,
                request.DescriptionAr,
                request.ContentTypeId,
                request.ThumbnailUrl,
                request.BannerUrl,
                request.ReleaseDate,
                request.AgeRating
            );

            // Categories
            foreach (var catId in request.CategoryIds)
            {
                content.AddCategory(catId);
            }

            if (request.Languages != null && request.Languages.Any())
            {
                foreach (var lang in request.Languages)
                {
                    var contentLang = new ContentLanguage(content.Id, lang.LanguageId, lang.Type);
                    await _uow.ContentLanguageRepository.AddAsync(contentLang);
                }
            }

            // Only Movie has SetMovieInfo
            if (request.Duration.HasValue && !string.IsNullOrEmpty(request.VideoUrl))
            {
                content.SetMovieInfo(request.Duration.Value, request.VideoUrl);
            }

            await _uow.ContentRepository.AddAsync(content);
            foreach (var categoryId in content.CategoryIds)
            {
                var contentCategory = new ContentCategory(Guid.NewGuid(), content.Id, categoryId);
                await _uow.ContentCategoryRepository.AddAsync(contentCategory);
            }

            await _uow.SaveChangesAsync();

            return id;
        }
    }

}
