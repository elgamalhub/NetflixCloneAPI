using MediatR;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.CategoryCommands
{
    public record UpdateCategoryCommand : IRequest<ApiResponse<UpdateCategoryResult>>
    {
        public Guid Id { get; init; }
        public string NameEn { get; init; } = string.Empty;
        public string NameAr { get; init; } = string.Empty;
        public string? DescriptionEn { get; init; }
        public string? DescriptionAr { get; init; }
    }
    public record UpdateCategoryResult(Guid Id, string Message);
}
