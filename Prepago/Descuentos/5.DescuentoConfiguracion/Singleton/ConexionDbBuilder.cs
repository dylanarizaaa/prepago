using _2.DescuentoContratoDatos.ModelosPrepago.Context;
using _6.DescuentoTransversal.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace _5.DescuentoConfiguracion.Singleton
{
    public static class ConexionDbBuilder
    {
        public static async Task ConfigurarConexionDbMysql(this IServiceCollection builder, IConfiguration configuration)
        {
            string nombreParametro = "ConexionPrepago";
            string connectionString = string.Empty;

            using (var scope = builder.BuildServiceProvider().CreateScope())
            {
                var parameterStoreService = scope.ServiceProvider.GetRequiredService<IAwsParameterStoreService>();
                using CancellationTokenSource cts = new(TimeSpan.FromSeconds(15));

                try
                {
                    Console.WriteLine("Intentando obtener conexión desde AWS Parameter Store...");
                    connectionString = await parameterStoreService.GetParameterAsync(nombreParametro, cts.Token);
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("[ADVERTENCIA] El tiempo de espera para conectar con AWS Parameter Store expiró.");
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
                connectionString = configuration.GetConnectionString(nombreParametro) ?? string.Empty;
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

        public static async Task ConfigurarConexionRedis(this IServiceCollection builder, IConfiguration configuration)
        {
            string nombreParametro = "/Redis/conexion_db_redis";
            string connectionString = string.Empty;

            using ServiceProvider serviceProvider = builder.BuildServiceProvider();
            using IServiceScope scope = serviceProvider.CreateScope();

            IAwsParameterStoreService parameterStoreService = scope.ServiceProvider.GetRequiredService<IAwsParameterStoreService>();
            using CancellationTokenSource cts = new(TimeSpan.FromSeconds(15));

            try
            {
                Console.WriteLine("Intentando obtener conexión de Redis desde AWS Parameter Store...");
                connectionString = await parameterStoreService.GetParameterAsync(nombreParametro, cts.Token);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("[ADVERTENCIA] El tiempo de espera para conectar con AWS Parameter Store expiró (Redis).");
            }
            catch (System.Exception ex)
            {
                Console.WriteLine($"[ADVERTENCIA] Error al conectar con AWS para Redis: {ex.Message}");
            }

#if DEBUG
            if (string.IsNullOrEmpty(connectionString))
            {
                Console.WriteLine("AWS no disponible. Usando fallback: appsettings.json (ConexionRedis)");
                connectionString = configuration.GetConnectionString("ConexionRedis") ?? string.Empty;
            }
#endif

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException(
                    "CRÍTICO: No se pudo obtener la cadena de conexión de Redis ni de AWS ni de la configuración local.");
            }

            try
            {
                IUtilidades utilidades = scope.ServiceProvider.GetRequiredService<IUtilidades>();
                IConnectionMultiplexer multiplexer = ConnectionMultiplexer.Connect(utilidades.Decrypt(connectionString));
                builder.AddSingleton(multiplexer);
                Console.WriteLine("Conexión a Redis establecida y registrada como Singleton con éxito.");
            }
            catch (System.Exception ex)
            {
                throw new InvalidOperationException($"CRÍTICO: Falló la conexión inicial a Redis. Verifica tu cadena de conexión. Detalles: {ex.Message}", ex);
            }
        }
    }
}