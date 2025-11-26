using Portal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.AdminDTO
{
    public class PAymentDTo
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public Guid PaymentTypeId { get; set; }
        public PaymentType PaymentType { get; set; } = null!;

        // Link to user card if payment type is Card
        public Guid? UserCardId { get; set; }
        public UserCard? UserCard { get; set; }

        public decimal TotalPrice { get; set; }
        public string Currency { get; set; } = "EGP";

        // Optional: link to subscription or offer
        public Guid? SubscriptionPlanId { get; set; }
        public SubscriptionPlan? SubscriptionPlan { get; set; }

        public Guid? OfferId { get; set; } // For promotional offers/discounts

        // Payment status and metadata
        public string Status { get; set; } = "Pending"; // Pending, Completed, Failed, Cancelled
        public string? TransactionId { get; set; } // External payment gateway transaction ID
        public string? PaymentMethod { get; set; } // Cash, Visa, MasterCard, etc.
        public string? PaymentGateway { get; set; } // Stripe, PayPal, Fawry, etc.

        // Timestamps
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? CancelledAt { get; set; }


    }
}
