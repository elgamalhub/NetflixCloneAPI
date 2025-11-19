using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Enums;

public enum TokenType
{
    Activation = 1,
    ResetPassword = 2,
    ChangeEmail = 3,
    InviteUser = 4,
    TwoFactor = 5
}

