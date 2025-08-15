using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Domain.Core.Repositories;
using ProjetoFinal.Domain.Model.Account;
using ProjetoFinal.Infra.Data;

namespace ProjetoFinal.Infra.Repositories
{
    internal class AccountRepository : Repository<Accounts, int>, IAccontRepository
    {
        public AccountRepository(ApplicationDbContext context) :base (context)
        {
        }

        public List <Accounts?> GetByUsernameAsync(string username)
        {
            return DbSet
                .Where(x => x.Username.ToLower().Contains(username)).ToList();
        }
        
        
        
        //Register
        
        
        //public async Task AddAsync(Accounts account)
        //{
        //    _context.Accounts.Add(account);
        //    await _context.SaveChangesAsync();

        //}
    }
}
