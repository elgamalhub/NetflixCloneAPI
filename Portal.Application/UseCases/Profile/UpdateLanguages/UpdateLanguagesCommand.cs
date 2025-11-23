using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.UpdateLanguages;

public class UpdateLanguagesCommand : IRequest<ApiResponse<object>>
{
 public Guid UserId { get; set; }
 public Guid ProfileId { get; set; }
 public string? DisplayLanguage { get; set; }
 public string? AudioLanguage { get; set; }
}
