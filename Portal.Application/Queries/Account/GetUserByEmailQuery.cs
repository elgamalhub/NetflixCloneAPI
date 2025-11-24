using MediatR;
using Portal.Domain.Entities;

namespace Portal.Application.Queries.Account
{
 public class GetUserByEmailQuery : IRequest<User?>
 {
 public string Email { get; set; }
 public GetUserByEmailQuery(string email)
 {
 Email = email;
 }
 }
}
