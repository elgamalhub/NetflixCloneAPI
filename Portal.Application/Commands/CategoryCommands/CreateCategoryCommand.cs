using MediatR;
using Portal.Application.Queries.CategoriesQueries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.CategoryCommands
{
    public record CreateCategoryCommand : IRequest<CreateCategoryResult>
    {
        public string NameEn { get; init; } = string.Empty;
        public string NameAr { get; init; } = string.Empty;
        public string? DescriptionEn { get; init; }
        public string? DescriptionAr { get; init; }
    }

    public record CreateCategoryResult(Guid Id, string Message, CategoryDto? Value=null);
}
