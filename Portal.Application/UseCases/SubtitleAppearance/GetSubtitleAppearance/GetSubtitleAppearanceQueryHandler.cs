using MediatR;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using Portal.Application.DTOs.SubtitleAppearance;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.SubtitleAppearance.GetSubtitleAppearance;

public class GetSubtitleAppearanceQueryHandler : IRequestHandler<GetSubtitleAppearanceQuery, ApiResponse<SubtitleAppearanceDto>>
{
 private readonly IUnitOfWork _unitOfWork;
 public GetSubtitleAppearanceQueryHandler(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }
 public async Task<ApiResponse<SubtitleAppearanceDto>> Handle(GetSubtitleAppearanceQuery request, CancellationToken cancellationToken)
 {
 var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId, cancellationToken);
 if (profile == null || profile.UserId != request.UserId)
 return ApiResponse<SubtitleAppearanceDto>.Failure("PROFILE_NOT_FOUND", "Profile not found or not owned by user.");
 var appearance = (await _unitOfWork.SubtitleAppearanceRepository.FindAsync(a => a.ProfileId == request.ProfileId, cancellationToken)).FirstOrDefault();
 if (appearance == null)
 return ApiResponse<SubtitleAppearanceDto>.Failure("SUBTITLE_NOT_FOUND", "Subtitle appearance not found for profile.");
 var dto = new SubtitleAppearanceDto
 {
 FontId = appearance.FontId,
 TextSizeId = appearance.TextSizeId,
 ShadowId = appearance.ShadowId,
 BackgroundId = appearance.BackgroundId,
 WindowId = appearance.WindowId
 };
 return ApiResponse<SubtitleAppearanceDto>.Success(dto);
 }
}
