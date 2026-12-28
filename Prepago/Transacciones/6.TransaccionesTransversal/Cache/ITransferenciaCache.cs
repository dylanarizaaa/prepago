
namespace _6.TransaccionesTransversal.Cache
{
    public interface ITransferenciaCache
    {
        T? GetCache<T>(string key) where T : new();
        public Task<T?> GetOrCreateCachedValueAsync<T>(string key, Func<string, Task<T?>> callback, TimeSpan? duration = null);
        void SetCache(string key, object valueCache, TimeSpan? duration);

    }
}
