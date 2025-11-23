using MediatR;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using Portal.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.SubtitleAppearance.UpdateSubtitleAppearance;

public class UpdateSubtitleAppearanceCommandHandler : IRequestHandler<UpdateSubtitleAppearanceCommand, ApiResponse<object>>
{
 private readonly IUnitOfWork _unitOfWork;
 public UpdateSubtitleAppearanceCommandHandler(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }
 public async Task<ApiResponse<object>> Handle(UpdateSubtitleAppearanceCommand request, CancellationToken cancellationToken)
 {
 var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId, cancellationToken);
 if (profile == null || profile.UserId != request.UserId)
 return ApiResponse<object>.Failure("PROFILE_NOT_FOUND", "Profile not found or not owned by user.");
 var appearance = (await _unitOfWork.SubtitleAppearanceRepository.FindAsync(a => a.ProfileId == request.ProfileId, cancellationToken)).FirstOrDefault();
 if (appearance == null)
 {
 appearance = new Portal.Domain.Entities.SubtitleAppearance
 {
 Id = Guid.NewGuid(),
 ProfileId = request.ProfileId,
 FontId = request.FontId,
 TextSizeId = request.TextSizeId,
 ShadowId = request.ShadowId,
 BackgroundId = request.BackgroundId,
 WindowId = request.WindowId
 };
 await _unitOfWork.SubtitleAppearanceRepository.AddAsync(appearance, cancellationToken);
 }
 else
 {
 appearance.FontId = request.FontId;
 appearance.TextSizeId = request.TextSizeId;
 appearance.ShadowId = request.ShadowId;
 appearance.BackgroundId = request.BackgroundId;
 appearance.WindowId = request.WindowId;
 await _unitOfWork.SubtitleAppearanceRepository.UpdateAsync(appearance, cancellationToken);
 }
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return ApiResponse<object>.Success(new { Message = "Subtitle appearance updated." });
 }
}
