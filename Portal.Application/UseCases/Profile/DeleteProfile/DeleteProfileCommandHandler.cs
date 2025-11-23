using MediatR;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.DeleteProfile;

public class DeleteProfileCommandHandler : IRequestHandler<DeleteProfileCommand, ApiResponse<object>>
{
 private readonly IUnitOfWork _unitOfWork;
 public DeleteProfileCommandHandler(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }
 public async Task<ApiResponse<object>> Handle(DeleteProfileCommand request, CancellationToken cancellationToken)
 {
 var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId, cancellationToken);
 if (profile == null || profile.UserId != request.UserId)
 return ApiResponse<object>.Failure("PROFILE_NOT_FOUND", "Profile not found or not owned by user.");
 if (profile.IsPrimary)
 return ApiResponse<object>.Failure("PRIMARY_PROFILE_DELETE_FORBIDDEN", "Primary profile cannot be deleted.");
 await _unitOfWork.ProfileRepository.DeleteAsync(profile, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return ApiResponse<object>.Success(new { Message = "Profile deleted successfully." });
 }
}
