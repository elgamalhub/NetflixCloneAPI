public class PaymentHistorySimpleDto
{
 public DateTime Date { get; set; }
 public string Description { get; set; } = string.Empty;
 public string PaymentMethod { get; set; } = string.Empty;
 public decimal TotalPaid { get; set; }
}
