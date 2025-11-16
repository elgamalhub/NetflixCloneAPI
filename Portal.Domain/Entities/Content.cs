using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Entities
{
    public class Content
    {
        public Guid Id { get; private set; }

        // Titles and descriptions (Arabic + English)
        public string TitleEn { get; private set; }
        public string TitleAr { get; private set; }
        public string DescriptionEn { get; private set; }
        public string DescriptionAr { get; private set; }

        public Guid ContentTypeId { get; private set; } // FK to ContentType

        // Media
        public string ThumbnailUrl { get; private set; }
        public string BannerUrl { get; private set; }

        // Movie-specific
        public int? Duration { get; private set; }
        public string? VideoUrl { get; private set; }

        // General info
        public DateTime ReleaseDate { get; private set; }
        public int AgeRating { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        // Categories (M:N)
        private readonly List<Guid> _categoryIds = new();
        public IReadOnlyCollection<Guid> CategoryIds => _categoryIds.AsReadOnly();

        // Episodes (only for Series)
        private readonly List<Episode> _episodes = new();
        public IReadOnlyCollection<Episode> Episodes => _episodes.AsReadOnly();

        private Content() { } // EF Core

        public Content(Guid id, string titleEn, string titleAr, string descEn, string descAr, Guid contentTypeId,
                       string thumbnailUrl, string bannerUrl, DateTime releaseDate, int ageRating)
        {
            Id = id;
            TitleEn = titleEn;
            TitleAr = titleAr;
            DescriptionEn = descEn;
            DescriptionAr = descAr;
            ContentTypeId = contentTypeId;
            ThumbnailUrl = thumbnailUrl;
            BannerUrl = bannerUrl;
            ReleaseDate = releaseDate;
            AgeRating = ageRating;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        // Movie-specific
        public void SetMovieInfo(int duration, string videoUrl)
        {
            Duration = duration;
            VideoUrl = videoUrl;
        }

        // Series-specific
        public void AddEpisode(Episode episode)
        {
            _episodes.Add(episode);
        }

        // Categories
        public void AddCategory(Guid categoryId)
        {
            if (!_categoryIds.Contains(categoryId))
                _categoryIds.Add(categoryId);
        }

        public void RemoveCategory(Guid categoryId)
        {
            _categoryIds.Remove(categoryId);
        }
    }


}
