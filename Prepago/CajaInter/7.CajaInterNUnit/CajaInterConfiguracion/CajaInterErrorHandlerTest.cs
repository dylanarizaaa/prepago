using _5.CajaInterConfiguracion.Exception;
using _6.CajaInterTransversal.Entidades.Response;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace _7.CajaInterNUnit.CajaInterConfiguracion
{
    public class CajaInterErrorHandlerTest
    {
        [Test]
        public async Task Invoke_SinExcepcion_NoModificaRespuesta()
        {
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            var middleware = new ErrorHandlerMiddleware((innerHttpContext) =>
            {
                // No lanza excepción
                return Task.CompletedTask;
            });

            await middleware.Invoke(context);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var responseText = new StreamReader(context.Response.Body).ReadToEnd();

            Assert.That(responseText, Is.Empty);
            Assert.That(context.Response.StatusCode, Is.EqualTo(200));
        }

        [Test]
        public async Task Invoke_KeyNotFoundException_DevuelveNoContentYErrorPersonalizado()
        {
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            var middleware = new ErrorHandlerMiddleware((innerHttpContext) =>
            {
                throw new KeyNotFoundException("No encontrado");
            });

            await middleware.Invoke(context);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var responseText = new StreamReader(context.Response.Body).ReadToEnd();

            var respuesta = JsonSerializer.Deserialize<RespuestaGeneral<string>>(responseText);

            Assert.That(context.Response.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
            Assert.That(respuesta, Is.Not.Null);
            Assert.That(respuesta.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
            Assert.That(respuesta.Descripcion, Is.EqualTo("No encontrado"));
            Assert.That(respuesta.Error, Is.True);
        }

        [Test]
        public async Task Invoke_OtraExcepcion_DevuelveInternalServerErrorYErrorPersonalizado()
        {
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            var middleware = new ErrorHandlerMiddleware((innerHttpContext) =>
            {
                throw new System.Exception("Error grave");
            });

            await middleware.Invoke(context);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var responseText = new StreamReader(context.Response.Body).ReadToEnd();

            var respuesta = JsonSerializer.Deserialize<RespuestaGeneral<string>>(responseText);

            Assert.That(context.Response.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
            Assert.That(respuesta, Is.Not.Null);
            Assert.That(respuesta.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
            Assert.That(respuesta.Mensaje, Is.EqualTo("Error grave"));
            Assert.That(respuesta.Descripcion, Is.EqualTo("Contacte a servicio técnico"));
            Assert.That(respuesta.Error, Is.True);
        }
    }
}

