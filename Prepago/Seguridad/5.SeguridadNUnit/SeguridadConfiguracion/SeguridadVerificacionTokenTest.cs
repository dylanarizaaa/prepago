using _3.SeguridadConfiguracion.Verificacion;
using _4.SeguridadTransversal.Entidades;
using _4.SeguridadTransversal.Entidades.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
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
    public class SeguridadVerificacionTokenTest
    {
        private Mock<IIntegraciones> _integracionesMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private DefaultHttpContext _context;
        private VerificacionTokenMiddleware _middleware;

        [SetUp]
        public void Setup()
        {
            _integracionesMock = new Mock<IIntegraciones>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _context = new DefaultHttpContext();
            _context.Response.Body = new MemoryStream();
            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(_context);
        }

        [Test]
        public async Task Invoke_ControllersSalto_InvocaSiguiente()
        {
            _context.Request.Path = "/api/Seguridad/Transacciones/ObtenerToken";
            bool nextCalled = false;
            RequestDelegate next = (ctx) =>
            {
                nextCalled = true;
                return Task.CompletedTask;
            };
            _middleware = new VerificacionTokenMiddleware(next, _httpContextAccessorMock.Object, _integracionesMock.Object);

            await _middleware.Invoke(_context);

            Assert.That(nextCalled, Is.True);
        }

        [Test]
        public async Task Invoke_TokenValido_InvocaSiguiente()
        {
            _context.Request.Path = "/api/otro";
            _context.Request.Headers["IdToken"] = new StringValues("tokenvalido");
            _integracionesMock.Setup(i => i.ValidateIdToken("tokenvalido")).ReturnsAsync(true);
            bool nextCalled = false;
            RequestDelegate next = (ctx) =>
            {
                nextCalled = true;
                return Task.CompletedTask;
            };
            _middleware = new VerificacionTokenMiddleware(next, _httpContextAccessorMock.Object, _integracionesMock.Object);

            await _middleware.Invoke(_context);

            Assert.That(nextCalled, Is.True);
        }

        [Test]
        public async Task Invoke_TokenInvalido_RetornaUnauthorized()
        {
            _context.Request.Path = "/api/otro";
            _context.Request.Headers["IdToken"] = new StringValues("tokeninvalido");
            _integracionesMock.Setup(i => i.ValidateIdToken("tokeninvalido")).ReturnsAsync(false);
            RequestDelegate next = (ctx) => Task.CompletedTask;
            _middleware = new VerificacionTokenMiddleware(next, _httpContextAccessorMock.Object, _integracionesMock.Object);

            await _middleware.Invoke(_context);

            _context.Response.Body.Seek(0, SeekOrigin.Begin);
            var reader = new StreamReader(_context.Response.Body);
            string responseBody = await reader.ReadToEndAsync();
            var respuesta = JsonSerializer.Deserialize<RespuestaGeneral<string>>(responseBody);

            Assert.That(_context.Response.StatusCode, Is.EqualTo((int)HttpStatusCode.Unauthorized));
            Assert.That(respuesta, Is.Not.Null);
            Assert.That(respuesta.Error, Is.True);
            Assert.That(respuesta.StatusCode, Is.EqualTo((int)HttpStatusCode.Unauthorized));
            Assert.That(respuesta.Mensaje, Is.EqualTo("Error en la autenticación"));
        }

        [Test]
        public async Task Invoke_TokenException_RetornaUnauthorized()
        {
            _context.Request.Path = "/api/otro";
            _context.Request.Headers["IdToken"] = new StringValues("tokenexcepcion");
            _integracionesMock.Setup(i => i.ValidateIdToken("tokenexcepcion")).ThrowsAsync(new System.Exception("error"));
            RequestDelegate next = (ctx) => Task.CompletedTask;
            _middleware = new VerificacionTokenMiddleware(next, _httpContextAccessorMock.Object, _integracionesMock.Object);

            await _middleware.Invoke(_context);

            _context.Response.Body.Seek(0, SeekOrigin.Begin);
            var reader = new StreamReader(_context.Response.Body);
            string responseBody = await reader.ReadToEndAsync();
            var respuesta = JsonSerializer.Deserialize<RespuestaGeneral<string>>(responseBody);

            Assert.That(_context.Response.StatusCode, Is.EqualTo((int)HttpStatusCode.Unauthorized));
            Assert.That(respuesta, Is.Not.Null);
            Assert.That(respuesta.Error, Is.True);
            Assert.That(respuesta.StatusCode, Is.EqualTo((int)HttpStatusCode.Unauthorized));
            Assert.That(respuesta.Mensaje, Is.EqualTo("Error en la autenticación"));
        }

        [Test]
        public async Task Invoke_SinToken_RetornaUnauthorized()
        {
            _context.Request.Path = "/api/otro";
            // No se agrega el header IdToken
            RequestDelegate next = (ctx) => Task.CompletedTask;
            _middleware = new VerificacionTokenMiddleware(next, _httpContextAccessorMock.Object, _integracionesMock.Object);

            await _middleware.Invoke(_context);

            _context.Response.Body.Seek(0, SeekOrigin.Begin);
            var reader = new StreamReader(_context.Response.Body);
            string responseBody = await reader.ReadToEndAsync();
            var respuesta = JsonSerializer.Deserialize<RespuestaGeneral<string>>(responseBody);

            Assert.That(_context.Response.StatusCode, Is.EqualTo((int)HttpStatusCode.Unauthorized));
            Assert.That(respuesta, Is.Not.Null);
            Assert.That(respuesta.Error, Is.True);
            Assert.That(respuesta.StatusCode, Is.EqualTo((int)HttpStatusCode.Unauthorized));
            Assert.That(respuesta.Mensaje, Is.EqualTo("Error en la autenticación"));
        }
    }
}
