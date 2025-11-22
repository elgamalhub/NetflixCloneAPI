using MediatR;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using Portal.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.Profile.LogProfileActivity;

public class LogProfileActivityCommandHandler : IRequestHandler<LogProfileActivityCommand, ApiResponse<object>>
{
 private readonly IUnitOfWork _unitOfWork;
 public LogProfileActivityCommandHandler(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }
 public async Task<ApiResponse<object>> Handle(LogProfileActivityCommand request, CancellationToken cancellationToken)
 {
 var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId, cancellationToken);
 if (profile == null || profile.UserId != request.UserId)
 return ApiResponse<object>.Failure("PROFILE_NOT_FOUND", "Profile not found or not owned by user.");
 var activity = new ProfileActivity
 {
 Id = Guid.NewGuid(),
 ProfileId = request.ProfileId,
 ContentId = request.ContentId,
 ViewDate = DateTime.UtcNow
 };
 await _unitOfWork.ProfileActivityRepository.AddAsync(activity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return ApiResponse<object>.Success(new { Message = "Activity logged." });
 }
}
