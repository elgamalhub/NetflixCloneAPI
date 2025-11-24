using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.Commands.Admin;

public record ActivateUserCommand(Guid Id) : IRequest<ApiResponse<object>>;