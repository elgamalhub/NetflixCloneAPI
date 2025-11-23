using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.ParentControl.GetParentControl;

public class GetParentControlQuery : IRequest<ApiResponse<GetParentControlResponseDto>>
{
    public Guid ChosenProfileId { get; set; }
}
