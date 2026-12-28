using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Entidades
{
    public class AppConfiguracion
    {
        public string KeycloakAuthority { get; set; } = string.Empty;
        public string KeycloakAudience { get; set; } = string.Empty;
        public bool KeycloakRequireHttps { get; set; } = true;
        public string RequiredScope { get; set; } = string.Empty;
        public string RequiredRoles { get; set; } = string.Empty;
        public string? LLAVE_CIFRADA { get; set; }
        public string? PDB { get; set; }
        public string? OtelLogsEndpoint { get; set; }
        public string? DYNATRACE { get; set; }
    }
}
