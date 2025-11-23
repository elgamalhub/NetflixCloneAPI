using MediatR;
using Portal.Application.Commands.Admin;
using Portal.Application.DTOs.AdminDTO;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.AdminHandlar
{
    public class AdminSettingsHandlar : IRequestHandler<AdminsettingComand, ApiResponse<AdminSettingsResponseDTO>>
    {
        private readonly IUnitOfWork unitOfWork;
       

        public AdminSettingsHandlar(IUnitOfWork _unitOfWork)
        {
            this.unitOfWork = _unitOfWork;
        }

        public async Task<ApiResponse<AdminSettingsResponseDTO>> Handle(AdminsettingComand request, CancellationToken cancellationToken)
        {
            // Get existing settings or create new
            var settingsList = await unitOfWork.AdminSettingsRepository.GetAllAsync(cancellationToken);
            var settings = settingsList.FirstOrDefault();

            if (settings == null)
            {
                settings = new AdminSettings();
                await unitOfWork.AdminSettingsRepository.AddAsync(settings);
            }

            // Update with lookup IDs and other settings
            settings.LangId = request.LangId;
            settings.CurrId = request.CurrId;
            settings.PaymentwayId = request.PaymentwayId;
            settings.PlatFormNAme = request.PlatFormNAme;
            settings.PlatFormNAme = request.SupporEmail;
            settings.SupporEmail = request.SupporEmail;

            // Update Video URLs
            settings.HomePageVedioUrl = request.HomePageVedioUrl;
            settings.TVShowUrl = request.TVShowUrl;
            settings.MoviesDefualtPreviewUrl = request.MoviesDefualtPreviewUrl;
            settings.GamsDefualtPreviewUrl = request.GamsDefualtPreviewUrl;

            // Update Notification Settings
            settings.EmailNotifications = request.EmailNotifications;
            settings.PushNotifications = request.PushNotifications;
            settings.SmsNotifications = request.SmsNotifications;
       

            // Save changes
            await unitOfWork.SaveChangesAsync(cancellationToken);

            // Map and return response
            var responseDto = new AdminSettingsResponseDTO
            {
                LangId = settings.LangId,
                CurrId = settings.CurrId,
                PaymentwayId = settings.PaymentwayId,
                PlatFormNAme= settings.PlatFormNAme,
                SupporEmail = settings.SupporEmail,
                HomePageVedioUrl = settings.HomePageVedioUrl,
                TVShowUrl = settings.TVShowUrl,
                MoviesDefualtPreviewUrl = settings.MoviesDefualtPreviewUrl,
                GamsDefualtPreviewUrl = settings.GamsDefualtPreviewUrl,
                EmailNotifications = settings.EmailNotifications,
                PushNotifications = settings.PushNotifications,
                SmsNotifications = settings.SmsNotifications
            };

            return ApiResponse<AdminSettingsResponseDTO>.Success(responseDto);
        }
    }
}

