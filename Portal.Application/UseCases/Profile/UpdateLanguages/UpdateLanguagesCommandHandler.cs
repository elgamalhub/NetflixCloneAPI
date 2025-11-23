using MediatR;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.UpdateLanguages;

public class UpdateLanguagesCommandHandler : IRequestHandler<UpdateLanguagesCommand, ApiResponse<object>>
{
 private readonly IUnitOfWork _unitOfWork;
 public UpdateLanguagesCommandHandler(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }
 public async Task<ApiResponse<object>> Handle(UpdateLanguagesCommand request, CancellationToken cancellationToken)
 {
 var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId, cancellationToken);
 if (profile == null || profile.UserId != request.UserId)
 return ApiResponse<object>.Failure("PROFILE_NOT_FOUND", "Profile not found or not owned by user.");
 profile.UpdateLanguages(request.DisplayLanguage, request.AudioLanguage);
 await _unitOfWork.ProfileRepository.UpdateAsync(profile, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return ApiResponse<object>.Success(new { Message = "Profile languages updated." });
 }
}
