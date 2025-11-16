using MediatR;
using Portal.Application.Commands.ContentViewCommands;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.ContentViewHandlers
{
    public class AddContentViewCommandHandler : IRequestHandler<AddContentViewCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public AddContentViewCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(AddContentViewCommand request, CancellationToken cancellationToken)
        {
            var view = new ContentView(Guid.NewGuid(), request.ContentId, request.UserId, request.WatchDuration, request.IsComplated);
            await _uow.ContentViewRepository.AddAsync(view);
            await _uow.SaveChangesAsync();
            return true;
        }
    }

}
