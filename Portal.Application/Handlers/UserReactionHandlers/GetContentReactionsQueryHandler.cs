using MediatR;
using Portal.Application.Queries.ContentReactionsQueryies;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.UserReactionHandlers
{
    public class GetContentReactionsQueryHandler : IRequestHandler<GetContentReactionsQuery, ContentReactionsDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetContentReactionsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ContentReactionsDto> Handle(GetContentReactionsQuery request, CancellationToken cancellationToken)
        {
            var reactions = await _unitOfWork.ContentUserReactionRepository.FindAsync(
                r => r.ContentId == request.ContentId,
                cancellationToken
            );

            var reactionsList = reactions.ToList();
            var totalReactions = reactionsList.Count;

            if (totalReactions == 0)
            {
                return new ContentReactionsDto
                {
                    ContentId = request.ContentId,
                    TotalReactions = 0,
                    ReactionCounts = new List<ReactionCountDto>()
                };
            }

            var emotions = await _unitOfWork.EmotionRepository.GetAllAsync(cancellationToken);
            var emotionDict = emotions.ToDictionary(e => e.Id, e => e);

            var reactionGroups = reactionsList
                .GroupBy(r => r.EmotionId)
                .Select(g => new ReactionCountDto
                {
                    EmotionId = g.Key,
                    EmotionNameEn = emotionDict.ContainsKey(g.Key) ? emotionDict[g.Key].NameEn : "",
                    EmotionNameAr = emotionDict.ContainsKey(g.Key) ? emotionDict[g.Key].NameAr : "",
                    Icon = emotionDict.ContainsKey(g.Key) ? emotionDict[g.Key].Icon : "",
                    Count = g.Count()
                })
                .OrderByDescending(r => r.Count)
                .ToList();

            return new ContentReactionsDto
            {
                ContentId = request.ContentId,
                TotalReactions = totalReactions,
                ReactionCounts = reactionGroups
            };
        }
    }
}
