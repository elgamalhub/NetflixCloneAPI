using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.AdminDTO
{
    public class UserPaymentsReportDTO
    {
        public Guid UserId { get; set; }
        public string Email { get; set; } = "";
        public string? PhoneNumber { get; set; }
        public int PaymentCount { get; set; }
        public decimal TotalPaid { get; set; }
        public DateTime? LastPaymentAt { get; set; }
    }

}
