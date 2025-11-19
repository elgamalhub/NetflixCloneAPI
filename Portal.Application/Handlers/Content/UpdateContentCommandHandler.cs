using MediatR;
using Portal.Application.Commands.Content;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System.Reflection;

namespace Portal.Application.Handlers.Content
{
    public class UpdateContentCommandHandler : IRequestHandler<UpdateContentCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public UpdateContentCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(UpdateContentCommand request, CancellationToken cancellationToken)
        {
            var content = await _uow.ContentRepository.GetByIdAsync(request.Id);

            if (content == null)
                return false;

            // Update fields
            typeof(Domain.Entities.Content).GetProperty("TitleEn")!.SetValue(content, request.TitleEn);
            typeof(Domain.Entities.Content).GetProperty("TitleAr")!.SetValue(content, request.TitleAr);
            typeof(Domain.Entities.Content).GetProperty("DescriptionEn")!.SetValue(content, request.DescriptionEn);
            typeof(Domain.Entities.Content).GetProperty("DescriptionAr")!.SetValue(content, request.DescriptionAr);
            typeof(Domain.Entities.Content).GetProperty("ThumbnailUrl")!.SetValue(content, request.ThumbnailUrl);
            typeof(Domain.Entities.Content).GetProperty("BannerUrl")!.SetValue(content, request.BannerUrl);
            typeof(Domain.Entities.Content).GetProperty("ReleaseDate")!.SetValue(content, request.ReleaseDate);
            typeof(Domain.Entities.Content).GetProperty("AgeRating")!.SetValue(content, request.AgeRating);
            typeof(Domain.Entities.Content).GetProperty("ContentTypeId")!.SetValue(content, request.ContentTypeId);
            typeof(Domain.Entities.Content).GetProperty("UpdatedAt")!.SetValue(content, DateTime.UtcNow);

            // Replace categories
            var field = typeof(Domain.Entities.Content).GetField("_categoryIds", BindingFlags.NonPublic | BindingFlags.Instance);
            field!.SetValue(content, new List<Guid>(request.CategoryIds));
            // delete existing ContentCategory entries
            var existingCategories = await _uow.ContentCategoryRepository
                .FindAsync(cc => cc.ContentId == content.Id);
            foreach (var cat in existingCategories)
            {
                await _uow.ContentCategoryRepository.DeleteAsync(cat);
            }
            // add new ContentCategory entries
            foreach (var catId in request.CategoryIds)
            {
                await _uow.ContentCategoryRepository.AddAsync(new ContentCategory
                (
                    Guid.NewGuid(),
                    content.Id,
                    catId
                ));
            }
            // Movie info
            if (request.Duration.HasValue && !string.IsNullOrEmpty(request.VideoUrl))
                content.SetMovieInfo(request.Duration.Value, request.VideoUrl);

            await _uow.ContentRepository.UpdateAsync(content);
            await _uow.SaveChangesAsync();

            return true;
        }
    }

}
