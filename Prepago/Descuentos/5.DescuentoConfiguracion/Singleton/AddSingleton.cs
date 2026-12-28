using _3.DescuentoNegocio;
using _3.DescuentoNegocio.Interface;
using _4.DescuentoDatos;
using _4.DescuentoDatos.Interface;
using _6.DescuentoTransversal.Integracion;
using _6.DescuentoTransversal.Interface;
using _6.DescuentoTransversal.Utilidades;
using Microsoft.Extensions.DependencyInjection;

namespace _5.DescuentoConfiguracion.Singleton
{
    public static class AddSingleton
    {
        public static IServiceCollection CreateSingleton(this IServiceCollection services)
        {
            services.AddScoped<IRepositorio, Repositorio>();
            services.AddScoped<INegocio, Negocio>();
            services.AddScoped<INegocioProcesamientoAutomatico, NegocioProcesamientoAutomatico>();
            services.AddScoped<IIntegraciones, Integraciones>();
            services.AddScoped<IUtilidades, Utilidades>();
            services.AddScoped<IRedisCacheServicio, RedisCacheServicio>();
            return services;
        }
    }
}
