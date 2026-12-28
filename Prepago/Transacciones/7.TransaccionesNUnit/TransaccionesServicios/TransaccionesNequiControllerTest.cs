using _1.TransaccionesServicios.Controllers;
using _3.TransaccionesNegocio.Interface;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Enumerables;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace _7.TransaccionesNUnit.TransaccionesServicios
{
    [TestFixture]
    public class TransaccionesNequiControllerTest
    {
        private Mock<INegocioRecarga> _negocioRecargaMock;
        private TransaccionesNequiController _controller;

        [SetUp]
        public void Setup()
        {
            _negocioRecargaMock = new Mock<INegocioRecarga>();
            _controller = new TransaccionesNequiController(_negocioRecargaMock.Object);
        }

        [Test]
        public async Task RecargaNequi_CuandoNegocioEsExitoso_RetornaResultadoDelNegocio()
        {
            // Arrange
            var request = new RequestRecargaInterpay
            {
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                IdentificadorDestino = 3001234567,
                ValorRecarga = 5000
            };

            var respuestaNegocio = new RespuestaGeneral<ResponseRecargaNequi>
            {
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Recarga iniciada correctamente.",
                Resultado = new ResponseRecargaNequi { IdMovimiento = 999 }
            };

            _negocioRecargaMock.Setup(n => n.RecargaNequi(request))
                               .ReturnsAsync(respuestaNegocio);

            // Act
            var actionResult = await _controller.RecargaNequi(request);

            // Assert
            Assert.That(actionResult.Value, Is.Not.Null);
            Assert.That(actionResult.Value, Is.SameAs(respuestaNegocio));

            _negocioRecargaMock.Verify(n => n.RecargaNequi(request), Times.Once);
        }

        [Test]
        public void RecargaNequi_CuandoNegocioLanzaExcepcion_PropagaLaExcepcion()
        {
            // Arrange
            var request = new RequestRecargaInterpay
            {
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                IdentificadorDestino = 3001234567L,
                ValorRecarga = 5000M
            };

            _negocioRecargaMock.Setup(n => n.RecargaNequi(request))
                               .ThrowsAsync(new InvalidOperationException("Error de negocio simulado"));

            // Act & Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await _controller.RecargaNequi(request)
            );
        }

        [Test]
        public async Task RecibirEstadoRecarga_CuandoNegocioProcesaExitosamente_RetornaResultadoDelNegocio()
        {
            // Arrange
            var notificacion = new RequestNotificacionTransaccionMediosDePago
            {
                IdTransaccion = 123,
                IdEstado = (short)EnumEstadosNequi.Pagado
            };

            var respuestaNegocio = new RespuestaMediosDePago<ResponseNotificacionEstado>
            {
                RespuestaEstado = true,
                CodigoEstado = (int)HttpStatusCode.OK,
                Mensaje = "Notificación procesada con éxito."
            };

            _negocioRecargaMock.Setup(n => n.ProcesarNotificacionEstado(notificacion))
                               .ReturnsAsync(respuestaNegocio);

            // Act
            var actionResult = await _controller.RecibirEstadoRecarga(notificacion);

            // Assert
            Assert.That(actionResult.Value, Is.Not.Null);
            Assert.That(actionResult.Value, Is.SameAs(respuestaNegocio));

            _negocioRecargaMock.Verify(n => n.ProcesarNotificacionEstado(notificacion), Times.Once);
        }

        [Test]
        public void RecibirEstadoRecarga_CuandoNegocioLanzaExcepcion_PropagaLaExcepcion()
        {
            // Arrange
            var notificacion = new RequestNotificacionTransaccionMediosDePago
            {
                IdTransaccion = 123,
                IdEstado = (short)EnumEstadosNequi.Pagado
            };

            _negocioRecargaMock.Setup(n => n.ProcesarNotificacionEstado(notificacion))
                               .ThrowsAsync(new InvalidOperationException("Error de negocio simulado"));

            // Act & Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await _controller.RecibirEstadoRecarga(notificacion)
            );
        }

        [Test]
        public async Task ConsultaEstadoRecarga_CuandoNegocioEncuentraDatos_RetornaResultadoDelNegocio()
        {
            // Arrange
            var request = new RequestConsultaEstadoRecarga
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdMovimiento = 999L
            };

            var respuestaNegocio = new RespuestaGeneral<ResponseConsultaEstadoRecarga>
            {
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Resultado = new ResponseConsultaEstadoRecarga { EstadoRecarga = EnumEstadoMovimiento.Aprobado }
            };

            _negocioRecargaMock.Setup(n => n.ConsultaEstadoRecarga(request))
                               .ReturnsAsync(respuestaNegocio);

            // Act
            var resultado = await _controller.ConsultaEstadoRecarga(request);

            // Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.That(resultado, Is.SameAs(respuestaNegocio));

            _negocioRecargaMock.Verify(n => n.ConsultaEstadoRecarga(request), Times.Once);
        }

        [Test]
        public void ConsultaEstadoRecarga_CuandoNegocioLanzaExcepcion_PropagaLaExcepcion()
        {
            // Arrange
            var request = new RequestConsultaEstadoRecarga { IdMovimiento = 999L };

            _negocioRecargaMock.Setup(n => n.ConsultaEstadoRecarga(request))
                               .ThrowsAsync(new InvalidOperationException("Error de base de datos simulado"));

            // Act & Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await _controller.ConsultaEstadoRecarga(request)
            );
        }

    }
}
