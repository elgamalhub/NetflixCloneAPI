using MediatR;
using System;
using System.Collections.Generic;

namespace Portal.Application.Queries.CategoriesQueries
{
    public record GetCategoriesByContentTypeQuery(Guid ContentTypeId) : IRequest<List<CategoryDto>>;
}