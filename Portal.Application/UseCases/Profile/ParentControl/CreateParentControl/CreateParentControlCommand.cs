using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.ParentControl.CreateParentControl;

public class CreateParentControlCommand : IRequest<ApiResponse<CreateParentControlResponseDto>>
{
    public Guid ProfileId { get; set; }
    public Guid ChosenProfileId { get; set; }
    public int AgeRate { get; set; }
    public string Restriction { get; set; } = string.Empty;
}
