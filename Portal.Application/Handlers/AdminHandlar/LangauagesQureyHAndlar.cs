using MediatR;
using Portal.Application.DTOs.AdminDTO;
using Portal.Application.Queries.AdminQuries;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.AdminHandlar
{
    public class LangauagesQureyHAndlar
     : IRequestHandler<LangagesRequsrQuery, ApiResponse<List<LangugesDTO>>>
    {
        private readonly IUnitOfWork unitOfWork;

        public LangauagesQureyHAndlar(IUnitOfWork _unitOfWork)
        {
            unitOfWork = _unitOfWork;
        }

        public async Task<ApiResponse<List<LangugesDTO>>> Handle(LangagesRequsrQuery request, CancellationToken cancellationToken)
        {
            var languages = await unitOfWork.LanguageRepository.GetAllAsync(cancellationToken);

            var languagRespons = new List<LangugesDTO>();

            if (languages != null && languages.Any())
            {
                foreach (var lang in languages)
                {
                    languagRespons.Add(new LangugesDTO
                    {
                        Id = lang.Id,
                        NameEn = lang.NameEn,
                        NameArr = lang.NameArr
                    });
                }
            }

            return ApiResponse<List<LangugesDTO>>.Success(languagRespons.ToList());
        }
    }

}
