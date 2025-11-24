using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Admin;
using Portal.Application.Interfaces;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.Commands.Admin;

public class CreateAdminUserCommandHandler : IRequestHandler<CreateAdminUserCommand, ApiResponse<AdminUserCreateDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateAdminUserCommandHandler> _logger;
    private readonly IPasswordHasher _passwordHasher ;

    public CreateAdminUserCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateAdminUserCommandHandler> logger,
            IPasswordHasher passwordHasher)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _passwordHasher = passwordHasher;
    }

    public async Task<ApiResponse<AdminUserCreateDto>> Handle(CreateAdminUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Validate unique email
            var existing = (await _unitOfWork.UserRepository.FindAsync(u => u.Email == request.Email, cancellationToken)).FirstOrDefault();
            if (existing != null)
                return ApiResponse<AdminUserCreateDto>.Failure("EMAIL_ALREADY_EXISTS", "A user with this email already exists.");

            // Get Admin role
            var adminRole = await _unitOfWork.RoleRepository.GetByNameAsync("Admin", cancellationToken);
            if (adminRole == null)
                return ApiResponse<AdminUserCreateDto>.Failure("ROLE_NOT_FOUND", "Admin role not found. Seed roles must include 'Admin'.");

            // Create user and hash password
            var user = new User(request.Email, adminRole.Id);
            user.VerifyEmail(); 
            var passwordHash = _passwordHasher.HashPassword(request.Password);
            user.UpdatePasswordHash(passwordHash);
            if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
                user.UpdatePhoneNumber(request.PhoneNumber);

            await _unitOfWork.UserRepository.AddAsync(user, cancellationToken);

            // Add UserRole link (if repository exists)
            await _unitOfWork.UserRoleRepository.AddAsync(new UserRole { UserId = user.Id, RoleId = adminRole.Id });

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Admin user {Email} created (Id: {UserId})", user.Email, user.Id);

            return ApiResponse<AdminUserCreateDto>.Success(new AdminUserCreateDto
            {
                Id = user.Id,
                Email = user.Email,
                PhoneNumber = request.PhoneNumber
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating admin user");
            return ApiResponse<AdminUserCreateDto>.Failure("SERVER_ERROR", "An error occurred while creating admin user.");
        }
    }
}