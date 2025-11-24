using AutoMapper;
using MediatR;
using Portal.Application.DTOs.Account;
using Portal.Application.Queries.Account;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.Handlers.Account
{
    public class GetAccountOverviewHandler : IRequestHandler<GetAccountOverviewQuery, ApiResponse<AccountOverviewResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAccountOverviewHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ApiResponse<AccountOverviewResponseDto>> Handle(GetAccountOverviewQuery request, CancellationToken cancellationToken)
        {
            // 1️⃣ Fetch the user
            var user = await _unitOfWork.UserRepository.GetByIdAsync(request.UserId, cancellationToken);
            if (user == null)
                throw new Exception("User not found.");

            // 2️⃣ Get the current plan from user's CurrentSubscriptionPlanId
            SubscriptionPlan? currentPlan = null;
            if (user.CurrentSubscriptionPlanId != null)
            {
                currentPlan = await _unitOfWork.SubscriptionPlanRepository.GetByIdAsync(user.CurrentSubscriptionPlanId.Value, cancellationToken);
            }

            // 3️⃣ Map to DTO
            var dto = new AccountOverviewResponseDto
            {
                SubscriptionPlan = currentPlan?.Name ?? "Unknown",
                PaymentDate = DateTime.UtcNow, // You can adjust this if you want to show last payment or subscription start
                NextPaymentDate = DateTime.UtcNow.AddMonths(1), // Adjust as needed
                PaymentType = "Subscription",
                PaymentMethod = null // Not relevant for subscription overview
            };

            return ApiResponse<AccountOverviewResponseDto>.Success(dto);
        }
    }
}
