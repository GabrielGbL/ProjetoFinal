using ProjetoFinal.Infra.Data;
using ProjetoFinal.Infra;
using ProjetoFinal.Infra.Repositories;
using ProjetoFinal.Infra.UOW;

using ProjetoFinal.Domain.Core;
using ProjetoFinal.Domain.Core.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;


namespace ProjetoFinal.Infra
{

    public static class DependencyInjection
    {
        public static IServiceCollection AddInfra(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("Server=DESKTOP-7U41K34\\SQLEXPRESS;Database=ProjetoFinal;Integrated Security=True")));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Repositórios
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IPropertyRepository, PropertyRepository>();
            // Adicione outros aqui
                
            return services;
        }

    }
}
