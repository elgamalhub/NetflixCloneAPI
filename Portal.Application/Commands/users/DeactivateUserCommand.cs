using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.Commands.Admin;

public record DeactivateUserCommand(Guid Id) : IRequest<ApiResponse<object>>;