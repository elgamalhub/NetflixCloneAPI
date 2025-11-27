using MediatR;
using Portal.Application.Commands.Content;
using Portal.Application.Interfaces;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Portal.Application.Handlers.Content
{
    public class CreateContentCommandHandler : IRequestHandler<CreateContentCommand, Guid>
    {
        private readonly IUnitOfWork _uow;
        private readonly INotificationService _notificationService;
        private readonly ILogger<CreateContentCommandHandler> _logger;

        public CreateContentCommandHandler(
            IUnitOfWork uow,
            INotificationService notificationService,
            ILogger<CreateContentCommandHandler> logger)
        {
            _uow = uow;
            _notificationService = notificationService;
            _logger = logger;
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

            // Send notification to all subscribers about new content
            try
            {
                // Get content type name for better notification message
                var contentType = await _uow.ContentTypeRepository.GetByIdAsync(request.ContentTypeId, cancellationToken);
                var contentTypeName = contentType?.NameEn ?? "Content";

                var creationTime = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC");
                var notificationMessage = $"New {contentTypeName} added: '{request.TitleEn}' ('{request.TitleAr}'). Released on {request.ReleaseDate:yyyy-MM-dd}. Check it out now!";

                await _notificationService.SendToAllSubscribersAsync(notificationMessage, cancellationToken);
                _logger.LogInformation("Notification sent to subscribers for new content: {Title}", request.TitleEn);
            }
            catch (Exception ex)
            {
                // Log but don't fail the content creation if notification fails
                _logger.LogWarning(ex, "Failed to send subscriber notification for new content: {Title}", request.TitleEn);
            }

            return id;
        }
    }

}
