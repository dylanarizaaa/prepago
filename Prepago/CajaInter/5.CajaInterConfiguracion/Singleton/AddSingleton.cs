using _3.CajaInterNegocio;
using _3.CajaInterNegocio.Interface;
using _4.CajaInterDatos;
using _4.CajaInterDatos.Interface;
using _6.CajaInterTransversal.Cache;
using _6.CajaInterTransversal.Entidades.Configuracion;
using _6.CajaInterTransversal.Integracion;
using _6.CajaInterTransversal.Integracion.AWS;
using _6.CajaInterTransversal.Integracion.Excel;
using _6.CajaInterTransversal.Interface;
using _6.CajaInterTransversal.Reportes;
using _6.CajaInterTransversal.Utilidades;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace _5.CajaInterConfiguracion.Singleton
{
    public static class AddSingleton
    {
        public static IServiceCollection CreateSingleton(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AlmacenamientoArchivosSettings>(configuration.GetSection("AlmacenamientoArchivos"));

            services.AddScoped<IRepositorio, Repositorio>();
            services.AddScoped<IRepositorioInformes, RepositorioInformes>();
            services.AddScoped<INegocio, Negocio>();
            services.AddScoped<INegocioInformes, NegocioInformes>();
            services.AddScoped<IUtilidades, Utilidades>();
            services.AddScoped<IIntegraciones, Integraciones>();
            services.AddScoped<IAwsParameterStoreService, AwsParameterStoreService>();
            services.AddScoped<IAwsServicio, AwsServicio>();
            services.AddScoped<IServicioExcel, ServicioExcel>();
            services.AddScoped<IExcelReporte, ExcelReporte>();
            services.AddScoped<IReportesInformes, ReportesInformes>();
            services.AddScoped<IServicioCorreoUsuario, ServicioCorreoUsuario>();

            services.AddSingleton<ICajaInterCache, CajaInterCache>();

            return services;
        }
    }
}
