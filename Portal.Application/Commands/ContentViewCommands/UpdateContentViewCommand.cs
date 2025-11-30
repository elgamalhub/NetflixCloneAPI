using MediatR;
using System;

namespace Portal.Application.Commands.ContentViewCommands
{
    /// <summary>
    /// Command to update an existing content view
    /// </summary>
    public class UpdateContentViewCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public int WatchDuration { get; set; }
        public bool IsCompleted { get; set; }
    }
}