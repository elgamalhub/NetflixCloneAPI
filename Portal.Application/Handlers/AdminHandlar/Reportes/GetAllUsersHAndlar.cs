using MediatR;
using Portal.Application.DTOs.AdminDTO;
using Portal.Application.Queries.AdminQuries;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

public class GetAllUsersHAndlar : IRequestHandler<UserQueryRequst, ApiResponse<UserWithCountDTO>>
{
    private readonly IUnitOfWork unitOfWork;

    public GetAllUsersHAndlar(IUnitOfWork _unitOfWork)
    {
        unitOfWork = _unitOfWork;
    }

    public async Task<ApiResponse<UserWithCountDTO>> Handle(UserQueryRequst request, CancellationToken cancellationToken)
    {
        var allUsers = (await unitOfWork.UserRepository.GetAllAsync(cancellationToken)).AsQueryable();

        
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            string term = request.SearchTerm.ToLower().Trim();

            allUsers = allUsers.Where(u =>
                (u.Email ?? "").ToLower().Contains(term) ||
                (u.phoneNumber ?? "").ToLower().Contains(term) ||
                u.Id.ToString().ToLower().Contains(term) ||
                u.CreatedAt.ToString("yyyy-MM-dd").Contains(term) ||
                (term == "active" && u.IsActive) ||
                (term == "inactive" && !u.IsActive)
            );
        }

       
        var totalCount = allUsers.Count();

     
        var pagedUsers = allUsers
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => new UserDTO
            {
                Id = u.Id,
                Email = u.Email,
                PhoneNumber = u.phoneNumber,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                //LastLoginAt = u.LastLoginAt,
                //PaymentCount = u.PaymentCount
            }).ToList();

        var result = new UserWithCountDTO
        {
            Users = pagedUsers,
            TotalCount = totalCount ,
            PageNumber=request.PageNumber,
            PageSize=request.PageSize,
            
           
        };

        return ApiResponse<UserWithCountDTO>.Success(result);
    }
}
