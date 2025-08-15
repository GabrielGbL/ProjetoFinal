using ProjetoFinal.Domain.Common;

namespace ProjetoFinal.Domain.Model.Account;
public class Accounts : AuditableEntity<int>
{
    public string Username { get; set; }
    public string Password { get; set; }
    public string PasswordHash { get; set; }
    public string PasswordSalt { get; set; }
}
