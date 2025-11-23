using MediatR;
using Portal.Application.DTOs.AdminDTO;
using Portal.Application.Queries.AdminQuries;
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
    public class CurrncyQureyHandlar : IRequestHandler<CurrncyQueryRequst, ApiResponse<List<CurruncyDTO>>>
    {
        private readonly IUnitOfWork unitOfWork;

        public CurrncyQureyHandlar(IUnitOfWork _unitOfWork)
        {
            this.unitOfWork = _unitOfWork;
            
        }

        public async Task<ApiResponse<List<CurruncyDTO>>> Handle(CurrncyQueryRequst request, CancellationToken cancellationToken)
        {
            var CurrcyDto = new List<CurruncyDTO>();
            var Currncies = await unitOfWork.CurruncyRepository.GetAllAsync(cancellationToken)  ;

            if (Currncies != null)
            {
                foreach (var Curr in Currncies)
                {
                    var currncy = new CurruncyDTO()
                    {
                        Id = Curr.Id,
                        NameEn = Curr.NameEn,
                        NameArr = Curr.NameArr
                    };

                    CurrcyDto.Add(currncy);
                }
            }

            return  ApiResponse<List<CurruncyDTO>>.Success(CurrcyDto);

        }

    }
}
