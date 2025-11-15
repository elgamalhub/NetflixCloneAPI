using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Entities
{
    public class Episode
    {
        public Guid Id { get; private set; }
        public Guid ContentId { get; private set; } // FK to Series Content

        public int Season { get; private set; }
        public int EpisodeNumber { get; private set; }

        // Titles (Arabic + English)
        public string TitleEn { get; private set; }
        public string TitleAr { get; private set; }

        public int Duration { get; private set; } // in minutes
        public string VideoUrl { get; private set; }

        public DateTime ReleaseDate { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private Episode() { }

        public Episode(Guid contentId, int season, int episodeNumber,
                       string titleEn, string titleAr, int duration, string videoUrl, DateTime releaseDate)
        {
            Id = Guid.NewGuid();
            ContentId = contentId;
            Season = season;
            EpisodeNumber = episodeNumber;
            TitleEn = titleEn;
            TitleAr = titleAr;
            Duration = duration;
            VideoUrl = videoUrl;
            ReleaseDate = releaseDate;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
