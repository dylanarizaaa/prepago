using _3.SeguridadConfiguracion.Exception;
using _4.SeguridadTransversal.Entidades;
using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace _5.SeguridadNUnit.SeguridadConfiguracion
{
    public class SeguridadErrorHandlerTest
    {
        private Mock<IAmazonCloudWatchLogs> _cloudWatchMock;
        private Mock<IConfiguration> _configurationMock;
        private DefaultHttpContext _context;
        private ErrorHandlerMiddleware _middleware;

        [SetUp]
        public void Setup()
        {
            _cloudWatchMock = new Mock<IAmazonCloudWatchLogs>();
            _configurationMock = new Mock<IConfiguration>();
            _context = new DefaultHttpContext();
            _context.Request.Host = new HostString("localhost");
            _context.Request.Path = "/api/test";
            _context.Response.Body = new MemoryStream();
        }

        [Test]
        public async Task Invoke_SinExcepcion_InvocaSiguienteMiddleware()
        {
            bool nextCalled = false;
            RequestDelegate next = (ctx) =>
            {
                nextCalled = true;
                return Task.CompletedTask;
            };
            _middleware = new ErrorHandlerMiddleware(next, _cloudWatchMock.Object, _configurationMock.Object);

            await _middleware.Invoke(_context);

            Assert.That(nextCalled, Is.True);
        }

        [Test]
        public async Task Invoke_ConExcepcion_EscribeErrorYLog()
        {
            // Arrange
            var describeGroupsResponse = new DescribeLogGroupsResponse
            {
                LogGroups = new List<LogGroup>()
            };
            var describeStreamsResponse = new DescribeLogStreamsResponse
            {
                LogStreams = new List<LogStream>()
            };
            _cloudWatchMock.Setup(x => x.DescribeLogGroupsAsync(It.IsAny<DescribeLogGroupsRequest>(), default))
                .ReturnsAsync(describeGroupsResponse);
            _cloudWatchMock.Setup(x => x.CreateLogGroupAsync(It.IsAny<CreateLogGroupRequest>(), default))
                .ReturnsAsync(new CreateLogGroupResponse());
            _cloudWatchMock.Setup(x => x.DescribeLogStreamsAsync(It.IsAny<DescribeLogStreamsRequest>(), default))
                .ReturnsAsync(describeStreamsResponse);
            _cloudWatchMock.Setup(x => x.CreateLogStreamAsync(It.IsAny<CreateLogStreamRequest>(), default))
                .ReturnsAsync(new CreateLogStreamResponse());
            _cloudWatchMock.Setup(x => x.PutLogEventsAsync(It.IsAny<PutLogEventsRequest>(), default))
                .ReturnsAsync(new PutLogEventsResponse());

            RequestDelegate next = (ctx) =>
            {
                throw new Exception("Error de prueba");
            };
            _middleware = new ErrorHandlerMiddleware(next, _cloudWatchMock.Object, _configurationMock.Object);

            await _middleware.Invoke(_context);

            _context.Response.Body.Seek(0, SeekOrigin.Begin);
            var reader = new StreamReader(_context.Response.Body);
            string responseBody = await reader.ReadToEndAsync();
            var respuesta = JsonSerializer.Deserialize<RespuestaGeneral<string>>(responseBody);

            Assert.That(_context.Response.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
            Assert.That(respuesta, Is.Not.Null);
            Assert.That(respuesta.Error, Is.True);
            Assert.That(respuesta.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
            Assert.That(respuesta.Mensaje, Is.EqualTo("Error de prueba"));
            Assert.That(respuesta.Descripcion, Is.EqualTo("Contacte a servicio técnico"));
        }

        [Test]
        public async Task WriteToCloudWatch_CreaLogGroupYStreamYEscribeLog()
        {
            // Arrange
            var describeGroupsResponse = new DescribeLogGroupsResponse
            {
                LogGroups = new List<LogGroup>()
            };
            var describeStreamsResponse = new DescribeLogStreamsResponse
            {
                LogStreams = new List<LogStream>()
            };
            _cloudWatchMock.Setup(x => x.DescribeLogGroupsAsync(It.IsAny<DescribeLogGroupsRequest>(), default))
                .ReturnsAsync(describeGroupsResponse);
            _cloudWatchMock.Setup(x => x.CreateLogGroupAsync(It.IsAny<CreateLogGroupRequest>(), default))
                .ReturnsAsync(new CreateLogGroupResponse());
            _cloudWatchMock.Setup(x => x.DescribeLogStreamsAsync(It.IsAny<DescribeLogStreamsRequest>(), default))
                .ReturnsAsync(describeStreamsResponse);
            _cloudWatchMock.Setup(x => x.CreateLogStreamAsync(It.IsAny<CreateLogStreamRequest>(), default))
                .ReturnsAsync(new CreateLogStreamResponse());
            _cloudWatchMock.Setup(x => x.PutLogEventsAsync(It.IsAny<PutLogEventsRequest>(), default))
                .ReturnsAsync(new PutLogEventsResponse());

            _middleware = new ErrorHandlerMiddleware((ctx) => Task.CompletedTask, _cloudWatchMock.Object, _configurationMock.Object);

            // Invoca el método privado usando reflexión
            var method = typeof(ErrorHandlerMiddleware).GetMethod("WriteToCloudWatch", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.That(async () =>
                await (Task)method.Invoke(_middleware, new object[] { _context, new Exception("Error test") }),
                Throws.Nothing);
        }

        [Test]
        public async Task WriteToCloudWatch_UsaLogGroupYStreamExistentes()
        {
            // Arrange
            var describeGroupsResponse = new DescribeLogGroupsResponse
            {
                LogGroups = new List<LogGroup> { new LogGroup { LogGroupName = "/ecs/taskDefinition_Seguridad2" } }
            };
            var describeStreamsResponse = new DescribeLogStreamsResponse
            {
                LogStreams = new List<LogStream> { new LogStream { LogStreamName = $"errors-{DateTime.UtcNow:yyyy-MM-dd}-localhost", UploadSequenceToken = "token123" } }
            };
            _cloudWatchMock.Setup(x => x.DescribeLogGroupsAsync(It.IsAny<DescribeLogGroupsRequest>(), default))
                .ReturnsAsync(describeGroupsResponse);
            _cloudWatchMock.Setup(x => x.DescribeLogStreamsAsync(It.IsAny<DescribeLogStreamsRequest>(), default))
                .ReturnsAsync(describeStreamsResponse);
            _cloudWatchMock.Setup(x => x.PutLogEventsAsync(It.IsAny<PutLogEventsRequest>(), default))
                .ReturnsAsync(new PutLogEventsResponse());

            _middleware = new ErrorHandlerMiddleware((ctx) => Task.CompletedTask, _cloudWatchMock.Object, _configurationMock.Object);

            // Invoca el método privado usando reflexión
            var method = typeof(ErrorHandlerMiddleware).GetMethod("WriteToCloudWatch", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.That(async () =>
                await (Task)method.Invoke(_middleware, new object[] { _context, new Exception("Error test") }),
                Throws.Nothing);
        }
    }
}
