using MediatR;
using System;

namespace Portal.Application.Commands.ContentViewCommands
{
    public class AddContentViewCommand : IRequest<bool>
    {
        public Guid ContentId { get; set; }
        public Guid ProfileId { get; set; } // Changed from UserId to ProfileId
        public int WatchDuration { get; set; }
        public bool IsCompleted { get; set; } // Fixed typo
    }
}