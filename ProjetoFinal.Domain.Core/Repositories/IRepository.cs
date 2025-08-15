using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjetoFinal.Domain.Interface;
namespace ProjetoFinal.Domain.Core.Repositories
{
    public interface IRepository<TEntity, TId> where TEntity : class, IEntity<TId>
    {
        List<TEntity> GetAll();

        TEntity? GetById(TId id);

        TEntity Add(TEntity obj);

        TEntity Update(TEntity obj);

        TEntity Delete(TEntity obj);

        TEntity? Delete(TId id);
    }
}
