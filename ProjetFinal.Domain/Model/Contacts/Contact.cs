using ProjetoFinal.Domain.Common;
using ProjetoFinal.Domain.Enums;
using ProjetoFinal.Domain.Model.Users;

namespace ProjetoFinal.Domain.Model.Contacts;

public class Contact : AuditableEntity<int>
{
    public int ContactId { get; set; }
    public ContactType ContactType { get; private set; }
    public string Value { get; private set; }

    public User User { get; set; }

    protected Contact()
    {

    }

    public Contact(int contactId, ContactType contactType, string value, int userId)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("O valor do contato não pode ser vazio.", nameof(value));

        ContactId = contactId;
        ContactType = contactType;
        Value = value;
        UserId = userId;
    }
    public void UpdateValue(string newValue)
    {
        if (string.IsNullOrWhiteSpace(newValue))
            throw new ArgumentException("O valor do contato não pode ser vazio.", nameof(newValue));

        Value = newValue;
    }



}
