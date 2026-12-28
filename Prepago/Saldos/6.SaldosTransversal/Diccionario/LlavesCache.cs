using _6.SaldosTransversal.Enumerables;

namespace _6.SaldosTransversal.Diccionario
{
    public class LlavesCache
    {
        public static readonly IReadOnlyDictionary<EnumLlavesCache, string?> LlavesCacheDiccionario = new Dictionary<EnumLlavesCache, string?>() {
        { EnumLlavesCache.TokenKeycloak, "Token:{0}" },
    };
    }
}
