namespace ProjetoFinal.Domain.Interface;

public interface IAuditableEntity <TUserId>
{
    public DateTime Created { get; }
    public TUserId CreatedBy { get; }
    public DateTime Updated { get; }
    public TUserId UpdatedBy { get; }
}