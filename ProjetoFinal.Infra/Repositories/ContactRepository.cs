using Microsoft.EntityFrameworkCore;

using ProjetoFinal.Domain.Core.Repositories;
using ProjetoFinal.Domain.Model.Contacts;
using ProjetoFinal.Domain.Model.Users;
using ProjetoFinal.Infra.Data;
using System.Runtime.CompilerServices;

namespace ProjetoFinal.Infra.Repositories
{
    internal class ContactRepository : Repository<Contact, int>, IContactRepository
    {
        protected ContactRepository(ApplicationDbContext context) : base(context)
        {

        }

        public async Task<Contact> GetContactByIdAsync(User userId)
        {
            return await _dbContext.Contacts.Include(a => a.User).FirstOrDefaultAsync(a => a.User.Id == userId.Id);
        }

        public async Task CreateContact(Contact contact)
        {
            _dbContext.Contacts.Add(contact);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<Contact> GetContactByNameAsync(User userName)
        {
            return await _dbContext.Contacts.Include(a => a.User)
                .FirstOrDefaultAsync(a => a.User.Name.FirstName == userName.Name.FirstName ||
            a.User.Name.LastName == userName.Name.LastName);
        }


    }
}
