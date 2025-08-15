using ProjetoFinal.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Domain.Model.Users;

public class GuestUser : AuditableEntity<int>
{
    // Pode adicionar outras propriedades temporárias, se necessário
    public int? SessionId { get; set; }


    public GuestUser(int sessionId)
    {
        // Se precisar de rastrear uma sessão, pode gerar um ID de sessão
        this.SessionId = sessionId;
    }


}