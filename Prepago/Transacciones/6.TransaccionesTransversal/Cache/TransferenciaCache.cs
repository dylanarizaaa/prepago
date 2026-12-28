using Microsoft.Extensions.Caching.Memory;

namespace _6.TransaccionesTransversal.Cache
{
    public class TransferenciaCache : ITransferenciaCache
    {
        // Tiempo de vida predeterminado para los parámetros (e.g., 5 minutos)
        private readonly TimeSpan hoursInCache = TimeSpan.FromHours(74);

        private readonly IMemoryCache _memoryCache;

        public TransferenciaCache(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public T? GetCache<T>(string key) where T : new()
        {
            _memoryCache.TryGetValue(key, out T? resultCache);    
            return resultCache;
        }

        public void SetCache(string key, object valueCache, TimeSpan? duration = null)
        {
            if (!string.IsNullOrEmpty(key) && valueCache != null)
            {
                TimeSpan durationCache = duration ?? hoursInCache;
                _memoryCache.Set(key, valueCache, durationCache);
            }
        }

        /// <summary>
        /// Intenta obtener un parámetro de la caché. Si no existe o ha expirado, 
        /// llama a una función para obtener el valor de la fuente original y lo almacena.
        /// </summary>
        /// <param name="key">La clave del parámetro a consultar.</param>
        /// <param name="callback">Función asíncrona para obtener el valor si no está en caché.</param>
        /// <param name="duration">Tiempo de vida opcional para esta clave.</param>
        /// <returns>El valor del parámetro.</returns>
        public async Task<T?> GetOrCreateCachedValueAsync<T>(string key,Func<string, Task<T?>> callback,TimeSpan? duration = null)
        {
            T? result = await _memoryCache.GetOrCreateAsync(key,async entry =>
                {
                    TimeSpan cacheDuration = duration ?? hoursInCache;
                    entry.SetAbsoluteExpiration(cacheDuration);

                    T? newValue = await callback(key);

                    if (newValue is null)
                    {
                        // Tiempo de expiración cuando la key es Null, por eg a los 5 segundo se borra del cache
                        entry.SetAbsoluteExpiration(TimeSpan.FromSeconds(5));
                        return default;
                    }

                    return newValue;
                });

            return result;
        }
    }
}
