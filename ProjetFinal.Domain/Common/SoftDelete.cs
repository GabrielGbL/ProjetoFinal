using ProjetoFinal.Domain.Interface;


namespace ProjetoFinal.Domain.Common;

public class SoftDelete <TId> : Entity<TId>, ISoftDeleted
{
    public bool IsDeleted { get; protected set; }
}

    


