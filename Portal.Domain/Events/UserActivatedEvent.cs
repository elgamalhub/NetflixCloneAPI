using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Events
{
    public record UserActivatedEvent(Guid UserId, string Email) : INotification;

}
