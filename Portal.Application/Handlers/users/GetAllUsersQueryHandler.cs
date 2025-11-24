using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Admin;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System.Linq.Expressions;

namespace Portal.Application.Queries.Admin;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, ApiResponse<PagedResultDto<UserListDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetAllUsersQueryHandler> _logger;

    public GetAllUsersQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllUsersQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<PagedResultDto<UserListDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        try
        {
            string? search = string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim();
            string? status = string.IsNullOrWhiteSpace(request.Status) ? null : request.Status.Trim().ToLowerInvariant();

            // Build predicate using captured variables - EF Core will translate
            Expression<Func<User, bool>>? predicate = u =>
                (search == null
                    || u.Email.Contains(search)
                    || (u.phoneNumber != null && u.phoneNumber.Contains(search))
                    || (u.CurrentSubscriptionPlan != null && u.CurrentSubscriptionPlan.Name.Contains(search))
                    || u.Profiles.Any(p => p.Name.Contains(search)));

            // Status filter
            if (status == "active")
            {
                predicate = u => (search == null
                    || u.Email.Contains(search)
                    || (u.phoneNumber != null && u.phoneNumber.Contains(search))
                    || (u.CurrentSubscriptionPlan != null && u.CurrentSubscriptionPlan.Name.Contains(search))
                    || u.Profiles.Any(p => p.Name.Contains(search)))
                    && u.IsActive;
            }
            else if (status == "suspended")
            {
                predicate = u => (search == null
                    || u.Email.Contains(search)
                    || (u.phoneNumber != null && u.phoneNumber.Contains(search))
                    || (u.CurrentSubscriptionPlan != null && u.CurrentSubscriptionPlan.Name.Contains(search))
                    || u.Profiles.Any(p => p.Name.Contains(search)))
                    && !u.IsActive;
            }

            // Includes: Role, CurrentSubscriptionPlan, Profiles
            var (items, total) = await _unitOfWork.UserRepository.GetPagedAsync(
                predicate,
                request.Page,
                request.Size,
                cancellationToken,
                u => u.Role,
                u => u.CurrentSubscriptionPlan,
                u => u.Profiles
            );

            var resultItems = new List<UserListDto>();
            foreach (var user in items)
            {
                // Last login (from refresh tokens if available)
                DateTime? lastLogin = null;
                var tokens = await _unitOfWork.RefreshTokenRepository.GetUserTokensAsync(user.Id, cancellationToken);
                if (tokens != null && tokens.Any())
                    lastLogin = tokens.Max(t => (DateTime?)t.CreatedAt);

                // Payment count (if available)
                int paymentCount = 0;
                var payments = await _unitOfWork.PaymentRepository.GetUserPaymentsAsync(user.Id, cancellationToken);
                if (payments != null)
                    paymentCount = payments.Count();

                resultItems.Add(new UserListDto
                {
                    Id = user.Id,
                    Name = string.IsNullOrWhiteSpace(user.Email) ? user.Id.ToString() : user.Email, // fallback - full name not available in entity
                    Email = user.Email,
                    PhoneNumber = user.phoneNumber ?? string.Empty,
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = lastLogin,
                    PaymentCount = paymentCount,
                    SubscriptionPlan = user.CurrentSubscriptionPlan == null ? null : new SubscriptionInfoDto
                    {
                        Id = user.CurrentSubscriptionPlan.Id,
                        Name = user.CurrentSubscriptionPlan.Name
                    },
                    Profiles = user.Profiles?.Select(p => new ProfileInfoDto { Id = p.Id, Name = p.Name }).ToList() ?? new List<ProfileInfoDto>()
                });
            }

            var paged = new PagedResultDto<UserListDto>
            {
                Items = resultItems,
                TotalCount = total,
                Page = request.Page,
                Size = request.Size
            };

            return ApiResponse<PagedResultDto<UserListDto>>.Success(paged);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching user list");
            return ApiResponse<PagedResultDto<UserListDto>>.Failure("SERVER_ERROR", "An error occurred while retrieving users.");
        }
    }
}