using _3.TransaccionesNegocio;
using _3.TransaccionesNegocio.Interface;
using _3.TransaccionesNegocio.Negocio;
using _3.TransaccionesNegocio.Negocio.Interface;
using _4.TransaccionesDatos;
using _4.TransaccionesDatos.Datos;
using _4.TransaccionesDatos.Datos.Interface;
using _4.TransaccionesDatos.Interface;
using _6.TransaccionesTransversal.Integracion;
using _6.TransaccionesTransversal.Interface;
using _6.TransaccionesTransversal.Utilidades;
using Microsoft.Extensions.DependencyInjection;

namespace _5.TransaccionesConfiguracion.Singleton
{
    public static class AddSingleton
    {
        public static IServiceCollection CreateSingleton(this IServiceCollection services)
        {
            services.AddScoped<IRepositorio, Repositorio>();
            services.AddScoped<IRepositorioRecarga, RepositorioRecarga>();
            services.AddScoped<INegocio, Negocio>();
            services.AddScoped<IUtilidades, Utilidades>();
            services.AddScoped<IIntegraciones, Integraciones>();
            services.AddScoped<INegocioRecarga, NegocioRecarga>();
            services.AddScoped<INegocioNovasoft, NegocioNovasoft>();
            services.AddScoped<ITorreNotificacionService, TorreNotificacionService>();

            return services;
        }
    }
}
