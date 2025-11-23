using MediatR;
using Portal.Application.DTOs.AdminDTO;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.Admin
{
    public class AdminsettingComand:IRequest<ApiResponse<AdminSettingsResponseDTO>>
    {

        // Language
        public Guid LangId { get; set; } // هتحفظ هنا الـ Id اللي المستخدم اختاره

        // Currency
        public Guid CurrId { get; set; } // نفس الفكرة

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
