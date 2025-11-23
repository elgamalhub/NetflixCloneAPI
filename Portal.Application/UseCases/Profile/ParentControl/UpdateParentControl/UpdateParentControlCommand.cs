using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.ParentControl.UpdateParentControl;

public class UpdateParentControlCommand : IRequest<ApiResponse<UpdateParentControlResponseDto>>
{
    public Guid ProfileId { get; set; }
    public Guid ChosenProfileId { get; set; }
    public int AgeRate { get; set; }
    public string Restriction { get; set; } = string.Empty;
}
