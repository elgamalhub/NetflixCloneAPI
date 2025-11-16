using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Exceptions.UserExceptions
{
    public class PasswordRequiredException : DomainException
    {
        public PasswordRequiredException()
            : base("Password cannot be empty.") { }
    }
}
