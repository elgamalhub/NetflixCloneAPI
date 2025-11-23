using System;

namespace Portal.Domain.Entities;

public class PromoCode
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public DateTime ExpirationDate { get; set; }
    public ICollection<UserPromoCode> UserPromoCodes { get; set; } = new List<UserPromoCode>();
}
