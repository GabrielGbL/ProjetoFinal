using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Domain.Model.Users;

public class Manager : User
{
    public virtual List<RealStateAgent> Agents { get; set; }

    public Manager() 
    {
        Roles = Enums.UserRole.Manager;
    }

}
