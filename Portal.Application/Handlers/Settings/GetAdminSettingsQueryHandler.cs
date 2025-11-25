using MediatR;
using Microsoft.EntityFrameworkCore;
using Portal.Application.DTOs.Settings;
using Portal.Application.Queries.Settings;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.Settings
{
    public class GetAdminSettingsQueryHandler : IRequestHandler<GetAdminSettingsQuery, ApiResponse<AdminSettingsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAdminSettingsQueryHandler(IUnitOfWork unitOfWork)
   {
_unitOfWork = unitOfWork;
        }

    public async Task<ApiResponse<AdminSettingsDto>> Handle(GetAdminSettingsQuery request, CancellationToken cancellationToken)
        {
            // Get admin settings (assume only one record)
          var adminSettings = (await _unitOfWork.AdminSettingsRepository.GetAllAsync(cancellationToken)).FirstOrDefault();

            if (adminSettings == null)
     {
   return ApiResponse<AdminSettingsDto>.Failure("NOT_FOUND", "Admin settings not found");
            }

   // Get lookups for language, currency, and payment way
     var allLookups = await _unitOfWork.LookupRepository.GetAllAsync(cancellationToken);

            var language = allLookups.FirstOrDefault(l => l.Id == adminSettings.LangId);
            var currency = allLookups.FirstOrDefault(l => l.Id == adminSettings.CurrId);
            var paymentWay = allLookups.FirstOrDefault(l => l.Id == adminSettings.PaymentwayId);

         var dto = new AdminSettingsDto
            {
 Id = adminSettings.Id,
             Language = language != null ? new LanguageDto { Id = language.Id, NameAr = language.NameAr, NameEn = language.NameEn } : new LanguageDto(),
      Currency = currency != null ? new CurrencyDto { Id = currency.Id, NameAr = currency.NameAr, NameEn = currency.NameEn } : new CurrencyDto(),
        PaymentWay = paymentWay != null ? new PaymentWayDto { Id = paymentWay.Id, NameAr = paymentWay.NameAr, NameEn = paymentWay.NameEn } : new PaymentWayDto(),
      SupportEmail = adminSettings.SupporEmail,
     PlatformName = adminSettings.PlatFormNAme ?? string.Empty,
    HomePageVideoUrl = adminSettings.HomePageVedioUrl,
            TVShowUrl = adminSettings.TVShowUrl,
MoviesDefaultPreviewUrl = adminSettings.MoviesDefualtPreviewUrl,
           GamesDefaultPreviewUrl = adminSettings.GamsDefualtPreviewUrl,
           EmailNotifications = adminSettings.EmailNotifications,
           PushNotifications = adminSettings.PushNotifications,
             SmsNotifications = adminSettings.SmsNotifications
     };

        return ApiResponse<AdminSettingsDto>.Success(dto);
  }
    }
}
