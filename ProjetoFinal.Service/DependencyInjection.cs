using Microsoft.Extensions.DependencyInjection;
using ProjetoFinal.Service.Implementations;
using ProjetoFinal.Application.Interfaces;
using System.Runtime.CompilerServices;




namespace ProjetoFinal.Service
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IPropertyService, PropertyService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            return services;

        }
    }
}
