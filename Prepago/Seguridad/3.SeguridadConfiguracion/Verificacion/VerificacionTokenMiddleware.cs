using _4.SeguridadTransversal.Entidades;
using _4.SeguridadTransversal.Entidades.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using System.Net;
using System.Text.Json;

namespace _3.SeguridadConfiguracion.Verificacion
{
    public class VerificacionTokenMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IIntegraciones _integraciones;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public VerificacionTokenMiddleware(RequestDelegate next, IHttpContextAccessor httpContextAccessor, IIntegraciones integraciones)
        {
            _next = next;
            _httpContextAccessor = httpContextAccessor;
            _integraciones = integraciones;
        }

        /// <summary>
        /// Valida parametro para avanzar con los consumos
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public async Task Invoke(HttpContext context)
        {
            bool Avanzar = false;
            List<string> ControllersSalto = new() { "/api/Seguridad/Transacciones/ObtenerToken" };
            PathString ActionRequests = _httpContextAccessor.HttpContext.Request.Path;

            if (ControllersSalto.Contains(ActionRequests))
            {
                Avanzar = true;
            }
            else
            {
                IHeaderDictionary headers = _httpContextAccessor.HttpContext.Request.Headers;
                headers.TryGetValue("IdToken", out StringValues IdToken);
                try
                {
                    if (!string.IsNullOrEmpty(IdToken))
                    {
                        Avanzar = _integraciones.ValidateIdToken(IdToken).Result;
                    }
                }
                catch (System.Exception)
                {
                    Avanzar = false;
                }
            }

            //Permite identificar si avanza de proceso o finaliza
            if (Avanzar)
            {
                await _next(context);
            }
            else
            {
                HttpResponse response = context.Response;
                RespuestaGeneral<string> custonError = new();
                response.ContentType = "application/json";

                response.StatusCode = (int)HttpStatusCode.Unauthorized;
                custonError.StatusCode = (int)HttpStatusCode.Unauthorized;
                custonError.Error = true;
                custonError.Mensaje = "Error en la autenticación";
                string result = JsonSerializer.Serialize(custonError);
                await response.WriteAsync(result);
            }
        }
    }
}
