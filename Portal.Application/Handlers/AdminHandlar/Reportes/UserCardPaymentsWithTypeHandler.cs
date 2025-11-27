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
    public class UserCardPaymentsWithTypeHandler
    : IRequestHandler<UserCardPaymentsWithTypeQuery, ApiResponse<PaginatedResponsepaymentUser<UserCardPaymentsWithTypeDTO>>>
    {
        private readonly IUnitOfWork unitOfWork;

        public UserCardPaymentsWithTypeHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<PaginatedResponsepaymentUser<UserCardPaymentsWithTypeDTO>>> Handle(
            UserCardPaymentsWithTypeQuery request, CancellationToken cancellationToken)
        {
            var cards = await unitOfWork.UserCardRepository.GetAllAsync(cancellationToken);
            var payments = await unitOfWork.PaymentRepository.GetAllAsync(cancellationToken);
            var paymentTypes = await unitOfWork.PaymentTypeRepository.GetAllAsync(cancellationToken);

            // فلترة حسب التاريخ
            if (request.FromDate.HasValue)
                payments = payments.Where(p => p.CreatedAt >= request.FromDate.Value).ToList();
            if (request.ToDate.HasValue)
                payments = payments.Where(p => p.CreatedAt <= request.ToDate.Value).ToList();

            var query = cards
                .GroupJoin(
                    payments.GroupBy(p => p.UserCardId),
                    c => c.Id,
                    g => g.Key,
                    (c, g) =>
                    {
                        var grp = g.FirstOrDefault();
                        // لو فيه دفعات، نجيب أول واحدة ونجيب نوع الدفع
                        var paymentType = grp != null && grp.Any() ?
                            paymentTypes.FirstOrDefault(pt => pt.Id == grp.First().PaymentTypeId)
                            : null;

                        return new UserCardPaymentsWithTypeDTO
                        {
                            CardId = c.Id,
                            CardHolderName = c.CardHolderName,
                            Last4Digits = c.Last4Digits,
                            Brand = c.Brand,
                            IsDefault = c.IsDefault,
                            IsActive = c.IsActive,
                            PaymentCount = grp?.Count() ?? 0,
                            TotalPaid = grp?.Sum(x => x.TotalPrice) ?? 0,
                            LastPaymentAt = grp?.Max(x => (DateTime?)x.CreatedAt),
                            PaymentTypeName = paymentType?.Name,
                            PaymentTypeDisplayEn = paymentType?.DisplayNameEn,
                            PaymentTypeDisplayAr = paymentType?.DisplayNameAr
                        };
                    })
                .AsQueryable();

            // بحث
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim().ToLower();
                query = query.Where(x =>
                    x.CardHolderName.ToLower().Contains(term) ||
                    x.Last4Digits.Contains(term)
                );
            }

            var totalCount = query.Count();

            var pagedItems = query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var response = new PaginatedResponsepaymentUser<UserCardPaymentsWithTypeDTO>
            {
                Items = pagedItems,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };

            return ApiResponse<PaginatedResponsepaymentUser<UserCardPaymentsWithTypeDTO>>.Success(response);
        }
    }

}
