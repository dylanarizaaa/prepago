using _5.DescuentoConfiguracion.Exception;
using _6.DescuentoTransversal.Entidades;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace _7.DescuentoNUnit.DescuentoConfiguracion
{
    public class DescuentoErrorHandlerTest
    {
        [SetUp]
        public void Setup()
        {
            // No se requiere setup global
        }

        [Test]
        public async Task Invoke_SinExcepcion_InvocaSiguienteMiddleware()
        {
            var context = new DefaultHttpContext();
            bool nextCalled = false;
            RequestDelegate next = (ctx) =>
            {
                nextCalled = true;
                return Task.CompletedTask;
            };
            var middleware = new ErrorHandlerMiddleware(next);

            await middleware.Invoke(context);

            Assert.That(nextCalled, Is.True);
        }

        [Test]
        public async Task Invoke_KeyNotFoundException_RetornaNoContent()
        {
            var context = new DefaultHttpContext();
            var responseStream = new MemoryStream();
            context.Response.Body = responseStream;

            RequestDelegate next = (ctx) =>
            {
                throw new KeyNotFoundException("No encontrado");
            };
            var middleware = new ErrorHandlerMiddleware(next);

            await middleware.Invoke(context);

            responseStream.Seek(0, SeekOrigin.Begin);
            var reader = new StreamReader(responseStream);
            string responseBody = await reader.ReadToEndAsync();
            var respuesta = JsonSerializer.Deserialize<RespuestaGeneral<string>>(responseBody);

            Assert.That(context.Response.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
            Assert.That(respuesta, Is.Not.Null);
            Assert.That(respuesta.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
            Assert.That(respuesta.Error, Is.True);
            Assert.That(respuesta.Descripcion, Is.EqualTo("No encontrado"));
        }

        [Test]
        public async Task Invoke_Exception_RetornaInternalServerError()
        {
            var context = new DefaultHttpContext();
            var responseStream = new MemoryStream();
            context.Response.Body = responseStream;

            RequestDelegate next = (ctx) =>
            {
                throw new Exception("Error interno");
            };
            var middleware = new ErrorHandlerMiddleware(next);

            await middleware.Invoke(context);

            responseStream.Seek(0, SeekOrigin.Begin);
            var reader = new StreamReader(responseStream);
            string responseBody = await reader.ReadToEndAsync();
            var respuesta = JsonSerializer.Deserialize<RespuestaGeneral<string>>(responseBody);

            Assert.That(context.Response.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
            Assert.That(respuesta, Is.Not.Null);
            Assert.That(respuesta.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
            Assert.That(respuesta.Error, Is.True);
            Assert.That(respuesta.Mensaje, Is.EqualTo("Error interno"));
            Assert.That(respuesta.Descripcion, Is.EqualTo("Contacte a servicio técnico"));
        }

        [Test]
        public void WriteToLog_ConHeadersYBody_NoLanzaExcepcion()
        {
            var context = new DefaultHttpContext();
            context.Request.Host = new HostString("localhost");
            context.Request.Path = "/api/test";
            context.Request.PathBase = "/api";
            context.Request.Headers["TestHeader"] = new StringValues("HeaderValue");

            var bodyString = "param1=valor1&param2=valor2";
            var bodyBytes = Encoding.UTF8.GetBytes(bodyString);
            context.Request.Body = new MemoryStream(bodyBytes);
            context.Request.Body.Seek(0, SeekOrigin.Begin);

            var ex = new Exception("Error de prueba");

            Assert.That(() => InvokeWriteToLog(context, ex), Throws.Nothing);
        }

        [Test]
        public void WriteToLog_SinHeadersYBody_NoLanzaExcepcion()
        {
            var context = new DefaultHttpContext();
            context.Request.Host = new HostString();
            context.Request.Path = "/api/test";
            context.Request.PathBase = "";
            context.Request.Headers.Clear();
            context.Request.Body = new MemoryStream();

            var ex = new Exception("Error de prueba");

            Assert.That(() => InvokeWriteToLog(context, ex), Throws.Nothing);
        }

        // Método auxiliar para invocar el método privado WriteToLog usando reflexión
        private void InvokeWriteToLog(HttpContext context, Exception ex)
        {
            var method = typeof(ErrorHandlerMiddleware).GetMethod("WriteToLog", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            method.Invoke(null, new object[] { context, ex });
        }
    }
}
