using AutoMapper;
using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Application.Queries.Auth;
using Portal.Domain.Interfaces;

namespace Portal.Application.Handlers.Auth
{
    public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserListDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
     private readonly IMapper _mapper;

   public GetAllUsersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
  {
      _unitOfWork = unitOfWork;
  _mapper = mapper;
 }

        public async Task<List<UserListDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
      var users = await _unitOfWork.UserRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<List<UserListDto>>(users);
   }
    }
}
