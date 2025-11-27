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

namespace Portal.Application.Handlers.AdminHandlar.Reportes
{
    public class UserPaymentsPaginatedHandler
     : IRequestHandler<UserPaymentsPaginatedQuery, ApiResponse<PaginatedResponsepaymentUser<UserPaymentsReportDTO>>>
    {
        private readonly IUnitOfWork unitOfWork;

        public UserPaymentsPaginatedHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<PaginatedResponsepaymentUser<UserPaymentsReportDTO>>> Handle(
            UserPaymentsPaginatedQuery request, CancellationToken cancellationToken)
        {
            var users = await unitOfWork.UserRepository.GetAllAsync(cancellationToken);
            var payments = await unitOfWork.PaymentRepository.GetAllAsync(cancellationToken);

            if (request.FromDate.HasValue)
                payments = payments.Where(p => p.CreatedAt >= request.FromDate.Value).ToList();
            if (request.ToDate.HasValue)
                payments = payments.Where(p => p.CreatedAt <= request.ToDate.Value).ToList();

            var query = users
                .GroupJoin(
                    payments.GroupBy(p => p.UserId),
                    u => u.Id,
                    g => g.Key,
                    (u, g) =>
                    {
                        var grp = g.FirstOrDefault();
                        return new UserPaymentsReportDTO
                        {
                            UserId = u.Id,
                            Email = u.Email,
                            PhoneNumber = u.phoneNumber,
                            PaymentCount = grp?.Count() ?? 0,
                            TotalPaid = grp?.Sum(x => x.TotalPrice) ?? 0,
                            LastPaymentAt = grp?.Max(x => (DateTime?)x.CreatedAt)
                        };
                    })
                .AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim().ToLower();
                query = query.Where(x => x.Email.ToLower().Contains(term) ||
                                         (x.PhoneNumber ?? "").ToLower().Contains(term));
            }

            var totalCount = query.Count();

            var pagedItems = query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var response = new PaginatedResponsepaymentUser<UserPaymentsReportDTO>
            {
                Items = pagedItems,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };

            return ApiResponse<PaginatedResponsepaymentUser<UserPaymentsReportDTO>>.Success(response);
        }
    }

}
