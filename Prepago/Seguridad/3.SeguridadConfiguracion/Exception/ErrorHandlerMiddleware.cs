using _4.SeguridadTransversal.Entidades;
using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Text;
using System.Text.Json;

namespace _3.SeguridadConfiguracion.Exception
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IAmazonCloudWatchLogs _cloudWatch;
        private readonly IConfiguration _configuration;

        public ErrorHandlerMiddleware(RequestDelegate next, IAmazonCloudWatchLogs cloudWatch, IConfiguration configuration)
        {
            _next = next;
            _cloudWatch = cloudWatch;
            _configuration = configuration;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (System.Exception error)
            {
                var response = context.Response;
                var customError = new RespuestaGeneral<string>
                {
                    Error = true,
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    Mensaje = error.Message,
                    Descripcion = "Contacte a servicio técnico"
                };

                response.ContentType = "application/json";
                response.StatusCode = customError.StatusCode;

                await WriteToCloudWatch(context, error);
                string result = JsonSerializer.Serialize(customError);
                await response.WriteAsync(result);
            }
        }

        private async Task WriteToCloudWatch(HttpContext context, System.Exception exception)
        {
            string idError = Guid.NewGuid().ToString();
            string logGroupName = "/ecs/taskDefinition_Seguridad2";
            string logStreamName = $"errors-{DateTime.UtcNow:yyyy-MM-dd}-{context.Request.Host.Value}";

            // Ensure Log Group exists
            var groups = await _cloudWatch.DescribeLogGroupsAsync(new DescribeLogGroupsRequest
            {
                LogGroupNamePrefix = logGroupName
            });

            if (!groups.LogGroups.Any(g => g.LogGroupName == logGroupName))
            {
                await _cloudWatch.CreateLogGroupAsync(new CreateLogGroupRequest
                {
                    LogGroupName = logGroupName
                });
            }

            // Ensure Log Stream exists
            var streams = await _cloudWatch.DescribeLogStreamsAsync(new DescribeLogStreamsRequest
            {
                LogGroupName = logGroupName,
                LogStreamNamePrefix = logStreamName
            });

            if (!streams.LogStreams.Any(s => s.LogStreamName == logStreamName))
            {
                await _cloudWatch.CreateLogStreamAsync(new CreateLogStreamRequest
                {
                    LogGroupName = logGroupName,
                    LogStreamName = logStreamName
                });
            }

            var logStream = streams.LogStreams.FirstOrDefault(s => s.LogStreamName == logStreamName);
            var token = logStream?.UploadSequenceToken;

            var sb = new StringBuilder();
            sb.AppendLine($"*** INICIO ERROR ID {idError} ***");
            sb.AppendLine($"IdError: {idError}");
            sb.AppendLine($"Host: {context.Request.Host}");
            sb.AppendLine($"Path: {context.Request.Path}");

            sb.AppendLine("Headers:");
            foreach (var h in context.Request.Headers)
                sb.AppendLine($"{h.Key}: {h.Value}");

            sb.AppendLine("Exception:");
            sb.AppendLine(exception.ToString());

            sb.AppendLine($"*** FIN ERROR ID {idError} ***");

            var logEvents = new List<InputLogEvent>
            {
                new()
                {
                    Message = sb.ToString(),
                    Timestamp = DateTime.UtcNow
                }
            };

            await _cloudWatch.PutLogEventsAsync(new PutLogEventsRequest
            {
                LogGroupName = logGroupName,
                LogStreamName = logStreamName,
                LogEvents = logEvents,
                SequenceToken = token
            });
        }
    }
}
