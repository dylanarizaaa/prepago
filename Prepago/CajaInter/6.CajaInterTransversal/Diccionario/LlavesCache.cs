using _6.CajaInterTransversal.Enumerables;

namespace _6.CajaInterTransversal.Diccionario;

public class LlavesCache
    {
        public static readonly IReadOnlyDictionary<EnumLlavesCache, string?> LlavesCacheDiccionario = new Dictionary<EnumLlavesCache, string?>() {
            { EnumLlavesCache.DescuentoUsuario, "Descuento:{0}:{1}:{2}" },
            { EnumLlavesCache.InformacionUsuario, "InformacionUsuario:{0}:{1}:{2}" },
            { EnumLlavesCache.TokenKeycloak, "Token:{0}" },
            { EnumLlavesCache.ParametrosAwsKms, "KmsParameterStore:{0}" }
        };
    }

