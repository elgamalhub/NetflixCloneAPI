using MediatR;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using Portal.Application.DTOs.Profile;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace Portal.Application.UseCases.Profile.GetProfileActivity;

public class GetProfileActivityQueryHandler : IRequestHandler<GetProfileActivityQuery, ApiResponse<List<ProfileActivityDto>>>
{
 private readonly IUnitOfWork _unitOfWork;
 public GetProfileActivityQueryHandler(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }
 public async Task<ApiResponse<List<ProfileActivityDto>>> Handle(GetProfileActivityQuery request, CancellationToken cancellationToken)
 {
 var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId, cancellationToken);
 if (profile == null || profile.UserId != request.UserId)
 return ApiResponse<List<ProfileActivityDto>>.Failure("PROFILE_NOT_FOUND", "Profile not found or not owned by user.");
 var activities = await _unitOfWork.ProfileActivityRepository.FindAsync(a => a.ProfileId == request.ProfileId, cancellationToken);
 var result = new List<ProfileActivityDto>();
 foreach (var activity in activities.OrderByDescending(a => a.ViewDate))
 {
 var content = await _unitOfWork.ContentRepository.GetByIdAsync(activity.ContentId, cancellationToken);
 result.Add(new ProfileActivityDto
 {
 ContentName = content?.TitleEn ?? "Unknown",
 ViewDate = activity.ViewDate
 });
 }
 return ApiResponse<List<ProfileActivityDto>>.Success(result);
 }
}
