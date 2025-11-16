using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Interfaces
{
    public interface IOtpService
    {
        string GenerateOtp();
        bool ValidateOtp(string sentOtp, string storedOtp);
    }

}
