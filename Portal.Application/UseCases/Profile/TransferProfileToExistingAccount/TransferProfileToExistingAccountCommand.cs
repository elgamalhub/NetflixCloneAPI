using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.TransferProfileToExistingAccount;

public class TransferProfileToExistingAccountCommand : IRequest<ApiResponse<object>>
{
 public Guid SourceUserId { get; set; }
 public string TargetEmail { get; set; } = string.Empty;
 public string TargetPassword { get; set; } = string.Empty;
 public Guid ProfileId { get; set; }
}
