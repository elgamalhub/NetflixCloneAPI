namespace Portal.Application.Interfaces;

public interface IStripeService
{
    Task<(string CheckoutUrl, decimal Amount, string Currency)> CreateCheckoutSessionAsync(
        Guid subscriptionPlanId,
        string? offerCode,
        string successUrl,
        string cancelUrl,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<(bool IsSuccess, string Message, Guid? SubscriptionId, string? TransactionId)> HandleCheckoutSuccessAsync(
        string sessionId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<bool> VerifyWebhookSignatureAsync(string payload, string signature);
}
