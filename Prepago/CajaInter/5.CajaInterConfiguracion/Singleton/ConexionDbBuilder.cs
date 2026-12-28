using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using _6.CajaInterTransversal.Integracion;
using _2.CajaInterContratosDatos.ModelosPrepago.Context;

namespace _5.CajaInterConfiguracion.Singleton
{
    public static class ConexionDbBuilder
    {
        public static async Task ConfigurarConexionDbMysql(this IServiceCollection builder, IConfiguration configuration)
        {
            string nombreParametro = "ConexionPrepago";
            string connectionString = string.Empty;

            using (IServiceScope scope = builder.BuildServiceProvider().CreateScope())
            {
                IAwsParameterStoreService parameterStoreService = scope.ServiceProvider.GetRequiredService<IAwsParameterStoreService>();

                CancellationTokenSource cts = new(TimeSpan.FromSeconds(5));

                try
                {
                    Console.WriteLine("Intentando obtener conexión desde AWS Parameter Store...");
                    connectionString = await Task.Run(() => parameterStoreService.GetParameterAsync(nombreParametro)).WaitAsync(TimeSpan.FromSeconds(5));
                }
                catch (System.Exception ex)
                {
                    Console.WriteLine($"[ADVERTENCIA] Error al conectar con AWS: {ex.Message}");
                }
            }

#if DEBUG
            if (string.IsNullOrEmpty(connectionString))
            {
                Console.WriteLine("AWS no disponible. Usando fallback: appsettings.json (ConexionPrepago)");
                connectionString = configuration.GetConnectionString(nombreParametro);
            }
#endif

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException(
                    "CRÍTICO: No se pudo obtener la cadena de conexión ni de AWS ni de la configuración local.");
            }

            builder.AddDbContext<PrepagoContext>(options =>
            {
                options.UseMySQL(connectionString);
            });
        }
    }
}