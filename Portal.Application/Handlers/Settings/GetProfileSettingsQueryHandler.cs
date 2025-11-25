using MediatR;
using Microsoft.EntityFrameworkCore;
using Portal.Application.DTOs.Settings;
using Portal.Application.Queries.Settings;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.Settings
{
    public class GetProfileSettingsQueryHandler : IRequestHandler<GetProfileSettingsQuery, ApiResponse<ProfileSettingsDto>>
 {
        private readonly IUnitOfWork _unitOfWork;

 public GetProfileSettingsQueryHandler(IUnitOfWork unitOfWork)
  {
_unitOfWork = unitOfWork;
    }

      public async Task<ApiResponse<ProfileSettingsDto>> Handle(GetProfileSettingsQuery request, CancellationToken cancellationToken)
  {
     // Get profile by ID
   var profile = await _unitOfWork.ProfileRepository.GetByIdAsync(request.ProfileId, cancellationToken);

         if (profile == null)
     {
   return ApiResponse<ProfileSettingsDto>.Failure("NOT_FOUND", "Profile not found");
    }

   // Get all language lookups by Type = "Lang"
      var languageLookups = await _unitOfWork.LookupRepository.GetByTypeAsync("Lang", cancellationToken);

          LanguageDto? displayLanguage = null;
         List<LanguageDto> audioLanguages = new();

       // Parse display language if it exists (single GUID)
            if (!string.IsNullOrEmpty(profile.DisplayLanguage))
   {
       if (Guid.TryParse(profile.DisplayLanguage, out Guid displayLangId))
       {
           var displayLang = languageLookups.FirstOrDefault(l => l.Id == displayLangId);
   if (displayLang != null)
           {
  displayLanguage = new LanguageDto 
   { 
      Id = displayLang.Id, 
           NameAr = displayLang.NameAr, 
         NameEn = displayLang.NameEn 
              };
   }
       }
      }

            // Parse audio languages if they exist (comma-separated GUIDs)
          if (!string.IsNullOrEmpty(profile.AudioLanguage))
        {
     var audioLangIds = profile.AudioLanguage
.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(id => id.Trim())
   .Where(id => Guid.TryParse(id, out _))
       .Select(id => Guid.Parse(id))
.ToList();

       foreach (var audioLangId in audioLangIds)
         {
     var audioLang = languageLookups.FirstOrDefault(l => l.Id == audioLangId);
    if (audioLang != null)
    {
          audioLanguages.Add(new LanguageDto 
       { 
     Id = audioLang.Id, 
           NameAr = audioLang.NameAr, 
               NameEn = audioLang.NameEn 
            });
       }
   }
            }

       var dto = new ProfileSettingsDto
  {
        ProfileId = profile.Id,
      ProfileName = profile.Name,
  DisplayLanguage = displayLanguage,
 AudioLanguage = audioLanguages
       };

   return ApiResponse<ProfileSettingsDto>.Success(dto);
 }
    }
}
