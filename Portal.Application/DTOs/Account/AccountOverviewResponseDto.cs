using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.Account
{
    public class AccountOverviewResponseDto
    {
        public string SubscriptionPlan { get; set; } = null!;
        public DateTime PaymentDate { get; set; }
        public DateTime NextPaymentDate { get; set; }
        public string PaymentType { get; set; } = null!;
        public string? PaymentMethod { get; set; }
    }
}
