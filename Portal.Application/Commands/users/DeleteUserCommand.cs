using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.Commands.Admin;

public record DeleteUserCommand(Guid Id) : IRequest<ApiResponse<object>>;