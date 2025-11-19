using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Queries.CategoriesQueries
{
    public record GetAllCategoriesQuery : IRequest<List<CategoryDto>>;

    public record CategoryDto
    {
        public Guid Id { get; init; }
        public string NameEn { get; init; } = string.Empty;
        public string NameAr { get; init; } = string.Empty;
        public string? DescriptionEn { get; init; }
        public string? DescriptionAr { get; init; }
    }
}
