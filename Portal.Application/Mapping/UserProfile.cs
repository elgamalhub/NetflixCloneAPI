using AutoMapper;
using Portal.Domain.Entities;
using Portal.Application.DTOs.Auth;

namespace Portal.Application.Mapping;

public class UserProfile : AutoMapper.Profile
{
    public UserProfile()
    {
        CreateMap<User, UserListDto>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));
    }
}


#region Old UserProfile
//using AutoMapper;
//using Portal.Domain.Entities;
//using Portal.Application.DTOs.Auth;

//namespace Portal.Application.Mapping;

//public class UserProfile : Profile
//{
// public UserProfile()
// {
// CreateMap<User, UserListDto>()
// .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
// .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
// .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
// .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber));
// }
//}
#endregion