using MediatR;
using Portal.Application.Queries.ContentReactionsQueryies;
using Portal.Domain.Interfaces;

namespace Portal.Application.Handlers.UserReactionHandlers
{
    public class GetUserReactionQueryHandler : IRequestHandler<GetUserReactionQuery, UserReactionDto?>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetUserReactionQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UserReactionDto?> Handle(GetUserReactionQuery request, CancellationToken cancellationToken)
        {
            var reactions = await _unitOfWork.ContentUserReactionRepository.FindAsync(
                r => r.ContentId == request.ContentId && r.ProfileId == request.ProfileId,
                cancellationToken
            );

            var reaction = reactions.FirstOrDefault();

            if (reaction == null)
            {
                return null;
            }

            var emotion = await _unitOfWork.EmotionRepository.GetByIdAsync(reaction.EmotionId, cancellationToken);

            if (emotion == null)
            {
                return null;
            }

            return new UserReactionDto
            {
                ReactionId = reaction.Id,
                EmotionId = emotion.Id,
                EmotionNameEn = emotion.NameEn,
                EmotionNameAr = emotion.NameAr,
                Icon = emotion.Icon,
                ReactedAt = reaction.ReactedAt
            };
        }
    }
}
