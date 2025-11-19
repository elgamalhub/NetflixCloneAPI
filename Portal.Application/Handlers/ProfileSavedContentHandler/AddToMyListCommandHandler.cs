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
    public class AddToMyListCommandHandler : IRequestHandler<AddToMyListCommand, AddToMyListResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddToMyListCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AddToMyListResult> Handle(AddToMyListCommand request, CancellationToken cancellationToken)
        {
            // Check if already saved
            var existing = await _unitOfWork.ProfileSavedContentRepository.FindAsync(
                sc => sc.ProfileId == request.ProfileId && sc.ContentId == request.ContentId,
                cancellationToken
            );

            if (existing.Any())
            {
                throw new InvalidOperationException("Content is already in your list");
            }

            // Get current max order
            var allSaved = await _unitOfWork.ProfileSavedContentRepository.FindAsync(
                sc => sc.ProfileId == request.ProfileId,
                cancellationToken
            );

            var maxOrder = allSaved.Any() ? allSaved.Max(sc => sc.DisplayOrder) : 0;

            var savedContent = new Domain.Entities.ProfileSavedContent(
                request.ProfileId,
                request.ContentId,
                maxOrder + 1
            );

            await _unitOfWork.ProfileSavedContentRepository.AddAsync(savedContent, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new AddToMyListResult(savedContent.Id, "Added to My List");
        }
    }
}
