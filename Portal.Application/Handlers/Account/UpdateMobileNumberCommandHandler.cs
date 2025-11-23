using Portal.Domain.Entities;

using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Auth;
using Portal.Application.Interfaces;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Portal.Application.DTOs.Account;


public class UpdateMobileNumberCommandHandler : IRequestHandler<UpdateMobileNumberCommand, ApiResponse<UpdateMobileNumberResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateMobileNumberCommandHandler> _logger;

    // Mobile: accept E.164-ish format (optional leading +) and 7-15 digits
    private static readonly Regex MobileRegex = new(@"^\+?\d{7,15}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public UpdateMobileNumberCommandHandler(
        IUnitOfWork unitOfWork,
        ILogger<UpdateMobileNumberCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<UpdateMobileNumberResponseDto>> Handle(UpdateMobileNumberCommand request, CancellationToken cancellationToken)
    {
        var userId = request.userId;
        var mobile = (request.MobileNumber ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(mobile))
        {
            _logger.LogWarning("UpdateMobileNumberCommand: MobileNumber is empty");
            return ApiResponse<UpdateMobileNumberResponseDto>.Failure("INVALID_INPUT", "Mobile number is required.");
        }

        if (!MobileRegex.IsMatch(mobile))
        {
            _logger.LogWarning("UpdateMobileNumberCommand: invalid mobile format: {Mobile}", mobile);
            return ApiResponse<UpdateMobileNumberResponseDto>.Failure("INVALID_MOBILE_FORMAT", "Mobile number format is invalid.");
        }

        try
        {
            
            if (userId == null || userId == Guid.Empty)
            {
                _logger.LogWarning("UpdateMobileNumberCommand: unauthenticated user");
                return ApiResponse<UpdateMobileNumberResponseDto>.Failure("UNAUTHORIZED", "User is not authenticated.");
            }
            

            // Load user
            var user = await _unitOfWork.UserRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
            {
                _logger.LogWarning("UpdateMobileNumberCommand: account not found for UserId {UserId}", userId);
                return ApiResponse<UpdateMobileNumberResponseDto>.Failure("ACCOUNT_NOT_FOUND", "Account not found.");
            }

            // Check uniqueness: another user must not have this mobile
            var exists = await _unitOfWork.UserRepository.AnyAsync(
                u => (u.phoneNumber == mobile ) && u.Id != userId,
                cancellationToken);

            if (exists)
            {
                _logger.LogInformation("UpdateMobileNumberCommand: mobile already in use {Mobile}", mobile);
                return ApiResponse<UpdateMobileNumberResponseDto>.Failure("MOBILE_ALREADY_IN_USE", "Mobile number already in use.");
            }

            // Try to set property on domain user in a robust way (PhoneNumber or MobileNumber)
            try
            {
                user.UpdatePhoneNumber(mobile);
            }
            catch
            {

                _logger.LogError("UpdateMobileNumberCommand: unable to set mobile property on User entity type {Type}", user.GetType().FullName);
                return ApiResponse<UpdateMobileNumberResponseDto>.Failure("SERVER_ERROR", "Unable to update mobile number at this time.");

            }

           

            // Persist update
            await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Mobile number updated for UserId {UserId} to {Mobile}", userId, mobile);

            return ApiResponse<UpdateMobileNumberResponseDto>.Success(new UpdateMobileNumberResponseDto { Updated = true,Message="The mobile number has been updated" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating mobile number");
            return ApiResponse<UpdateMobileNumberResponseDto>.Failure("SERVER_ERROR", "An error occurred while updating the mobile number.");
        }
    }


  
}