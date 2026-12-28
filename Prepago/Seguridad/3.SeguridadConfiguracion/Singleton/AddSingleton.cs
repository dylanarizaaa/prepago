using _2.SeguridadNegocio;
using _2.SeguridadNegocio.Interface;
using _4.SeguridadTransversal.Entidades.Interface;
using _4.SeguridadTransversal.Entidades.Utilidades;
using Microsoft.Extensions.DependencyInjection;

namespace _3.SeguridadConfiguracion.Singleton
{
    public static class AddSingleton
    {
        public static IServiceCollection CreateSingleton(this IServiceCollection services)
        {
            services.AddSingleton<IIntegraciones, Integraciones>();
            services.AddScoped<INegocio, Negocio>();
            services.AddScoped<INegocioDescuento, NegocioDescuento>();

            return services;
        }
    }
}
