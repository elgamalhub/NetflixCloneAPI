using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.Auth.Activation.ChoosePlan
{
    public class ChoosePlanResponseDto
    {
        public string Message { get; set; } = string.Empty;
        public string PlanName { get; set; } = string.Empty;
        public bool AccountActivated { get; set; }
        public bool RequiresPayment { get; set; } // NEW: Indicates if payment is needed
        public decimal Amount { get; set; } // NEW: Amount to pay
        public string Currency { get; set; } = "EGP"; // NEW: Currency
    }
}
