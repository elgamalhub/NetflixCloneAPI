using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.Auth.Subscriptions.GetAvailablePlans
{
    public class SubscriptionPlanDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal MonthlyPrice { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string Resolution { get; set; } = string.Empty;
        public string VideoQuality { get; set; } = string.Empty;
        public bool HasHDR { get; set; }
        public bool HasSpatialAudio { get; set; }
        public int MaxConcurrentStreams { get; set; }
        public int MaxDownloadDevices { get; set; }
        public bool IsPopular { get; set; } // For "Most Popular" badge
    }
}
