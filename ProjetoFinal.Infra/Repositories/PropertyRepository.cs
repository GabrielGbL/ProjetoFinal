using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Domain.Core.Repositories;
using ProjetoFinal.Domain.Model.Properties;
using ProjetoFinal.Infra.Data;


namespace ProjetoFinal.Infra.Repositories
{
    internal class PropertyRepository : Repository<Property, int>, IPropertyRepository
    {
        public PropertyRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
