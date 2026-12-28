using _5.TransaccionesConfiguracion.Exception;
using _6.TransaccionesTransversal.Entidades;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace _7.TransaccionesNUnit.TransaccionesConfiguracion
{
    public class TransaccionesErrorHandlerTest
    {
        [Test]
        public async Task Invoke_SinExcepcion_InvocaNext()
        {
            bool nextCalled = false;
            RequestDelegate next = (ctx) =>
            {
                nextCalled = true;
                return Task.CompletedTask;
            };
            var middleware = new ErrorHandlerMiddleware(next);
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            await middleware.Invoke(context);

            Assert.That(nextCalled, Is.True);
        }

        [Test]
        public async Task Invoke_KeyNotFoundException_RetornaNoContent()
        {
            RequestDelegate next = (ctx) => throw new KeyNotFoundException("No encontrado");
            var middleware = new ErrorHandlerMiddleware(next);
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            await middleware.Invoke(context);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var reader = new StreamReader(context.Response.Body);
            string responseBody = await reader.ReadToEndAsync();
            var respuesta = JsonSerializer.Deserialize<RespuestaGeneral<string>>(responseBody);

            Assert.That(context.Response.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
            Assert.That(respuesta, Is.Not.Null);
            Assert.That(respuesta.Error, Is.True);
            Assert.That(respuesta.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
            Assert.That(respuesta.Descripcion, Is.EqualTo("No encontrado"));
        }

        [Test]
        public async Task Invoke_OtraExcepcion_RetornaInternalServerError()
        {
            RequestDelegate next = (ctx) => throw new Exception("Error grave");
            var middleware = new ErrorHandlerMiddleware(next);
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            await middleware.Invoke(context);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var reader = new StreamReader(context.Response.Body);
            string responseBody = await reader.ReadToEndAsync();
            var respuesta = JsonSerializer.Deserialize<RespuestaGeneral<string>>(responseBody);

            Assert.That(context.Response.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
            Assert.That(respuesta, Is.Not.Null);
            Assert.That(respuesta.Error, Is.True);
            Assert.That(respuesta.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
            Assert.That(respuesta.Mensaje, Is.EqualTo("Error grave"));
            Assert.That(respuesta.Descripcion, Is.EqualTo("Contacte a servicio técnico"));
        }

        [Test]
        public void WriteToLog_ConHeadersYBody()
        {
            var context = new DefaultHttpContext();
            context.Request.Host = new HostString("localhost");
            context.Request.PathBase = "/api";
            context.Request.Path = "/api/test";
            context.Request.Headers["TestHeader"] = new StringValues("HeaderValue");
            var bodyString = "body content";
            var bodyBytes = Encoding.UTF8.GetBytes(bodyString);
            context.Request.Body = new MemoryStream(bodyBytes);
            context.Request.Body.Seek(0, SeekOrigin.Begin);

            Assert.That(() => InvokeWriteToLog(context, new Exception("error")), Throws.Nothing);
        }

        [Test]
        public void WriteToLog_SinHeadersNiBody()
        {
            var context = new DefaultHttpContext();
            context.Request.Path = "/api/test";
            context.Request.Body = new MemoryStream();
            Assert.That(() => InvokeWriteToLog(context, new Exception("error")), Throws.Nothing);
        }

        // Utilidad para invocar método privado estático
        private void InvokeWriteToLog(HttpContext context, Exception ex)
        {
            var method = typeof(ErrorHandlerMiddleware).GetMethod("WriteToLog", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            method.Invoke(null, new object[] { context, ex });
        }
    }
}
