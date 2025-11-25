using MediatR;
using Portal.Application.DTOs.AdminDTO;
using Portal.Application.Queries.AdminQuries;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Portal.Application.Handlers.AdminHandlar
{
    public class DashbordQueryHandlarL : IRequestHandler<DashbordQueryRequst, ApiResponse<DashboredDTO>>
    {
        private readonly IUnitOfWork unitOfWork;

        public DashbordQueryHandlarL(IUnitOfWork _unitOfWork)
        {
            this.unitOfWork = _unitOfWork;
        }

        public async Task<ApiResponse<DashboredDTO>> Handle(DashbordQueryRequst request, CancellationToken cancellationToken)
        {
            var DashBoredDtoResponse = new DashboredDTO();
            
          
            var AllContentFromDB = await unitOfWork.ContentRepository.GetAllAsync(cancellationToken);
            var ContentViewFromDB = await unitOfWork.ContentViewRepository.GetAllAsync(cancellationToken);
            var AllReactionsFromDB = await unitOfWork.ContentUserReactionRepository.GetAllAsync(cancellationToken);
            var AllPaymentsFromDB = await unitOfWork.PaymentRepository.GetAllAsync(cancellationToken);
       
            var TotalUserFromDb = await unitOfWork.UserRepository.GetAllAsync(cancellationToken);
            if (TotalUserFromDb != null) DashBoredDtoResponse.TotalUsers = TotalUserFromDb.Count();
            
            var TotalProfilesFromDb = await unitOfWork.ProfileRepository.GetAllAsync(cancellationToken);
            if (TotalProfilesFromDb != null) DashBoredDtoResponse.TotalProfiles = TotalProfilesFromDb.Count();
            
            var TotalAdultsAndKidds = await unitOfWork.ProfileTypeRepository.GetAllAsync(cancellationToken);
            if (TotalAdultsAndKidds != null)
            {
                DashBoredDtoResponse.TotalAdults = TotalAdultsAndKidds.Where(e => e.Name.ToLower() == "adult").Count();
                DashBoredDtoResponse.TotalslKids = TotalAdultsAndKidds.Where(e => e.Name.ToLower() == "kid").Count();
            }

          
            if (ContentViewFromDB != null && AllContentFromDB != null)
            {
                var topTenContentStats = ContentViewFromDB
                    .GroupBy(view => view.ContentId)
                    .Select(group => new { ContentId = group.Key, TotalViews = group.Count() })
                    .OrderByDescending(stat => stat.TotalViews)
                    .Take(10)
                    .ToList();

                DashBoredDtoResponse.TotalTenContentViews = topTenContentStats.Sum(stat => stat.TotalViews);

                var top10ContentIds = topTenContentStats.Select(stat => stat.ContentId).ToList();
                
               
                DashBoredDtoResponse.TopTenContent = AllContentFromDB
                    .Where(c => top10ContentIds.Contains(c.Id))
                    .Select(c => new ContentSummaryDTO 
                    {
                        Id = c.Id,
                        TitleEn = c.TitleEn,
                        TitleAr = c.TitleAr,
                        ThumbnailUrl = c.ThumbnailUrl
                    })
                    .ToList();
            }

           
            if (AllReactionsFromDB != null && AllContentFromDB != null)
            {
                var top10ReactionStats = AllReactionsFromDB
                    .GroupBy(reaction => reaction.ContentId)
                    .Select(group => new { ContentId = group.Key, TotalReactions = group.Count() })
                    .OrderByDescending(stat => stat.TotalReactions)
                    .Take(10)
                    .ToList();

                DashBoredDtoResponse.TotalTencontentUserReactions = top10ReactionStats.Sum(stat => stat.TotalReactions);

                var top10ContentIds = top10ReactionStats.Select(stat => stat.ContentId).ToList();
                
                
                DashBoredDtoResponse.TopTenContentUserReactions = AllContentFromDB 
                    .Where(c => top10ContentIds.Contains(c.Id))
                    .Select(c => new ContentSummaryDTO 
                    {
                        Id = c.Id,
                        TitleEn = c.TitleEn,
                        TitleAr = c.TitleAr,
                        ThumbnailUrl = c.ThumbnailUrl
                    })
                    .ToList();
            }

           
            if (AllPaymentsFromDB != null)
            {
                var last10Payments = AllPaymentsFromDB
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(10)
                    .ToList();

                DashBoredDtoResponse.LastTenpayments = last10Payments
                    .Select(p => new LastpaymentsDto
                    {
                        Id = p.Id,
                        UserId = p.UserId,
                        TotalPrice = p.TotalPrice,
                        Currency = p.Currency,
                        Status = p.Status,
                        CreatedAt = p.CreatedAt
                    })
                    .ToList();
            }

            return ApiResponse<DashboredDTO>.Success(DashBoredDtoResponse);
        }
    }
}