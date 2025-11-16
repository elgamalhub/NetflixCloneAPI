using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Exceptions.UserExceptions
{
    public class InvalidRefreshTokenException : DomainException
    {
        public InvalidRefreshTokenException()
            : base("Invalid or expired refresh token.") { }
    }
}
