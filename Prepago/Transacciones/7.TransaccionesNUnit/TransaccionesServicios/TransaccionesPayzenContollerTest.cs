using _1.TransaccionesServicios.Controllers;
using _3.TransaccionesNegocio.Interface;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Entidades.Payzen;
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
    public class TransaccionesPayzenContollerTest
    {
        private Mock<INegocioRecarga> _negocioRecargaMock;
        private TransaccionesPayzenController _controller;

        [SetUp]
        public void Setup()
        {
            _negocioRecargaMock = new Mock<INegocioRecarga>();
            _controller = new TransaccionesPayzenController(_negocioRecargaMock.Object);
        }

        [Test]
        public async Task RecargaPayzen_CuandoNegocioEsExitoso_RetornaResultadoDelNegocio()
        {
            // Arrange
            RequestRecargaInterpay request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "12345",
                ValorRecarga = 5000M
            };

            RespuestaGeneral<ResponseRecargaPayzen> respuestaNegocio = new()
            {
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Resultado = new ResponseRecargaPayzen { IdMovimiento = 777L, FormToken = "token123" }
            };

            _negocioRecargaMock.Setup(n => n.RecargaPayzen(request))
                               .ReturnsAsync(respuestaNegocio);

            // Act
            var actionResult = await _controller.RecargaPayzen(request);

            // Assert
            Assert.That(actionResult.Value, Is.Not.Null);
            Assert.That(actionResult.Value, Is.SameAs(respuestaNegocio));

            _negocioRecargaMock.Verify(n => n.RecargaPayzen(request), Times.Once);
        }

        [Test]
        public void RecargaPayzen_CuandoNegocioLanzaExcepcion_PropagaLaExcepcion()
        {
            // Arrange
            var request = new RequestRecargaInterpay
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "12345",
                ValorRecarga = 5000M
            };

            _negocioRecargaMock.Setup(n => n.RecargaPayzen(request))
                               .ThrowsAsync(new InvalidDataException("Token de Payzen inválido"));

            // Act & Assert
            Assert.ThrowsAsync<InvalidDataException>(async () =>
                await _controller.RecargaPayzen(request)
            );
        }

        [Test]
        public async Task ConsultaEstadoRecargaPayzen_CuandoNegocioEsExitoso_RetornaResultadoDelNegocio()
        {
            // Arrange
            RequestConsultaEstadoRecarga request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "12345",
                IdMovimiento = 999L
            };

            RespuestaGeneral<ResponseConsultaEstadoRecarga> respuestaNegocio = new()
            {
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Resultado = new ResponseConsultaEstadoRecarga { EstadoRecarga = EnumEstadoMovimiento.Aprobado }
            };

            _negocioRecargaMock.Setup(n => n.ConsultaEstadoRecarga(request))
                               .ReturnsAsync(respuestaNegocio);

            // Act
            var resultado = await _controller.ConsultaEstadoRecargaPayzen(request);

            // Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.That(resultado, Is.SameAs(respuestaNegocio));

            _negocioRecargaMock.Verify(n => n.ConsultaEstadoRecarga(request), Times.Once);
        }

        [Test]
        public void ConsultaEstadoRecargaPayzen_CuandoNegocioLanzaExcepcion_PropagaLaExcepcion()
        {
            // Arrange
            var request = new RequestConsultaEstadoRecarga { IdMovimiento = 999L };

            _negocioRecargaMock.Setup(n => n.ConsultaEstadoRecarga(request))
                               .ThrowsAsync(new InvalidOperationException("Error de base de datos simulado"));

            // Act & Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await _controller.ConsultaEstadoRecargaPayzen(request)
            );
        }

        [Test]
        public async Task RecibirEstadoRecarga_CuandoNegocioProcesaExitosamente_RetornaResultadoDelNegocio()
        {
            // Arrange
            var notificacion = new RequestNotificacionTransaccionMediosDePago
            {
                IdTransaccion = 123,
                IdEstado = 2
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
                IdEstado = 1
            };

            _negocioRecargaMock.Setup(n => n.ProcesarNotificacionEstado(notificacion))
                               .ThrowsAsync(new InvalidOperationException("Error de negocio simulado"));

            // Act & Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await _controller.RecibirEstadoRecarga(notificacion)
            );
        }
    }
}
