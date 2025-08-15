using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ProjetoFinal.Domain.Model.Account;

namespace ProjetoFinal.Domain.Core.Repositories
{
    public interface IAccontRepository
    {
        List<Accounts?> GetByUsernameAsync(string username);
        
        //Register
        
        //Task AddAsync(Accounts account);
    }
}
