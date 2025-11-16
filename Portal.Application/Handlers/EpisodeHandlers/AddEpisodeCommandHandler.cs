using MediatR;
using Portal.Application.Commands.EpisodeCommands;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.EpisodeHandlers
{
    public class AddEpisodeCommandHandler : IRequestHandler<AddEpisodeCommand, Guid>
    {
        private readonly IUnitOfWork _uow;

        public AddEpisodeCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Guid> Handle(AddEpisodeCommand request, CancellationToken cancellationToken)
        {
            var content = await _uow.ContentRepository.GetByIdAsync(request.ContentId);

            if (content == null)
                throw new Exception("Content not found");

            var episode = new Episode(
                Guid.NewGuid(),
                request.SeasonNumber,
                request.EpisodeNumber,
                request.TitleEn,
                request.TitleAr,
                request.Duration,
                request.VideoUrl,
                request.ReleaseDate
            );

            content.AddEpisode(episode);

            await _uow.SaveChangesAsync();

            return episode.Id;
        }
    }

}
