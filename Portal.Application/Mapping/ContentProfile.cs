using AutoMapper;
using Portal.Application.Commands.Content;
using Portal.Application.DTOs.Content;
using Portal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Mapping
{
    public class ContentProfile : AutoMapper.Profile
    {
        public ContentProfile()
        {
            CreateMap<CreateContentCommand, Content>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()));
            CreateMap<Content, ContentDto>()
               .ForMember(dest => dest.TypeEn, opt => opt.Ignore())
               .ForMember(dest => dest.TypeAr, opt => opt.Ignore())
               .ForMember(dest => dest.CategoriesEn, opt => opt.Ignore())
               .ForMember(dest => dest.CategoriesAr, opt => opt.Ignore())
               .ForMember(dest => dest.Episodes, opt => opt.Ignore());
            CreateMap<Episode, EpisodeDto>();
        }
    }
}
