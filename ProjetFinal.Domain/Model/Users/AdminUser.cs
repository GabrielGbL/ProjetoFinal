using ProjetoFinal.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Domain.Model.Users;

public class AdminUser : User
{
    public AdminUser()
    {
        Roles = Enums.UserRole.AdminUser;
    }

    // Propriedade para distinguir um "Super Admin"
    public bool IsSuperAdmin { get; set; } = false;
}
