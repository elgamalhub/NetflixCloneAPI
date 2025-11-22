using MediatR;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using Portal.Domain.Entities;
using Portal.Application.DTOs.Profile;
using Portal.Application.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.Profile.TransferProfileToExistingAccount;

public class TransferProfileToExistingAccountCommandHandler : IRequestHandler<TransferProfileToExistingAccountCommand, ApiResponse<object>>
{
 private readonly IUnitOfWork _unitOfWork;
 private readonly IPasswordHasher _passwordHasher;
 public TransferProfileToExistingAccountCommandHandler(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
 {
 _unitOfWork = unitOfWork;
 _passwordHasher = passwordHasher;
 }
 public async Task<ApiResponse<object>> Handle(TransferProfileToExistingAccountCommand request, CancellationToken cancellationToken)
 {
 //1. Find target user by email
 var targetUser = await _unitOfWork.UserRepository.GetByEmailAsync(request.TargetEmail, cancellationToken);
 if (targetUser == null)
 return ApiResponse<object>.Failure("ACCOUNT_NOT_FOUND", "Target account not found.");

 // Prevent transfer to admin account
 if (targetUser.Role == null || string.Equals(targetUser.Role.Name, "Admin", StringComparison.OrdinalIgnoreCase))
 return ApiResponse<object>.Failure("ADMIN_PROFILE_FORBIDDEN", "Admin accounts cannot have profiles.");

 // Prevent transfer to same user
 if (targetUser.Id == request.SourceUserId)
 return ApiResponse<object>.Failure("CANNOT_TRANSFER_TO_SELF", "Cannot transfer profile to the same user.");

 //2. Check password
 if (string.IsNullOrEmpty(targetUser.PasswordHash) || !_passwordHasher.VerifyPassword(request.TargetPassword, targetUser.PasswordHash))
 return ApiResponse<object>.Failure("INVALID_PASSWORD", "Invalid password for target account.");

 //3. Check max profiles
 var targetProfiles = await _unitOfWork.ProfileRepository.FindAsync(p => p.UserId == targetUser.Id, cancellationToken);
 if (targetProfiles.Count() >=5)
 return ApiResponse<object>.Failure("MAX_PROFILES_EXCEEDED", "Target account already has maximum profiles.");

 //4. Get profile to transfer
 var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId, cancellationToken);
 if (profile == null || profile.UserId != request.SourceUserId)
 return ApiResponse<object>.Failure("PROFILE_NOT_FOUND", "Profile not found or not owned by source user.");

 //5. Check email uniqueness
 if (!string.IsNullOrWhiteSpace(profile.Email))
 {
 var existingEmailProfile = (await _unitOfWork.ProfileRepository.FindAsync(p => p.Email == profile.Email, cancellationToken)).FirstOrDefault();
 if (existingEmailProfile != null)
 return ApiResponse<object>.Failure("EMAIL_ALREADY_USED", "This email is already used by another profile.");
 }

 //6. Clone profile data for target user
 var newProfile = new Portal.Domain.Entities.Profile(
 userId: targetUser.Id,
 name: profile.Name,
 profileTypeId: profile.ProfileTypeId,
 avatarUrl: profile.AvatarUrl,
 isLocked: profile.IsLocked,
 email: profile.Email
 )
 {
 GameHandler = profile.GameHandler,
 DisplayLanguage = profile.DisplayLanguage,
 AudioLanguage = profile.AudioLanguage,
 IsPrimary = false // Never set transferred profile as primary
 };

 await _unitOfWork.ProfileRepository.AddAsync(newProfile, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);

 return ApiResponse<object>.Success(new { Message = "Profile transferred successfully.", ProfileId = newProfile.Id });
 }
}
