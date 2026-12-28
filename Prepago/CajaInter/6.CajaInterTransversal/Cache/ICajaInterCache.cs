
using _6.CajaInterTransversal.Enumerables;

namespace _6.CajaInterTransversal.Cache
{
    public interface ICajaInterCache
    {
        T? GetCache<T>(string key) where T : new();
        string CreateKey(EnumLlavesCache key, params object[] args);
        public Task<T?> GetOrCreateCachedValueAsync<T>(string key, Func<Task<T?>> callback, TimeSpan? duration = null);
        void SetCache(string key, object valueCache);
        void ClearCache(string key);
    }
}
