using AutoMapper;
using Portal.Domain.Entities;
using Portal.Application.DTOs;

namespace Portal.Application.Mapping
{
 public class TodoProfile : AutoMapper.Profile
 {
 public TodoProfile()
 {
 CreateMap<Todo, TodoDto>();
 CreateMap<CreateTodoDto, Todo>()
 .ForMember(dest => dest.Id, opt => opt.Ignore())
 .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
 .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
 CreateMap<UpdateTodoDto, Todo>()
 .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));
 }
 }
}
