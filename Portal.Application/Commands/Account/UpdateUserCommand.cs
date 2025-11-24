using MediatR;
using Portal.Domain.Entities;
using Portal.Shared.DTOs;
using System;

namespace Portal.Application.Commands.Account;

public class UpdateUserCommand : IRequest<bool>
{
 public User User { get; set; }
 public UpdateUserCommand(User user) { User = user; }
}
