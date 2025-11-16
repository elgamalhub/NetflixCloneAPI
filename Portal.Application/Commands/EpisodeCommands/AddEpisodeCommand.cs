using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.EpisodeCommands
{
    public class AddEpisodeCommand : IRequest<Guid>
    {
        public Guid ContentId { get; set; }
        public int SeasonNumber { get; set; }
        public int EpisodeNumber { get; set; }
        public string TitleEn { get; set; } = null!;
        public string TitleAr { get; set; } = null!;
        public string VideoUrl { get; set; } = null!;
        public int Duration { get; set; }
        public DateTime ReleaseDate { get; set; }
    }

}
