using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.ContentViewCommands
{
    public class AddContentViewCommand : IRequest<bool>
    {
        public Guid ContentId { get; set; }
        public Guid UserId { get; set; }
        public int WatchDuration { get; set; }
        public bool IsComplated { get; set; }
    }
}
