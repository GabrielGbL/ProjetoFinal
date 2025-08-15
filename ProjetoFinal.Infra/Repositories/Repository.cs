                using ProjetoFinal.Domain.Core.Repositories;
using ProjetoFinal.Domain.Interface;
using Microsoft.EntityFrameworkCore;            
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjetoFinal.Infra.Data;

namespace ProjetoFinal.Infra.Repositories
{
    internal class Repository<TEntity, TId> : IRepository<TEntity, TId> where TEntity : class, IEntity<TId>
    {
        protected readonly ApplicationDbContext _dbContext;
        protected readonly DbSet<TEntity> DbSet;

        public Repository(ApplicationDbContext dbContext)
        {
            this._dbContext = dbContext;
            DbSet = _dbContext.Set<TEntity>();
        }

        public List<TEntity> GetAll()
        {
            return DbSet.ToList();
        }

        public TEntity? GetById(TId id)
        {
            return DbSet.Find(id);
        }

        public TEntity Add(TEntity obj)
        {
            var entity = DbSet.Add(obj).Entity;
            return entity;
        }

        public TEntity Update(TEntity obj)
        {
            DbSet.Update(obj);
            return obj;
        }

        public TEntity Delete(TEntity obj)
        {
            DbSet.Remove(obj);
            return obj;
        }

        public TEntity? Delete(TId id)
        {
            var obj = GetById(id);

            if (obj != null)
            {
                Delete(obj);
                return obj;
            }
            return null;
        }
    }
}
