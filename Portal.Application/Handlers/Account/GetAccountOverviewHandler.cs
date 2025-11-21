using AutoMapper;
using MediatR;
using Portal.Application.DTOs.Account;
using Portal.Application.Queries.Account;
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
            // 1️⃣ Fetch the latest completed payment for this user
            var payment = await _unitOfWork.PaymentRepository
                .GetLatestCompletedPaymentAsync(request.UserId, cancellationToken);

            if (payment == null)
                throw new Exception("No completed payments found for this user.");

            // 2️⃣ Determine wallet/card info
            //string? walletNumber = null;
            //string? cardNumber = null;

            //if (payment.PaymentType.Name.ToLower() == "card")
            //    cardNumber = payment.UserCard?.Last4Digits;
            //else if (payment.PaymentType.Name.ToLower() == "wallet")
            //    walletNumber = payment.MetaData; // adjust if your wallet number is stored elsewhere

            // 3️⃣ Map to DTO
            var dto = new AccountOverviewResponseDto
            {
                SubscriptionPlan = payment.SubscriptionPlan?.Name ?? "Unknown",
                PaymentDate = payment.CompletedAt!.Value,
                NextPaymentDate = payment.CompletedAt.Value.AddMonths(1),
                PaymentType = payment.PaymentType.DisplayNameEn,
                PaymentMethod = payment.PaymentMethod,
            };

            return ApiResponse<AccountOverviewResponseDto>.Success(dto);
        }
    }
}
