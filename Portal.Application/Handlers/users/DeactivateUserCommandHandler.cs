using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.Commands.Admin;

public class DeactivateUserCommandHandler : IRequestHandler<DeactivateUserCommand, ApiResponse<object>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeactivateUserCommandHandler> _logger;

    public DeactivateUserCommandHandler(IUnitOfWork unitOfWork, ILogger<DeactivateUserCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<object>> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(request.Id, cancellationToken);
            if (user == null)
                return ApiResponse<object>.Failure("USER_NOT_FOUND", "User not found.");

            user.Deactivate();
            await _unitOfWork.UserRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User {UserId} deactivated", user.Id);

            return ApiResponse<object>.Success(new { Message = "User deactivated successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating user {UserId}", request.Id);
            return ApiResponse<object>.Failure("SERVER_ERROR", "An error occurred while deactivating user.");
        }
    }
}