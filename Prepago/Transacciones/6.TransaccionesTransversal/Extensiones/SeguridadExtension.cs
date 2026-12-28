using _6.TransaccionesTransversal.Entidades;
using IntegracionSeguridadKeycloak.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace _6.TransaccionesTransversal.Extensiones
{
    public static class SeguridadExtension
    {
        public static IServiceCollection AddSeguridadKeycloak(this IServiceCollection services, AppConfiguracion config)
        {
            KeycloakSettings keycloakSettings = new()
            {
                Authority = config.KeycloakAuthority,
                Audience = config.KeycloakAudience,
                RequireHttps = config.KeycloakRequireHttps,
                ValidateAudience = false,
                RequiredRoles = ""
            };

            services.AddKeycloakSecurity(keycloakSettings);

            var servicioNuget = services.FirstOrDefault(d => d.ImplementationType != null && d.ImplementationType.Name == "PermisosManejador");
            if (servicioNuget != null)
            {
                services.Remove(servicioNuget);
            }

            services.AddAuthorization(options =>
            {
                var politicaGlobal = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .AddAuthenticationSchemes("Bearer")
                    .Build();
                options.FallbackPolicy = politicaGlobal;
            });

            return services;
        }
    }
}
