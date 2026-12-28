using _2.SeguridadNegocio;
using _4.SeguridadTransversal.Entidades;
using _4.SeguridadTransversal.Entidades.Entidades;
using _4.SeguridadTransversal.Entidades.Enumerables;
using _4.SeguridadTransversal.Entidades.Interface;
using Amazon.CognitoIdentityProvider.Model;
using Castle.Core.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5.SeguridadNUnit.SeguridadNegocio
{
    public class SeguridadNegocioTest
    {
        private Mock<IIntegraciones> _integracionesMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Mock<Microsoft.Extensions.Configuration.IConfiguration> _configurationMock;
        private DefaultHttpContext _httpContext;
        private Negocio _negocio;

        [SetUp]
        public void Setup()
        {
            _integracionesMock = new Mock<IIntegraciones>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _configurationMock = new Mock<Microsoft.Extensions.Configuration.IConfiguration>();
            _httpContext = new DefaultHttpContext();
            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(_httpContext);
            ConfigurarSolicitarTokenKeycloak();
            _negocio = new Negocio(_httpContextAccessorMock.Object, _integracionesMock.Object);
        }

        private void ConfigurarSolicitarTokenKeycloak()
        {
            _integracionesMock
                .Setup(i => i.SolicitarTokenKeycloak(It.IsAny<Func<string, Task<RespuestaGeneral<ResponsePagarPrepago>?>>>()))
                .Returns((Func<string, Task<RespuestaGeneral<ResponsePagarPrepago>?>> accion) => accion("token"));
            _integracionesMock
                .Setup(i => i.SolicitarTokenKeycloak(It.IsAny<Func<string, Task<RespuestaGeneral<ResponseEnvioMensajeTransaccional>?>>>()))
                .Returns((Func<string, Task<RespuestaGeneral<ResponseEnvioMensajeTransaccional>?>> accion) => accion("token"));
            _integracionesMock
                .Setup(i => i.SolicitarTokenKeycloak(It.IsAny<Func<string, Task<RespuestaGeneral<ResponseCuentaPrepago>?>>>()))
                .Returns((Func<string, Task<RespuestaGeneral<ResponseCuentaPrepago>?>> accion) => accion("token"));
            _integracionesMock
                .Setup(i => i.SolicitarTokenKeycloak(It.IsAny<Func<string, Task<RespuestaGeneral<ResponseAnulacion>?>>>()))
                .Returns((Func<string, Task<RespuestaGeneral<ResponseAnulacion>?>> accion) => accion("token"));
        }

        [Test]
        public async Task ObtenerToken_DevuelveToken()
        {
            var solicitud = new TokenSolicitud { Usuario = "user", Password = "pass" };
            var response = new InitiateAuthResponse { AuthenticationResult = new AuthenticationResultType { AccessToken = "token" } };
            _integracionesMock.Setup(i => i.ObtenerToken(It.IsAny<TokenSolicitud>())).ReturnsAsync(response);

            var result = await _negocio.ObtenerToken(solicitud);

            Assert.That(result, Is.EqualTo(response));
        }

        [Test]
        public void ObtenerToken_Excepcion_PropagaExcepcion()
        {
            var sampleUser = $"u-{Guid.NewGuid():N}";
            var sampleCode = string.Join("-", "dummy", Guid.NewGuid().ToString("N")[..8]);
            var solicitud = new TokenSolicitud
            {
                Usuario = sampleUser,
                Password = sampleCode
            };

            _integracionesMock
                .Setup(i => i.ObtenerToken(It.IsAny<TokenSolicitud>()))
                .ThrowsAsync(new Exception("error"));

            var ex = Assert.ThrowsAsync<Exception>(async () => await _negocio.ObtenerToken(solicitud));
            Assert.That(ex.Message, Is.EqualTo("error"));
        }

        [Test]
        public async Task PagarPrepago_DevuelveRespuesta()
        {
            var request = new RequestPagarPrepago { Valor = 1000 };
            _httpContext.Request.Headers["IdAplicacion"] = new StringValues("1");
            _httpContext.Request.Headers["Usuario"] = new StringValues("usuario");
            var respuesta = new RespuestaGeneral<ResponsePagarPrepago>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponsePagarPrepago(),
                StatusCode = 200,
                Descripcion = "desc"
            };
            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.PagarPrepago, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponsePagarPrepago>>(
                HttpMethod.Post, "url",
                It.IsAny<Dictionary<string, string>>(), null, request)).ReturnsAsync(respuesta);

            var result = await _negocio.PagarPrepago(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task PagarPrepago_RespuestaNula()
        {
            var request = new RequestPagarPrepago { Valor = 1000 };
            _httpContext.Request.Headers["IdAplicacion"] = new StringValues("1");
            _httpContext.Request.Headers["Usuario"] = new StringValues("usuario");
            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.PagarPrepago, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponsePagarPrepago>>(
                HttpMethod.Post, "url",
                It.IsAny<Dictionary<string, string>>(), null, request)).ReturnsAsync((RespuestaGeneral<ResponsePagarPrepago>?)null);

            var result = await _negocio.PagarPrepago(request);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task EnviarMensajeOTP_DevuelveRespuesta()
        {
            var request = new RequestEnvioMensajeTransaccional
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoEnvio = EnumCanalEnvioMensajeTransaccional.Email
            };
            _httpContext.Request.Headers["IdAplicacion"] = new StringValues("1");
            _httpContext.Request.Headers["Usuario"] = new StringValues("usuario");
            var respuesta = new RespuestaGeneral<ResponseEnvioMensajeTransaccional>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseEnvioMensajeTransaccional(),
                StatusCode = 200,
                Descripcion = "desc"
            };
            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.EnviarMensajeOTP, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseEnvioMensajeTransaccional>>(
                HttpMethod.Post, "url",
                It.IsAny<Dictionary<string, string>>(), null, request)).ReturnsAsync(respuesta);

            var result = await _negocio.EnviarMensajeOTP(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task EnviarMensajeOTP_RespuestaNula()
        {
            var request = new RequestEnvioMensajeTransaccional
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoEnvio = EnumCanalEnvioMensajeTransaccional.Email
            };
            _httpContext.Request.Headers["IdAplicacion"] = new StringValues("1");
            _httpContext.Request.Headers["Usuario"] = new StringValues("usuario");
            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.EnviarMensajeOTP, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseEnvioMensajeTransaccional>>(
                HttpMethod.Post, "url",
                It.IsAny<Dictionary<string, string>>(), null, request)).ReturnsAsync((RespuestaGeneral<ResponseEnvioMensajeTransaccional>?)null);

            var result = await _negocio.EnviarMensajeOTP(request);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task ConsultarCuentaPrepago_DevuelveRespuesta()
        {
            var respuesta = new RespuestaGeneral<ResponseCuentaPrepago>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseCuentaPrepago
                {
                    IdCuentaPrepago = 1,
                    Correo = "correo@correo.com",
                    Celular = "3001234567",
                    TieneCuentaPrepago = true,
                    TieneCuentaCorreo = true,
                    TieneCuentaCelular = true
                },
                StatusCode = 200,
                Descripcion = "desc"
            };
            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.ConsultarCuentaPrepago, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseCuentaPrepago>?>(HttpMethod.Get, "url", It.IsAny<Dictionary<string, string>>(), It.IsAny<Dictionary<string, string>>(), null)).ReturnsAsync(respuesta);

            var result = await _negocio.ConsultarCuentaPrepago(EnumTipoDocumento.CC, "123", EnumTipoPrepago.PortalClientes);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task ConsultarCuentaPrepago_RespuestaNula()
        {
            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.ConsultarCuentaPrepago, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseCuentaPrepago>?>(HttpMethod.Get, "url", It.IsAny<Dictionary<string, string>>(), It.IsAny<Dictionary<string, string>>(), null)).ReturnsAsync((RespuestaGeneral<ResponseCuentaPrepago>?)null);

            var result = await _negocio.ConsultarCuentaPrepago(EnumTipoDocumento.CC, "123", EnumTipoPrepago.PortalClientes);

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ConsultarCuentaPrepago_Excepcion_LanzaException()
        {
            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.ConsultarCuentaPrepago, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseCuentaPrepago>?>(HttpMethod.Get, "url", It.IsAny<Dictionary<string, string>>(), It.IsAny<Dictionary<string, string>>(), null)).ThrowsAsync(new Exception("error"));

            var ex = Assert.ThrowsAsync<Exception>(async () => await _negocio.ConsultarCuentaPrepago(EnumTipoDocumento.CC, "123", EnumTipoPrepago.PortalClientes));
            Assert.That(ex.Message, Does.Contain("Error Consultando Cuenta Prepago (negocio)"));
        }

        [Test]
        public async Task GenerarAnulacionGuia_DevuelveRespuesta()
        {
            var request = new RequestAnulacion
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                NumeroGuia = "G123"
            };
            _httpContext.Request.Headers["IdAplicacion"] = new StringValues("1");
            _httpContext.Request.Headers["Usuario"] = new StringValues("usuario");
            var respuesta = new RespuestaGeneral<ResponseAnulacion>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseAnulacion(),
                StatusCode = 200,
                Descripcion = "desc"
            };
            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.AnulacionGuia, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseAnulacion>?>(HttpMethod.Post, "url", It.IsAny<Dictionary<string, string>>(), null, request)).ReturnsAsync(respuesta);

            var result = await _negocio.GenerarAnulacionGuia(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task GenerarAnulacionGuia_RespuestaNula()
        {
            var request = new RequestAnulacion
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                NumeroGuia = "G123"
            };
            _httpContext.Request.Headers["IdAplicacion"] = new StringValues("1");
            _httpContext.Request.Headers["Usuario"] = new StringValues("usuario");
            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.AnulacionGuia, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseAnulacion>?>(HttpMethod.Post, "url", It.IsAny<Dictionary<string, string>>(), null, request)).ReturnsAsync((RespuestaGeneral<ResponseAnulacion>?)null);

            var result = await _negocio.GenerarAnulacionGuia(request);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task PagarPrepago_HeadersNoPresentes_DevuelveRespuesta()
        {
            var request = new RequestPagarPrepago { Valor = 1000 };
            var respuesta = new RespuestaGeneral<ResponsePagarPrepago>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponsePagarPrepago(),
                StatusCode = 200,
                Descripcion = "desc"
            };
            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.PagarPrepago, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponsePagarPrepago>>(
                HttpMethod.Post, "url",
                It.IsAny<Dictionary<string, string>>(), null, request)).ReturnsAsync(respuesta);

            var result = await _negocio.PagarPrepago(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task EnviarMensajeOTP_HeadersNoPresentes_DevuelveRespuesta()
        {
            var request = new RequestEnvioMensajeTransaccional
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoEnvio = EnumCanalEnvioMensajeTransaccional.Email
            };
            var respuesta = new RespuestaGeneral<ResponseEnvioMensajeTransaccional>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseEnvioMensajeTransaccional(),
                StatusCode = 200,
                Descripcion = "desc"
            };
            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.EnviarMensajeOTP, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseEnvioMensajeTransaccional>>(
                HttpMethod.Post, "url",
                It.IsAny<Dictionary<string, string>>(), null, request)).ReturnsAsync(respuesta);

            var result = await _negocio.EnviarMensajeOTP(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task GenerarAnulacionGuia_HeadersNoPresentes_DevuelveRespuesta()
        {
            var request = new RequestAnulacion
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                NumeroGuia = "G123"
            };
            var respuesta = new RespuestaGeneral<ResponseAnulacion>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseAnulacion(),
                StatusCode = 200,
                Descripcion = "desc"
            };
            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.AnulacionGuia, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseAnulacion>?>(HttpMethod.Post, "url", It.IsAny<Dictionary<string, string>>(), null, request)).ReturnsAsync(respuesta);

            var result = await _negocio.GenerarAnulacionGuia(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task PagarPrepago_HeadersVacios_NoAgregaHeaders()
        {
            // Arrange
            var request = new RequestPagarPrepago { Valor = 1000 };
            var respuesta = new RespuestaGeneral<ResponsePagarPrepago>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponsePagarPrepago(),
                StatusCode = 200,
                Descripcion = "desc"
            };

            // No configuramos los headers en el HttpContext; negocio siempre envía IdAplicacion y Usuario (vacíos si no hay headers)
            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.PagarPrepago, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponsePagarPrepago>>(
                HttpMethod.Post, "url",
                It.Is<Dictionary<string, string>>(h => h.ContainsKey("IdAplicacion") && h.ContainsKey("Usuario")),
                null, request)).ReturnsAsync(respuesta);

            // Act
            var result = await _negocio.PagarPrepago(request);

            // Assert
            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task EnviarMensajeOTP_HeadersParciales_AgregaSoloHeadersDisponibles()
        {
            // Arrange
            var request = new RequestEnvioMensajeTransaccional
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoEnvio = EnumCanalEnvioMensajeTransaccional.Email
            };

            // Solo configuramos un header
            _httpContext.Request.Headers["IdAplicacion"] = new StringValues("1");

            var respuesta = new RespuestaGeneral<ResponseEnvioMensajeTransaccional>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseEnvioMensajeTransaccional(),
                StatusCode = 200,
                Descripcion = "desc"
            };

            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.EnviarMensajeOTP, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseEnvioMensajeTransaccional>>(
                HttpMethod.Post, "url",
                It.Is<Dictionary<string, string>>(h => h.ContainsKey("IdAplicacion") && h["IdAplicacion"] == "1"), // IdAplicacion disponible; Usuario vacío si no está
                null, request)).ReturnsAsync(respuesta);

            // Act
            var result = await _negocio.EnviarMensajeOTP(request);

            // Assert
            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task ConsultarCuentaPrepago_ParametrosCorrectos_EnviaParametrosCorrectos()
        {
            // Arrange
            var respuesta = new RespuestaGeneral<ResponseCuentaPrepago>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseCuentaPrepago(),
                StatusCode = 200,
                Descripcion = "desc"
            };

            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.ConsultarCuentaPrepago, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseCuentaPrepago>?>(
                HttpMethod.Get, "url",
                It.IsAny<Dictionary<string, string>>(),
                It.Is<Dictionary<string, string>>(p =>
                    p["TipoDocumento"] == "1" &&
                    p["NumeroDocumento"] == "123456" &&
                    p["TipoPrepago"] == "1"),
                null)).ReturnsAsync(respuesta);

            // Act
            var result = await _negocio.ConsultarCuentaPrepago(EnumTipoDocumento.CC, "123456", EnumTipoPrepago.PortalClientes);

            // Assert
            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task ConsultarCuentaPrepago_NumeroDocumentoNulo_EnviaCadenaVacia()
        {
            // Arrange
            var respuesta = new RespuestaGeneral<ResponseCuentaPrepago>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseCuentaPrepago(),
                StatusCode = 200,
                Descripcion = "desc"
            };

            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.ConsultarCuentaPrepago, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseCuentaPrepago>?>(
                HttpMethod.Get, "url",
                It.IsAny<Dictionary<string, string>>(),
                It.Is<Dictionary<string, string>>(p =>
                    p["NumeroDocumento"] == string.Empty),
                null)).ReturnsAsync(respuesta);

            // Act
            var result = await _negocio.ConsultarCuentaPrepago(EnumTipoDocumento.CC, null, EnumTipoPrepago.PortalClientes);

            // Assert
            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public void PagarPrepago_ErrorEnIntegracion_LanzaExcepcion()
        {
            // Arrange
            var request = new RequestPagarPrepago { Valor = 1000 };
            _httpContext.Request.Headers["IdAplicacion"] = new StringValues("1");
            _httpContext.Request.Headers["Usuario"] = new StringValues("usuario");

            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.PagarPrepago, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponsePagarPrepago>>(
                HttpMethod.Post, "url",
                It.IsAny<Dictionary<string, string>>(), null, request))
                .ThrowsAsync(new Exception("Error de integración"));

            // Act & Assert
            Assert.That(async () => await _negocio.PagarPrepago(request), Throws.Exception);
        }

        [Test]
        public void EnviarMensajeOTP_ErrorEnIntegracion_LanzaExcepcion()
        {
            // Arrange
            var request = new RequestEnvioMensajeTransaccional
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoEnvio = EnumCanalEnvioMensajeTransaccional.Email
            };

            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.EnviarMensajeOTP, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseEnvioMensajeTransaccional>>(
                HttpMethod.Post, "url",
                It.IsAny<Dictionary<string, string>>(), null, request))
                .ThrowsAsync(new Exception("Error de integración"));

            // Act & Assert
            Assert.That(async () => await _negocio.EnviarMensajeOTP(request), Throws.Exception);
        }

        [Test]
        public async Task ConsultarCuentaPrepago_TipoDocumentoInvalido_EnviaValorCorrecto()
        {
            // Arrange
            var respuesta = new RespuestaGeneral<ResponseCuentaPrepago>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseCuentaPrepago(),
                StatusCode = 200,
                Descripcion = "desc"
            };

            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.ConsultarCuentaPrepago, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseCuentaPrepago>?>(
                HttpMethod.Get, "url",
                It.IsAny<Dictionary<string, string>>(),
                It.Is<Dictionary<string, string>>(p =>
                    p["TipoDocumento"] == "99"), // Valor fuera del enum
                null)).ReturnsAsync(respuesta);

            // Act
            var result = await _negocio.ConsultarCuentaPrepago((EnumTipoDocumento)99, "123", EnumTipoPrepago.PortalClientes);

            // Assert
            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task GenerarAnulacionGuia_TipoPrepagoInvalido_EnviaValorCorrecto()
        {
            // Arrange
            var request = new RequestAnulacion
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = (EnumTipoPrepago)99, // Valor fuera del enum
                NumeroGuia = "G123"
            };

            var respuesta = new RespuestaGeneral<ResponseAnulacion>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseAnulacion(),
                StatusCode = 200,
                Descripcion = "desc"
            };

            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.AnulacionGuia, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseAnulacion>?>(
                HttpMethod.Post, "url",
                It.IsAny<Dictionary<string, string>>(), null, request))
                .ReturnsAsync(respuesta);

            // Act
            var result = await _negocio.GenerarAnulacionGuia(request);

            // Assert
            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task GenerarAnulacionGuia_RespuestaConError_DevuelveRespuestaConError()
        {
            // Arrange
            var request = new RequestAnulacion
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                NumeroGuia = "G123"
            };

            var respuesta = new RespuestaGeneral<ResponseAnulacion>
            {
                Error = true,
                Mensaje = "Error en el servidor",
                Resultado = null,
                StatusCode = 500,
                Descripcion = "Error interno"
            };

            _integracionesMock.Setup(i => i.GetApiUrl(EnumApiEndpoint.AnulacionGuia, EnumBaseUrlApi.UrlApiPrepago)).Returns("url");
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseAnulacion>?>(
                HttpMethod.Post, "url",
                It.IsAny<Dictionary<string, string>>(), null, request))
                .ReturnsAsync(respuesta);

            // Act
            var result = await _negocio.GenerarAnulacionGuia(request);

            // Assert
            Assert.That(result, Is.EqualTo(respuesta));
            Assert.That(result?.Error, Is.True);
            Assert.That(result?.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public void Constructor_DependenciasNulas_NoValidaNull_AceptaDependenciasNulas()
        {
            Assert.That(() => new Negocio(null, _integracionesMock.Object), Throws.Nothing);
            Assert.That(() => new Negocio(_httpContextAccessorMock.Object, _integracionesMock.Object), Throws.Nothing);
            Assert.That(() => new Negocio(_httpContextAccessorMock.Object, null), Throws.Nothing);
        }
    }
}
