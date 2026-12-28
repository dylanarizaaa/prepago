using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;
using Microsoft.AspNetCore.Http;

namespace _5.TransaccionesConfiguracion.Exception
{
    public class CloudWatchLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IAmazonCloudWatchLogs _cloudWatchLogsClient;
        private readonly string _logGroupName;
        private readonly string _logStreamPrefix;

        public CloudWatchLoggingMiddleware(RequestDelegate next, IAmazonCloudWatchLogs cloudWatchLogsClient)
        {
            _next = next;
            _cloudWatchLogsClient = cloudWatchLogsClient;

            // Asignamos el Log Group y el prefijo de stream directamente.
            _logGroupName = "/ecs/taskDefinition_Transacciones2";
            _logStreamPrefix = "ecs";
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (System.Exception ex)
            {
                // Registra la excepción en CloudWatch.
                await LogExceptionToCloudWatchAsync(ex, context);

                // Retorna una respuesta de error genérica al cliente.
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsync("{\"error\": \"Ocurrió un error interno en el servidor.\"}");
            }
        }

        private async Task LogExceptionToCloudWatchAsync(System.Exception ex, HttpContext context)
        {
            var logEvent = new InputLogEvent
            {
                Timestamp = DateTime.UtcNow,
                Message = $"[ERROR] - Request: {ex.Source} | Path: {context.Request.Path} | Mensaje: {ex.Message} | StackTrace: {ex.StackTrace}"
            };

            var putLogEventsRequest = new PutLogEventsRequest
            {
                LogGroupName = _logGroupName,
                LogStreamName = $"{_logStreamPrefix}/{Environment.GetEnvironmentVariable("HOSTNAME")}", // O "ecs"
                LogEvents = new List<InputLogEvent> { logEvent }
            };

            // En un entorno de producción, se recomienda crear el log group y stream
            // en el momento del despliegue para evitar errores.
            try
            {
                await _cloudWatchLogsClient.PutLogEventsAsync(putLogEventsRequest);
            }
            catch (System.Exception logEx)
            {
                Console.WriteLine($"Error al enviar logs a CloudWatch: {logEx.Message}");
            }
        }
    }
}
