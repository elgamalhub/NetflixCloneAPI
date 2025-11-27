using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.AdminDTO
{
    public class UserCardPaymentsWithTypeDTO
    {
        public Guid CardId { get; set; }
        public string CardHolderName { get; set; } = "";
        public string Last4Digits { get; set; } = "";
        public string Brand { get; set; } = "";
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }
        public int PaymentCount { get; set; }
        public decimal TotalPaid { get; set; }
        public DateTime? LastPaymentAt { get; set; }

        // Payment type info
        public string? PaymentTypeName { get; set; } // "Cash", "Card"
        public string? PaymentTypeDisplayEn { get; set; }
        public string? PaymentTypeDisplayAr { get; set; }
    }

}
