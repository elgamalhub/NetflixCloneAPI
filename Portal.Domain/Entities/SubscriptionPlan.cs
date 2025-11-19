using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Entities
{
    public class SubscriptionPlan
    {
        public Guid Id { get; set; }
        
        // Link to PlanType (Basic, Standard, Premium)
        public Guid PlanTypeId { get; set; }
        public PlanType PlanType { get; set; } = null!;
     
        public string Name { get; set; } = string.Empty; // Basic, Standard, Premium
        public string DisplayName { get; set; } = string.Empty;
        
        // Multilingual descriptions
        public string DescriptionEn { get; set; } = string.Empty;
        public string DescriptionAr { get; set; } = string.Empty;

        public decimal MonthlyPrice { get; set; }
        public string Currency { get; set; } = "EGP";

        // Features
        public string Resolution { get; set; } = string.Empty; // 720p, 1080p, 4K
        public string VideoQuality { get; set; } = string.Empty; // Good, Great, Best
        public bool HasHDR { get; set; }
        public bool HasSpatialAudio { get; set; }
        public int MaxConcurrentStreams { get; set; }
        public int MaxDownloadDevices { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }

        // Navigation
        public ICollection<UserSubscription> UserSubscriptions { get; set; } = new List<UserSubscription>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
