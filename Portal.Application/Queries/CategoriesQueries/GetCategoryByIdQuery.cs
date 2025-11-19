using MediatR;

namespace Portal.Application.Queries.CategoriesQueries
{
    public record GetCategoryByIdQuery(Guid Id) : IRequest<CategoryDto?>;
}
