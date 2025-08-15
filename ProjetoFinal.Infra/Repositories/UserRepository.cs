using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Domain.Core.Repositories;
using ProjetoFinal.Domain.Model.Users;
using ProjetoFinal.Infra.Data;

namespace ProjetoFinal.Infra.Repositories
{
    internal class UserRepository : Repository <User, int>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public List<User> GetAllByName(string name)
        {
            return DbSet
                .Where(x => x.Name.FirstName.ToLower().Contains(name) || x.Name.LastName.Contains(name))
                .ToList();
        }

        public List<User> GetAllWithAccount()
        {
            return DbSet.Include(x => x.Account).ToList();
        }

        public User? GetByEmail(string email)
        {
            // TODO: Fix
            return DbSet
                .FirstOrDefault();
        }



        public User GetUserByUsernamePassword(string username, string password)
        {
            throw new NotImplementedException();
        }

        public User? GetUserWithAddressesById(int userId)
        {
            return DbSet.Include(x => x.Addresses)
                .FirstOrDefault(x => x.Id == userId);
        }

        public User? GetWithAccount(int id)
        {
            return DbSet.Include(x => x.Account)
                .FirstOrDefault(x => x.Id == id);
        }

        public User Login(string username, string password)
        {
            throw new NotImplementedException();
        }


    }
}
