using System;
using System.Collections.Generic;

namespace Portal.Application.DTOs.Settings
{
    public class AdminSettingsDto
    {
        public Guid Id { get; set; }
  public LanguageDto Language { get; set; } = new();
        public CurrencyDto Currency { get; set; } = new();
        public PaymentWayDto PaymentWay { get; set; } = new();
        public string SupportEmail { get; set; } = string.Empty;
        public string PlatformName { get; set; } = string.Empty;
        public string? HomePageVideoUrl { get; set; }
  public string? TVShowUrl { get; set; }
     public string? MoviesDefaultPreviewUrl { get; set; }
        public string? GamesDefaultPreviewUrl { get; set; }
        public bool EmailNotifications { get; set; }
        public bool PushNotifications { get; set; }
     public bool SmsNotifications { get; set; }
    }

    public class ProfileSettingsDto
{
     public Guid ProfileId { get; set; }
        public string ProfileName { get; set; } = string.Empty;
        public LanguageDto? DisplayLanguage { get; set; }
        public List<LanguageDto> AudioLanguage { get; set; } = new();
    }

    public class LanguageDto
    {
    public Guid Id { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
    }

    public class CurrencyDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
    }

    public class PaymentWayDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; } = string.Empty;
      public string NameEn { get; set; } = string.Empty;
    }
}
