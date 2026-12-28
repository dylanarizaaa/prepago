using _1.SeguridadServicios.Controllers;
using _2.SeguridadNegocio.Interface;
using _4.SeguridadTransversal.Entidades;
using _4.SeguridadTransversal.Entidades.Entidades;
using _4.SeguridadTransversal.Entidades.Enumerables;
using Amazon.CognitoIdentityProvider.Model;
using Moq;

namespace _5.SeguridadNUnit.SeguridadServicios
{
    public class TransaccionesControllerTest
    {
        private Mock<INegocio> _negocioMock;
        private TransaccionesController _controller;

        [SetUp]
        public void Setup()
        {
            _negocioMock = new Mock<INegocio>();
            _controller = new TransaccionesController(_negocioMock.Object);
        }

        [Test]
        public async Task ObtenerToken_DevuelveToken()
        {
            var solicitud = new TokenSolicitud { /* asigna propiedades si tiene */ };
            var response = new InitiateAuthResponse { AuthenticationResult = new AuthenticationResultType { AccessToken = "token" } };
            _negocioMock.Setup(n => n.ObtenerToken(solicitud)).ReturnsAsync(response);

            var result = await _controller.ObtenerToken(solicitud);

            Assert.That(result, Is.EqualTo(response));
        }

        [Test]
        public void ObtenerToken_Excepcion_LanzaException()
        {
            var solicitud = new TokenSolicitud { /* asigna propiedades si tiene */ };
            _negocioMock.Setup(n => n.ObtenerToken(solicitud)).ThrowsAsync(new Exception("error"));

            var ex = Assert.ThrowsAsync<Exception>(async () => await _controller.ObtenerToken(solicitud));
            Assert.That(ex.Message, Does.Contain("Error al obtener el token (controlador): error"));
        }

        [Test]
        public async Task EnviarMensajeOTP_DevuelveRespuesta()
        {
            var request = new RequestEnvioMensajeTransaccional
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoEnvio = EnumCanalEnvioMensajeTransaccional.Sms
            };
            var respuesta = new RespuestaGeneral<ResponseEnvioMensajeTransaccional>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseEnvioMensajeTransaccional(),
                StatusCode = 200,
                Descripcion = "desc"
            };
            _negocioMock.Setup(n => n.EnviarMensajeOTP(request)).ReturnsAsync(respuesta);

            var result = await _controller.EnviarMensajeOTP(request);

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
                TipoEnvio = EnumCanalEnvioMensajeTransaccional.Sms
            };
            _negocioMock.Setup(n => n.EnviarMensajeOTP(request)).ReturnsAsync((RespuestaGeneral<ResponseEnvioMensajeTransaccional>?)null);

            var result = await _controller.EnviarMensajeOTP(request);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task PagarPregago_DevuelveRespuesta()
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
            _negocioMock.Setup(n => n.PagarPrepago(request)).ReturnsAsync(respuesta);

            var result = await _controller.PagarPregago(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task PagarPregago_RespuestaNula()
        {
            var request = new RequestPagarPrepago { Valor = 1000 };
            _negocioMock.Setup(n => n.PagarPrepago(request)).ReturnsAsync((RespuestaGeneral<ResponsePagarPrepago>?)null);

            var result = await _controller.PagarPregago(request);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task AnulacionGuia_DevuelveRespuesta()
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
            _negocioMock.Setup(n => n.GenerarAnulacionGuia(request)).ReturnsAsync(respuesta);

            var result = await _controller.AnulacionGuia(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task AnulacionGuia_RespuestaNula()
        {
            var request = new RequestAnulacion
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                NumeroGuia = "G123"
            };
            _negocioMock.Setup(n => n.GenerarAnulacionGuia(request)).ReturnsAsync((RespuestaGeneral<ResponseAnulacion>?)null);

            var result = await _controller.AnulacionGuia(request);

            Assert.That(result, Is.Null);
        }
    }
}