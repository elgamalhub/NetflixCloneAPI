using MediatR;
using Portal.Application.Commands.Content;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.Content
{
    public class DeleteContentCommandHandler : IRequestHandler<DeleteContentCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public DeleteContentCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(DeleteContentCommand request, CancellationToken cancellationToken)
        {
            await _uow.ContentRepository.DeleteAsync(request.Id);
            await _uow.SaveChangesAsync();
            return true;
        }
    }
}
