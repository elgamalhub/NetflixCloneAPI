using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.ParentControl.DeleteParentControl;

public class DeleteParentControlCommand : IRequest<ApiResponse<object>>
{
    public Guid ProfileId { get; set; }
    public Guid ChosenProfileId { get; set; }
}
