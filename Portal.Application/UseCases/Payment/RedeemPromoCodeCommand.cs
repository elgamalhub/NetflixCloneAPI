using MediatR;
using Portal.Shared.DTOs;

public class RedeemPromoCodeCommand : IRequest<ApiResponse<object>>
{
 public Guid UserId { get; set; }
 public string PromoCode { get; set; } = string.Empty;
}
