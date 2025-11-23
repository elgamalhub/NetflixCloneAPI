using MediatR;
using Portal.Application.Queries.AdminQuries;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.AdminDTO
{
    public class LangugesDTO
    {
        public Guid Id { get; set; }


        public string NameEn { get;  set; }

        public string NameArr { get;  set; }
    }
}
