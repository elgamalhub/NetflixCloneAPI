using MediatR;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.CategoryCommands
{
    public record  DeleteCategoryCommand(Guid Id) : IRequest<ApiResponse<DeleteCategoryResult>>;
    public record DeleteCategoryResult(string Message);
}
