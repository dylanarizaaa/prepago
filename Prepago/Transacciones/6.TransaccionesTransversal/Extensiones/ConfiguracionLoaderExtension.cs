using _6.TransaccionesTransversal.Entidades;
using IntegracionSeguridadKeycloak.Core.Shared.Seguridad;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace _6.TransaccionesTransversal.Extensiones
{
    public static class ConfiguracionLoaderExtension
    {
        public static AppConfiguracion AddAppConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            var keycloakSection = configuration.GetSection("Keycloak");

            AppConfiguracion appConfig = new()
            {
                KeycloakAuthority = keycloakSection["Authority"] ?? throw new ArgumentNullException("Keycloak:Authority"),
                KeycloakAudience = keycloakSection["Audience"] ?? throw new ArgumentNullException("Keycloak:Audience"),
                KeycloakRequireHttps = bool.TryParse(keycloakSection["RequireHttpsMetadata"], out var https) ? https : false,
                RequiredScope = keycloakSection["RequiredScope"] ?? "interpay",
                LLAVE_CIFRADA = Encripcion.Base64Decode(keycloakSection["LlaveCifrada"] ?? throw new ArgumentNullException("Keycloak:LlaveCifrada")),
                PDB = Encripcion.Base64Decode(keycloakSection["Pdb"] ?? throw new ArgumentNullException("Keycloak:Pdb")),
                OtelLogsEndpoint = keycloakSection["OtelLogsEndpoint"],
                DYNATRACE = keycloakSection["Dynatrace"] ?? "dev/ExporterDynatrace",
            };

            services.AddSingleton(appConfig);
            return appConfig;
        }
    }
}
