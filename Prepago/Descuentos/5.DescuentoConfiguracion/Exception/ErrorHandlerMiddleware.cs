using _6.DescuentoTransversal.Entidades;
using Microsoft.AspNetCore.Http;
using Serilog;
using System.Net;
using System.Text;
using System.Text.Json;

namespace _5.DescuentoConfiguracion.Exception 
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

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
                        WriteToLog(context, error);
                        break;
                }
                string result = JsonSerializer.Serialize(custonError);
                await response.WriteAsync(result);
            }
        }

        private static void WriteToLog(HttpContext context, System.Exception exception)
        {
            string idError = Guid.NewGuid().ToString();
            Log.Error(exception, $"Error no controlado - iderror: {idError}");

            StringBuilder detaError = new();
            detaError.AppendLine($"*** INICIO **********************{idError}**********************");
            detaError.AppendLine($"IdError: {idError}");
            if (context.Request.Host.HasValue)
            {
                detaError.AppendLine($"Host : {SanitizeForLog(context.Request.Host.Value)} ");
            }

            if (context.Request.PathBase.HasValue)
            {
                detaError.AppendLine($"PathBase: {SanitizeForLog(context.Request.PathBase.Value)} ");
            }
            detaError.AppendLine($"Path: {SanitizeForLog(context.Request.Path.Value)} ");


            if (context.Request.Headers != null)
            {
                detaError.AppendLine($"Headers: ");
                foreach (KeyValuePair<string, Microsoft.Extensions.Primitives.StringValues> h in context.Request.Headers)
                {
                    detaError.AppendLine($"  {SanitizeForLog(h.Key)} : {SanitizeForLog(h.Value.ToString())}  ");
                }
            }

            if (context.Request.Body != null && context.Request.Body.CanSeek && context.Request.Body.Length > 0)
            {
                if (context.Request.Body.Position > 0)
                {
                    context.Request.Body.Seek(0, SeekOrigin.Begin);
                }

                using StreamReader reader = new(context.Request.Body);
                string body = reader.ReadToEnd();
                detaError.AppendLine("Parametros Body: ");
                detaError.AppendLine(SanitizeForLog(body));
            }
            detaError.AppendLine($"*** FIN *********************{idError}* **********************");
            Log.Information(detaError.ToString());
        }

        private static string SanitizeForLog(string? input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            return input.Replace("\r", "_").Replace("\n", "_");
        }
    }
}