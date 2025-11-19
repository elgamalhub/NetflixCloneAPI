using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.ProfileSavedContentCommands
{
    public record RemoveFromMyListCommand : IRequest<RemoveFromMyListResult>
    {
        public Guid ProfileId { get; init; }
        public Guid ContentId { get; init; }
    }
    public record RemoveFromMyListResult(bool Success, string Message);
}
