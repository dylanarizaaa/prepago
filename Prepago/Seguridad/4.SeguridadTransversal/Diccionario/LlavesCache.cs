using _4.SeguridadTransversal.Entidades.Enumerables;

namespace _4.SeguridadTransversal.Entidades.Diccionario
{
    public class LlavesCache
    {
        public static readonly IReadOnlyDictionary<EnumLlavesCache, string?> LlavesCacheDiccionario = new Dictionary<EnumLlavesCache, string?>() {
            { EnumLlavesCache.LlaveLogin, "Llave:{0}" },
            { EnumLlavesCache.TokenKeycloak, "Token:{0}" }
        };
    }
}
