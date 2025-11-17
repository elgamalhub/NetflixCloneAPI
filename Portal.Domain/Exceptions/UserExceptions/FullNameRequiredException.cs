using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Exceptions.UserExceptions
{
    public class FullNameRequiredException : DomainException
    {
        public FullNameRequiredException()
            : base("Full name cannot be empty.") { }
    }
}
