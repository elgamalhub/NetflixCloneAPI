using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Domain.Interfaces;
using Portal.Domain.Entities;
using Portal.Shared.DTOs;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.Payment;

public class RedeemPromoCodeCommandHandler : IRequestHandler<RedeemPromoCodeCommand, ApiResponse<object>>
{
 private readonly IUnitOfWork _unitOfWork;
 private readonly ILogger<RedeemPromoCodeCommandHandler> _logger;

 public RedeemPromoCodeCommandHandler(IUnitOfWork unitOfWork, ILogger<RedeemPromoCodeCommandHandler> logger)
 {
 _unitOfWork = unitOfWork;
 _logger = logger;
 }

 public async Task<ApiResponse<object>> Handle(RedeemPromoCodeCommand request, CancellationToken cancellationToken)
 {
 var promo = await _unitOfWork.PromoCodeRepository.FirstOrDefaultAsync(
 p => p.Code == request.PromoCode, cancellationToken);
 if (promo == null)
 return ApiResponse<object>.Failure("INVALID_PROMO", "Promo code does not exist.");
 if (promo.ExpirationDate < DateTime.UtcNow)
 return ApiResponse<object>.Failure("EXPIRED_PROMO", "Promo code is expired.");
 var alreadyRedeemed = await _unitOfWork.UserPromoCodeRepository.FirstOrDefaultAsync(
 upc => upc.UserId == request.UserId && upc.PromoCodeId == promo.Id, cancellationToken);
 if (alreadyRedeemed != null)
 return ApiResponse<object>.Failure("ALREADY_REDEEMED", "Promo code already redeemed.");
 var userPromo = new UserPromoCode
 {
 Id = Guid.NewGuid(),
 UserId = request.UserId,
 PromoCodeId = promo.Id,
 RedeemedAt = DateTime.UtcNow
 };
 await _unitOfWork.UserPromoCodeRepository.AddAsync(userPromo, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return ApiResponse<object>.Success(new { Message = "Promo code redeemed successfully." });
 }
}
