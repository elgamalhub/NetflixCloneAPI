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
    public class PaymentWayQueryHandlar : IRequestHandler<PaymentWayQueryRequst, ApiResponse<List<PaymentWayDTO>>>
    {



        private readonly IUnitOfWork unitOfWork;

        public PaymentWayQueryHandlar(IUnitOfWork _unitOfWork)
        {
            this.unitOfWork = _unitOfWork;

        }
        public async Task<ApiResponse<List<PaymentWayDTO>>> Handle(PaymentWayQueryRequst request, CancellationToken cancellationToken)
        {
            var PaymentWayResp = new List<PaymentWayDTO>();
            var PaymentWays = await unitOfWork.PaymentWayRepository.GetAllAsync(cancellationToken);

            if (PaymentWays != null)
            {
                foreach (var p in PaymentWays)
                {
                    var Addpaymentway = new PaymentWayDTO()
                    {
                        Id = p.Id,
                        NameArr=p.NameArr,
                        NameEn=p.NameEn,    
                     
                    };

                    PaymentWayResp.Add(Addpaymentway);
                }
            }

            return ApiResponse<List<PaymentWayDTO>>.Success(PaymentWayResp);
        }





    }
}
