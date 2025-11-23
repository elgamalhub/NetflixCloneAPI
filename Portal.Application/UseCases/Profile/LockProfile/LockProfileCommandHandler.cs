using MediatR;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.LockProfile;

public class LockProfileCommandHandler : IRequestHandler<LockProfileCommand, ApiResponse<object>>
{
 private readonly IUnitOfWork _unitOfWork;
 public LockProfileCommandHandler(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }
 public async Task<ApiResponse<object>> Handle(LockProfileCommand request, CancellationToken cancellationToken)
 {
 var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId, cancellationToken);
 if (profile == null || profile.UserId != request.UserId)
 return ApiResponse<object>.Failure("PROFILE_NOT_FOUND", "Profile not found or not owned by user.");
 if (request.IsLocked) profile.Lock(); else profile.Unlock();
 if (!string.IsNullOrWhiteSpace(request.PinCode))
 profile.PinCode = request.PinCode;
 await _unitOfWork.ProfileRepository.UpdateAsync(profile, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return ApiResponse<object>.Success(new { Message = "Profile lock status updated." });
 }
}
