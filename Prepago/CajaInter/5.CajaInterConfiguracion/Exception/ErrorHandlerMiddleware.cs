using _6.CajaInterTransversal.Entidades.Response;
using Microsoft.AspNetCore.Http;
using Serilog;
using System.Net;
using System.Text;
using System.Text.Json;

namespace _5.CajaInterConfiguracion.Exception
{
    public class ErrorHandlerMiddleware(RequestDelegate _next)
    {
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (System.Exception error)
            {
                HttpResponse response = context.Response;
                RespuestaGeneral<string> custonError = new();

                response.ContentType = "application/json";


                switch (error)
                {
                    case KeyNotFoundException e:
                        //Alertas de recursos no encontrados
                        response.StatusCode = (int)HttpStatusCode.NoContent;
                        custonError.StatusCode = (int)HttpStatusCode.NoContent;
                        custonError.Descripcion = e.Message;
                        custonError.Error = true;
                        break;
                    default:
                        // errores no controlados
                        response.StatusCode = (int)HttpStatusCode.InternalServerError;
                        custonError.StatusCode = (int)HttpStatusCode.InternalServerError;
                        custonError.Mensaje = error.Message;
                        custonError.Descripcion = "Contacte a servicio técnico";
                        custonError.Error = true;
                        break;
                }
                string result = JsonSerializer.Serialize(custonError);
                await response.WriteAsync(result);
            }
        }

    }
}