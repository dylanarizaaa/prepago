using _6.SaldosTransversal.Enumerables;

namespace _6.SaldosTransversal.Cache
{
    public interface ISaldosCache
    {
        T? GetCache<T>(string key) where T : new();
        string CreateKey(EnumLlavesCache key, params object[] args);
        public Task<T?> GetOrCreateCachedValueAsync<T>(string key, Func<Task<T?>> callback, TimeSpan? duration = null);
        void SetCache(string key, object valueCache);
        void ClearCache(string key);
    }
}
