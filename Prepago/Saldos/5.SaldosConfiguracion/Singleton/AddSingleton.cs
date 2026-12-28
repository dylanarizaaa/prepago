using _3.SaldosNegocio;
using _3.SaldosNegocio.Interface;
using _4.SaldosDatos;
using _4.SaldosDatos.Interface;
using _6.SaldosTransversal.Reportes;
using _6.SaldosTransversal.Utilidades;
using Microsoft.Extensions.DependencyInjection;

namespace _5.SaldosConfiguracion.Singleton
{
    public static class AddSingleton
    {
        public static IServiceCollection CreateSingleton(this IServiceCollection services)
        {
            services.AddScoped<IRepositorio, Repositorio>();
            services.AddScoped<INegocio, Negocio>();
            services.AddScoped<IUtilidades, Utilidades>();
            services.AddScoped<IReportes, Reportes>();
            return services;
        }
    }
}
