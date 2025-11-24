using MediatR;
using Portal.Domain.Entities;
using Portal.Shared.DTOs;
using System;

namespace Portal.Application.Queries.Account;

public class GetUserByIdQuery : IRequest<User?>
{
 public Guid UserId { get; set; }
 public GetUserByIdQuery(Guid userId) { UserId = userId; }
}
