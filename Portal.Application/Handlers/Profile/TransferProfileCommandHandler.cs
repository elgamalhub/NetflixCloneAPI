using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.Commands.Profile.TransferProfile;
using Portal.Application.DTOs.Profile;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.Profile.TransferProfile;

public class TransferProfileCommandHandler : IRequestHandler<TransferProfileCommand, ApiResponse<TransferProfileResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TransferProfileCommandHandler(
       IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper; ;
    }

    public async Task<ApiResponse<TransferProfileResponse>> Handle(TransferProfileCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return ApiResponse<TransferProfileResponse>.Failure("INVALID_INPUT", "Destination email is required.");

        if (request.ProfileId == Guid.Empty)
            return ApiResponse<TransferProfileResponse>.Failure("INVALID_INPUT", "ProfileId is required.");

        try
        {
            // 1️⃣ Get destination account using IRepository<Account>
            var destAccount = await _unitOfWork.AccountRepository.FirstOrDefaultAsync(
                a => a.Email == request.Email.Trim(),
                cancellationToken
            );

            if (destAccount == null)
            {
                return ApiResponse<TransferProfileResponse>.Failure("ACCOUNT_NOT_FOUND", "Destination account not found.");
            }

            // 2️⃣ Load profile
            var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId, cancellationToken);

            if (profile == null)
            {
                return ApiResponse<TransferProfileResponse>.Failure("PROFILE_NOT_FOUND", "Profile not found.");
            }

            // 3️⃣ Check if already owned by target account
            if (profile.UserId == destAccount.Id)
            {
                return ApiResponse<TransferProfileResponse>.Failure("PROFILE_ALREADY_OWNED",
                    "Profile already belongs to the destination account.");
            }

            // 4️⃣ Transfer ownership (Domain rule)
            profile.TransferTo(destAccount.Id);

            // 5️⃣ Save changes
            await _unitOfWork.ProfileRepository.UpdateAsync(profile, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new TransferProfileResponse
            {
                ProfileId = profile.Id,
                NewOwnerId = destAccount.Id,
                NewOwnerEmail = destAccount.Email
            };

            return ApiResponse<TransferProfileResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return ApiResponse<TransferProfileResponse>.Failure("SERVER_ERROR",
                "An error occurred while transferring the profile.");
        }
    }

}