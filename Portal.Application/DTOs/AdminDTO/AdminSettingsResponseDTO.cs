using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.AdminDTO
{
    public class AdminSettingsResponseDTO
    {

       // public Guid Id { get; private set; }

        // Language
        public Guid LangId { get; set; } 

        // Currency
        public Guid CurrId { get; set; }
        

        // Payment way
        public Guid PaymentwayId { get; set; }

        public string? PlatFormNAme { get; set; }

        [EmailAddress]
        public string SupporEmail { get; set; }

        // Videos URLs
        public string HomePageVedioUrl { get; set; }
        public string TVShowUrl { get; set; }
        public string MoviesDefualtPreviewUrl { get; set; }
        public string GamsDefualtPreviewUrl { get; set; }

        // Notification Settings
        public bool EmailNotifications { get; set; }
        public bool PushNotifications { get; set; }
        public bool SmsNotifications { get; set; }

    }
}
