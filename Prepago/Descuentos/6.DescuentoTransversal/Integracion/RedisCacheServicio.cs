using _6.DescuentoTransversal.Interface;
using StackExchange.Redis;
using System.Text.Json;

namespace _6.DescuentoTransversal.Integracion
{
    public class RedisCacheServicio(IConnectionMultiplexer _conexionRedis) : IRedisCacheServicio
    {
        public async Task GuardarDatos<T>(string llave, T datos, TimeSpan tiempoExpiracion)
        {
            try
            {
                IDatabase baseDatos = _conexionRedis.GetDatabase();
                string jsonDatos = JsonSerializer.Serialize(datos);
                await baseDatos.StringSetAsync(llave, jsonDatos, tiempoExpiracion);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Advertencia Caché - Guardar] Error al escribir en Redis (Llave: {llave}): {ex.Message}");
            }
        }

        public async Task<T?> ObtenerDatos<T>(string llave)
        {
            try
            {
                IDatabase baseDatos = _conexionRedis.GetDatabase();
                RedisValue valorCache = await baseDatos.StringGetAsync(llave);

                if (!valorCache.HasValue || valorCache.IsNullOrEmpty)
                {
                    return default;
                }

                string jsonRecuperado = valorCache.ToString();
                return JsonSerializer.Deserialize<T>(jsonRecuperado);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Advertencia Caché - Obtener] Error al leer en Redis (Llave: {llave}): {ex.Message}");
                return default;
            }
        }
    }
}
