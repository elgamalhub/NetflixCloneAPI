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
        public string TitleEn { get; set; }
        public string TitleAr { get; set; }

        public string DescriptionEn { get; set; }
        public string DescriptionAr { get; set; }

        public string ThumbnailUrl { get; set; }
        public string BannerUrl { get; set; }

        public Guid ContentTypeId { get; set; }

        public List<Guid> CategoryIds { get; set; } = new();
    }
}
