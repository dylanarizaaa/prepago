using _6.DescuentoTransversal.Enumerables;

namespace _6.DescuentoTransversal.Diccionario
{
    public class LlavesCache
    {
        public static readonly IReadOnlyDictionary<EnumLlavesCache, string?> LlavesCacheDiccionario = new Dictionary<EnumLlavesCache, string?>() {
            { EnumLlavesCache.DescuentoUsuario, "Descuento:{0}:{1}:{2}" },
            { EnumLlavesCache.InformacionUsuario, "InformacionUsuario:{0}:{1}:{2}" },
            { EnumLlavesCache.TokenKeycloak, "Token:{0}" },
            { EnumLlavesCache.RedisCache, "TiempoCacheRedis:{0}" },
            { EnumLlavesCache.ProyeccionBeneficioUsuario, "ProyeccionBeneficio:{0}:{1}:{2}" }
        };
    }
}
