using ProjetoFinal.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Domain.Model.Users;

public class OwnerAgent : User
{
    public OwnerAgent()
    {
        Roles = UserRole.OwnerAgent;
    }

}
