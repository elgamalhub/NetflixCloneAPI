using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.Content
{
    public class UpdateContentCommand : IRequest<bool>
    {
        public Guid Id { get; set; }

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

        // Movie
        public int? Duration { get; set; }
        public string? VideoUrl { get; set; }
        public class UpdateContentLanguageDto
        {
            public Guid LanguageId { get; set; }
            public string Type { get; set; } = null!;
        }
        public List<UpdateContentLanguageDto> Languages { get; set; } = new();

    }
}
