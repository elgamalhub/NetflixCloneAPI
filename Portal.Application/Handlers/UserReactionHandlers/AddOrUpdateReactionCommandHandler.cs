using MediatR;
using Portal.Application.Commands.UserReactionCommands;
using Portal.Domain.Interfaces;

namespace Portal.Application.Handlers.UserReactionHandlers
{
    public class AddOrUpdateReactionCommandHandler : IRequestHandler<AddOrUpdateReactionCommand, AddOrUpdateReactionResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddOrUpdateReactionCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AddOrUpdateReactionResult> Handle(AddOrUpdateReactionCommand request, CancellationToken cancellationToken)
        {
            // Check if user already reacted to this content
            var existingReactions = await _unitOfWork.ContentUserReactionRepository.FindAsync(
                r => r.ContentId == request.ContentId && r.ProfileId == request.ProfileId,
                cancellationToken
            );

            var existingReaction = existingReactions.FirstOrDefault();

            if (existingReaction != null)
            {
                // Update existing reaction
                existingReaction.UpdateReaction(request.EmotionId);
                await _unitOfWork.ContentUserReactionRepository.UpdateAsync(existingReaction, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return new AddOrUpdateReactionResult(existingReaction.Id, "Reaction updated successfully", false);
            }
            else
            {
                // Create new reaction
                var reactionId = Guid.NewGuid();
                var reaction = new Domain.Entities.ContentUserReaction(
                    reactionId,
                    request.ContentId,
                    request.ProfileId,
                    request.EmotionId
                );

                await _unitOfWork.ContentUserReactionRepository.AddAsync(reaction, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return new AddOrUpdateReactionResult(reactionId, "Reaction added successfully", true);
            }
        }
    }

}
