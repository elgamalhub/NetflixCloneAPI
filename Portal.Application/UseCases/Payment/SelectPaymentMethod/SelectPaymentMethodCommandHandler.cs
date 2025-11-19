using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.DTOs.Payment;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.SelectPaymentMethod;

public class SelectPaymentMethodCommandHandler
    : IRequestHandler<SelectPaymentMethodCommand, ApiResponse<SelectPaymentMethodResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<SelectPaymentMethodCommandHandler> _logger;

    public SelectPaymentMethodCommandHandler(
        IUnitOfWork unitOfWork,
        ILogger<SelectPaymentMethodCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<SelectPaymentMethodResponseDto>> Handle(
        SelectPaymentMethodCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Validate user
            var user = await _unitOfWork.UserRepository
                .GetByIdAsync(request.UserId, cancellationToken);

            if (user == null)
            {
                return ApiResponse<SelectPaymentMethodResponseDto>.Failure(
                    "USER_NOT_FOUND",
                    "User not found.");
            }

            // 2. Validate subscription plan
            var plan = await _unitOfWork.SubscriptionPlanRepository
                .GetByIdAsync(request.SubscriptionPlanId, cancellationToken);

            if (plan == null || !plan.IsActive)
            {
                return ApiResponse<SelectPaymentMethodResponseDto>.Failure(
                    "INVALID_PLAN",
                    "Selected subscription plan is not available.");
            }

            // 3. Validate payment type
            var paymentType = await _unitOfWork.PaymentTypeRepository
                .GetByIdAsync(request.PaymentTypeId, cancellationToken);

            if (paymentType == null || !paymentType.IsActive)
            {
                return ApiResponse<SelectPaymentMethodResponseDto>.Failure(
                    "INVALID_PAYMENT_TYPE",
                    "Selected payment type is not available.");
            }

            // 4. Validate payment type is Card or Wallet (not Cash for this flow)
            if (paymentType.Name != "Card" && paymentType.Name != "Wallet")
            {
                return ApiResponse<SelectPaymentMethodResponseDto>.Failure(
                    "INVALID_PAYMENT_METHOD",
                    "Please select Card or Wallet payment method.");
            }

            // 5. Return plan and payment type details
            var response = new SelectPaymentMethodResponseDto
            {
                SubscriptionPlanId = plan.Id,
                PlanName = plan.DisplayName,
                Amount = plan.MonthlyPrice,
                Currency = plan.Currency,
                PaymentTypeId = paymentType.Id,
                PaymentType = paymentType.Name,
                Message = paymentType.Name == "Card"
                    ? "Please provide your card details to complete the payment."
                    : "Please provide your wallet details to complete the payment.",
                NextStep = paymentType.Name == "Card" 
                    ? "provide_card_details" 
                    : "provide_wallet_details"
            };

            _logger.LogInformation(
                "User {UserId} selected {PaymentType} for plan {PlanName}",
                user.Id, paymentType.Name, plan.Name);

            return ApiResponse<SelectPaymentMethodResponseDto>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error selecting payment method for user {UserId}", request.UserId);
            return ApiResponse<SelectPaymentMethodResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while processing your request.");
        }
    }
}
