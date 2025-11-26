using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.Content
{
    public class CreateContentCommand : IRequest<Guid>
    {
        public string TitleEn { get; set; } = null!;
        public string TitleAr { get; set; } = null!;
        public string DescriptionEn { get; set; } = null!;
        public string DescriptionAr { get; set; } = null!;

        public Guid ContentTypeId { get; set; }

        public string ThumbnailUrl { get; set; } = null!;
        public string BannerUrl { get; set; } = null!;

        public DateTime ReleaseDate { get; set; }
        public int AgeRating { get; set; }

        public List<Guid> CategoryIds { get; set; } = new();

        // Movie fields (optional)
        public int? Duration { get; set; }
        public string? VideoUrl { get; set; }

        public class CreateContentLanguageDto
        {
            public Guid LanguageId { get; set; } // من جدول Lookups
            public string Type { get; set; } = null!; // Original / Dubbed / Subtitled
        }
        public List<CreateContentLanguageDto> Languages { get; set; } = new();

    }
}
