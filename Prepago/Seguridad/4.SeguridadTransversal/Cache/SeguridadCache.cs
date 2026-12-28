using _4.SeguridadTransversal.Entidades.Diccionario;
using _4.SeguridadTransversal.Entidades.Enumerables;
using Microsoft.Extensions.Caching.Memory;

namespace _4.SeguridadTransversal.Entidades.Cache
{
    public class SeguridadCache(IMemoryCache _memoryCache) : ISeguridadCache
    {
        // Tiempo de vida predeterminado para cache (e.g., 5 minutos)
        private readonly TimeSpan defaultTimeCache = TimeSpan.FromMinutes(5);

        public string CreateKey(EnumLlavesCache key, params object[] args)
        {
            if (LlavesCache.LlavesCacheDiccionario.TryGetValue(key, out var llaveDicccionario))
            {
                return string.Format(llaveDicccionario!, args);
            }
            throw new KeyNotFoundException($"La llave de caché '{key}' no existe.");
        }

        public T? GetCache<T>(string key) where T : new()
        {
            _memoryCache.TryGetValue(key, out T? resultCache);
            return resultCache;
        }

        public void SetCache(string key, object valueCache)
        {
            if (!string.IsNullOrEmpty(key) && valueCache != null)
            {
                _memoryCache.Set(key, valueCache, TimeSpan.FromHours(74));
            }
        }
        public void ClearCache(string key)
        {
            _memoryCache.Remove(key);
        }
        /// <summary>
        /// Intenta obtener un parámetro de la caché. Si no existe o ha expirado, 
        /// llama a una función para obtener el valor de la fuente original y lo almacena.
        /// </summary>
        /// <param name="key">La clave del parámetro a consultar.</param>
        /// <param name="callback">Función asíncrona para obtener el valor si no está en caché.</param>
        /// <param name="duration">Tiempo de vida opcional para esta clave.</param>
        /// <returns>El valor del parámetro.</returns>
        public async Task<T?> GetOrCreateCachedValueAsync<T>(string key, Func<Task<T?>> callback, TimeSpan? duration = null)
        {
            T? result = await _memoryCache.GetOrCreateAsync(key, async entry =>
            {
                TimeSpan cacheDuration = duration ?? defaultTimeCache;
                entry.SetAbsoluteExpiration(cacheDuration);

                T? newValue = await callback();

                if (newValue is null)
                {
                    entry.SetAbsoluteExpiration(TimeSpan.FromSeconds(5));
                    return default;
                }

                return newValue;
            });

            return result;
        }
    }
}
