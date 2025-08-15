using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ProjetoFinal.Domain.Common;
using ProjetoFinal.Domain.Model.Properties;
using ProjetoFinal.Domain.Model.Account;
using ProjetoFinal.Domain.Model.Contacts;
using ProjetoFinal.Domain.Enums;

namespace ProjetoFinal.Domain.Model.Users;

public class User : AuditableEntity<int>
{
    public Name Name { get; set; }
    public virtual Accounts Account { get; set; }
    public string TaxNumber { get; set; }
    public virtual List<Contact> Contacts { get; set; }
    public virtual List<Address> Address { get; set; }
    public UserRole Roles { get; protected set; }





}
