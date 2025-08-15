using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Domain.Enums
{
    public enum UserRole
    {

        // Papel padrão para utilizadores não autenticados
        UnregisteredUser = 0,

        // Papel para utilizadores que se registaram e podem avaliar imóveis
        RegisteredUser = 1,

        // Papel do mediador imobiliário
        RealStateAgent = 2,

        // Papel do gestor de mediadores
        Manager = 3,

        // Papel do Broker/Proprietário
        OwnerAgent = 4,

        // Papel do administrador do sistema
        AdminUser = 5,

        
        GuestUser = 6

    }
}
