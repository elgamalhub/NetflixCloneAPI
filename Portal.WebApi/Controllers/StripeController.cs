using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.DTOs.Payment;
using Portal.Application.Interfaces;
using Portal.API.Extensions;

namespace Portal.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StripeController : ControllerBase
{
    private readonly IStripeService _stripeService;
    private readonly ILogger<StripeController> _logger;

    public StripeController(
        IStripeService stripeService,
        ILogger<StripeController> logger)
    {
        _stripeService = stripeService;
        _logger = logger;
    }

    /// <summary>
    /// Create Stripe payment link for subscription
    /// </summary>
    [HttpPost("create-payment-link")]
    public async Task<IActionResult> CreateStripePaymentLink(
        [FromBody] StripePaymentLinkRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var userId = User.GetUserId();
            if (!userId.HasValue || userId == Guid.Empty)
            {
                return Unauthorized(new { error = new { code = "UNAUTHORIZED", message = "User not authenticated" } });
            }

            _logger.LogInformation("Creating Stripe payment link for user {UserId}, plan {PlanId}", 
                userId, request.SubscriptionPlanId);

            var result = await _stripeService.CreateCheckoutSessionAsync(
                request.SubscriptionPlanId,
                request.OfferCode,
                request.SuccessUrl,
                request.CancelUrl,
                userId.Value,
                cancellationToken);

            var response = new StripePaymentLinkResponse
            {
                PaymentLinkUrl = result.CheckoutUrl,
                Amount = result.Amount,
                Currency = result.Currency
            };

            return Ok(new { value = response, isSuccess = true });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid request for Stripe payment link");
            return BadRequest(new { error = new { code = "INVALID_REQUEST", message = ex.Message } });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating Stripe payment link");
            return StatusCode(500, new { error = new { code = "SERVER_ERROR", message = "An error occurred while creating payment link" } });
        }
    }

    /// <summary>
    /// Handle successful checkout from Stripe
    /// </summary>
    [HttpGet("checkout-success")]
    public async Task<IActionResult> HandleCheckoutSuccess(
        [FromQuery(Name = "session_id")] string sessionId,
        CancellationToken cancellationToken)
    {
        try
        {
            var userId = User.GetUserId();
            if (!userId.HasValue || userId == Guid.Empty)
            {
                return Unauthorized(new { error = new { code = "UNAUTHORIZED", message = "User not authenticated" } });
            }

            if (string.IsNullOrEmpty(sessionId))
            {
                return BadRequest(new { error = new { code = "INVALID_REQUEST", message = "Session ID is required" } });
            }

            _logger.LogInformation("Processing checkout success for user {UserId}, session {SessionId}", 
                userId, sessionId);

            var result = await _stripeService.HandleCheckoutSuccessAsync(
                sessionId,
                userId.Value,
                cancellationToken);

            if (!result.IsSuccess)
            {
                return BadRequest(new 
                { 
                    error = new 
                    { 
                        code = "PAYMENT_FAILED", 
                        message = result.Message 
                    } 
                });
            }

            var response = new StripeCheckoutSuccessResponse
            {
                IsSuccess = true,
                Message = result.Message,
                SubscriptionId = result.SubscriptionId,
                TransactionId = result.TransactionId
            };

            return Ok(new { value = response, isSuccess = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling checkout success");
            return StatusCode(500, new 
            { 
                error = new 
                { 
                    code = "SERVER_ERROR", 
                    message = "An error occurred while processing your payment" 
                } 
            });
        }
    }

    /// <summary>
    /// Webhook endpoint for Stripe events
    /// </summary>
    [HttpPost("webhook")]
    [AllowAnonymous]
    public async Task<IActionResult> StripeWebhook()
    {
        try
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var stripeSignature = Request.Headers["Stripe-Signature"];

            if (string.IsNullOrEmpty(stripeSignature))
            {
                _logger.LogWarning("Missing Stripe signature in webhook request");
                return BadRequest();
            }

            var isValid = await _stripeService.VerifyWebhookSignatureAsync(json, stripeSignature!);
            if (!isValid)
            {
                _logger.LogWarning("Invalid Stripe webhook signature");
                return BadRequest();
            }

            // TODO: Handle specific webhook events (payment_intent.succeeded, etc.)
            _logger.LogInformation("Received valid Stripe webhook event");

            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing Stripe webhook");
            return StatusCode(500);
        }
    }
}
