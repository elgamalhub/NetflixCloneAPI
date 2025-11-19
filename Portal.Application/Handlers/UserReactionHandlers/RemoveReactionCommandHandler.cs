using MediatR;
using Portal.Application.Commands.UserReactionCommands;
using Portal.Domain.Interfaces;

namespace Portal.Application.Handlers.UserReactionHandlers
{
    public class RemoveReactionCommandHandler : IRequestHandler<RemoveReactionCommand, RemoveReactionResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RemoveReactionCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<RemoveReactionResult> Handle(RemoveReactionCommand request, CancellationToken cancellationToken)
        {
            var reactions = await _unitOfWork.ContentUserReactionRepository.FindAsync(
                r => r.ContentId == request.ContentId && r.ProfileId == request.ProfileId,
                cancellationToken
            );

            var reaction = reactions.FirstOrDefault();

            if (reaction == null)
            {
                return new RemoveReactionResult(false, "Reaction not found");
            }

            await _unitOfWork.ContentUserReactionRepository.DeleteAsync(reaction.Id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new RemoveReactionResult(true, "Reaction removed successfully");
        }
    }
}
