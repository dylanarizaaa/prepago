using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace _6.TransaccionesTransversal.Seguridad
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class ValidarRolPorMetodoAttribute(string _prefijoRol) : Attribute, IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext contexto)
        {
            bool tieneAccesoAnonimo = contexto.ActionDescriptor.EndpointMetadata
                .Any(metadato => metadato.GetType() == typeof(AllowAnonymousAttribute));

            if (tieneAccesoAnonimo)
            {
                return;
            }

            string verboHttp = contexto.HttpContext.Request.Method;

            string sufijoRequerido = string.Equals(verboHttp, "GET", StringComparison.OrdinalIgnoreCase)
                                     ? ".Lectura"
                                     : ".Escritura";

            string rolExacto = $"{_prefijoRol}{sufijoRequerido}";

            bool tieneElRolRequerido = contexto.HttpContext.User.IsInRole(rolExacto);

            if (!tieneElRolRequerido)
            {
                contexto.Result = new ForbidResult();
            }

            await Task.CompletedTask;
        }
    }
}
