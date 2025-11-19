using MediatR;
using Portal.Application.DTOs.Payment;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Payment.GetUserCards;

public class GetUserCardsQuery : IRequest<ApiResponse<List<UserCardDto>>>
{
    public Guid UserId { get; set; }
}
