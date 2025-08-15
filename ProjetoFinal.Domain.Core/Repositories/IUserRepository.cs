using ProjetoFinal.Domain.Model.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Domain.Core.Repositories
{
    public interface IUserRepository : IRepository<User, int>
    {
        List<User> GetAllWithAccount();
        User? GetByEmail(string email);
        List<User> GetAllByName(string name);
        User? GetWithAccount(int id);
        User? GetUserByUsernamePassword(string username, string password);
        User? Login(string username, string password);
        User? GetUserWithAddressesById(int userId);
    }
}

