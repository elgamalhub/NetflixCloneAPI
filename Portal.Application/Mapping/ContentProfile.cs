using AutoMapper;
using Portal.Application.Commands.Content;
using Portal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Mapping
{
    public class ContentProfile : Profile
    {
        public ContentProfile()
        {
            CreateMap<CreateContentCommand, Content>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()));
        }
    }
}
