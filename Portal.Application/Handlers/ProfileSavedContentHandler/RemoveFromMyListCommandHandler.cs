using MediatR;
using Portal.Application.Commands.ProfileSavedContentCommands;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.ProfileSavedContentHandler
{
    public class RemoveFromMyListCommandHandler : IRequestHandler<RemoveFromMyListCommand, RemoveFromMyListResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RemoveFromMyListCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<RemoveFromMyListResult> Handle(RemoveFromMyListCommand request, CancellationToken cancellationToken)
        {
            var saved = await _unitOfWork.ProfileSavedContentRepository.FindAsync(
                sc => sc.ProfileId == request.ProfileId && sc.ContentId == request.ContentId,
                cancellationToken
            );

            var savedContent = saved.FirstOrDefault();

            if (savedContent == null)
            {
                return new RemoveFromMyListResult(false, "Content not found in your list");
            }

            await _unitOfWork.ProfileSavedContentRepository.DeleteAsync(savedContent.Id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new RemoveFromMyListResult(true, "Removed from My List");
        }
    }
}
