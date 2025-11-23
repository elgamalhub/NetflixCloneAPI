using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Entities
{
    public class Curruncy
    {
        [Key]
        public Guid Id { get; private set; }


        public string NameEn {  get; private set; }

        public string NameArr { get; private set; }

        public Curruncy() { }



        public Curruncy(Guid _id , string _nameEn, string _nameArr )
        {
            Id = _id;
            NameEn = _nameEn;
            NameArr = _nameArr;
        }
    }
}
