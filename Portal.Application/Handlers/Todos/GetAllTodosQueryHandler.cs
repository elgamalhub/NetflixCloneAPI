using AutoMapper;
using MediatR;
using Portal.Application.DTOs;
using Portal.Application.Queries.Todos;
using Portal.Domain.Interfaces;
using Portal.Shared.Dtos;
using System.Reflection;

namespace Portal.Application.Handlers.Todos
{
    public class GetAllTodosQueryHandler : IRequestHandler<GetAllTodosQuery, (IEnumerable<TodoDto> Todos, int TotalCount)>
    {
        private readonly IUnitOfWork _unitOfWork;
      private readonly IMapper _mapper;

 public GetAllTodosQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
         _unitOfWork = unitOfWork;
 _mapper = mapper;
      }

        public async Task<(IEnumerable<TodoDto> Todos, int TotalCount)> Handle(GetAllTodosQuery request, CancellationToken cancellationToken)
        {
         var filter = request.Filter;
          var query = (await _unitOfWork.TodoRepository.GetAllAsync(cancellationToken)).AsQueryable();

          // Search
     if (!string.IsNullOrEmpty(filter.SearchText))
            {
    query = query.Where(x =>
          x.NameAr.Contains(filter.SearchText) ||
            x.NameEn.Contains(filter.SearchText) ||
            x.DescriptionAr.Contains(filter.SearchText) ||
    x.DescriptionEn.Contains(filter.SearchText));
         }

     // Sort
     if (!string.IsNullOrEmpty(filter.SortBy))
      {
   var prop = typeof(Domain.Entities.Todo).GetProperty(
       filter.SortBy,
       BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

       if (prop != null)
              {
    query = filter.IsDescending
          ? query.OrderByDescending(x => prop.GetValue(x, null))
  : query.OrderBy(x => prop.GetValue(x, null));
     }
       }

 int totalCount = query.Count();

            // Pagination
  query = query
        .Skip((filter.PageNumber - 1) * filter.PageSize)
         .Take(filter.PageSize);

 var todos = query.Select(t => _mapper.Map<TodoDto>(t)).ToList();

   return (todos, totalCount);
   }
    }
}
