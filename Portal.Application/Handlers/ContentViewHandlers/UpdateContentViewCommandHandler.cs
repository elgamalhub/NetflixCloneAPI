using MediatR;
using Portal.Application.Commands.ContentViewCommands;
using Portal.Domain.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.ContentViewHandlers
{
    public class UpdateContentViewCommandHandler : IRequestHandler<UpdateContentViewCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public UpdateContentViewCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(UpdateContentViewCommand request, CancellationToken cancellationToken)
        {
            // Get existing content view
            var contentView = await _uow.ContentViewRepository.GetByIdAsync(request.Id);

            if (contentView == null)
                throw new ArgumentException("Content view not found", nameof(request.Id));

            // Validate watch duration
            if (request.WatchDuration < 0)
                throw new ArgumentException("Watch duration cannot be negative", nameof(request.WatchDuration));

            // Update the content view
            contentView.Update(request.WatchDuration, request.IsCompleted);

            // Save changes
            await _uow.SaveChangesAsync();

            return true;
        }
    }
}