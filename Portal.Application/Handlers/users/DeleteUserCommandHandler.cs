using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.Commands.Admin;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, ApiResponse<object>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeleteUserCommandHandler> _logger;

    public DeleteUserCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteUserCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<object>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(request.Id, cancellationToken);
            if (user == null)
                return ApiResponse<object>.Failure("USER_NOT_FOUND", "User not found.");

            // Prevent deleting last admin
            if (user.Role != null && user.Role.Name == "Admin")
            {
                var admins = await _unitOfWork.UserRepository.FindAsync(u => u.Role.Name == "Admin", cancellationToken);
                if (admins.Count() <= 1)
                    return ApiResponse<object>.Failure("LAST_ADMIN_DELETE_FORBIDDEN", "Cannot delete the last admin user.");
            }
            var subscriptions = await _unitOfWork.UserSubscriptionRepository
    .FindAsync(s => s.UserId == user.Id, cancellationToken);

            if (subscriptions.Any())
            {
                await _unitOfWork.UserSubscriptionRepository.DeleteRangeAsync(subscriptions, cancellationToken);
            }
            var roles = await _unitOfWork.UserRoleRepository
    .FindAsync(r => r.UserId == user.Id, cancellationToken);

            if (roles.Any())
            {
                await _unitOfWork.UserRoleRepository.DeleteRangeAsync(roles, cancellationToken);
            }

            await _unitOfWork.UserRepository.DeleteAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User {UserId} deleted by admin", request.Id);

            return ApiResponse<object>.Success(new { Message = "User deleted successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user {UserId}", request.Id);
            return ApiResponse<object>.Failure("SERVER_ERROR", "An error occurred while deleting user.");
        }
    }
}