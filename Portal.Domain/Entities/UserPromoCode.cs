using System;

namespace Portal.Domain.Entities;

public class UserPromoCode
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid PromoCodeId { get; set; }
    public DateTime RedeemedAt { get; set; }
    public PromoCode PromoCode { get; set; } = null!;
}
