using ProjetoFinal.Domain.Model.Contacts;
using ProjetoFinal.Domain.Model.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Domain.Core.Repositories
{
    public interface IContactRepository
    {
        Task<Contact> GetContactByIdAsync(User userId);
        Task<Contact> GetContactByNameAsync(User userName);
        Task CreateContact(Contact contact);

    }
}
