using Microsoft.Extensions.DependencyInjection;

namespace ProjetoFinal.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Exemplo: services.AddMediatR(typeof(CreatePropertyUseCase));
            return services;
        }
    }
}
