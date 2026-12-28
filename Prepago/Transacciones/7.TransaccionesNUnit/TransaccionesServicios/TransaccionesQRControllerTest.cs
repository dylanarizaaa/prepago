using _1.TransaccionesServicios.Controllers;
using _2.TransaccionesContratosDatos.ModelosPrepago;
using _3.TransaccionesNegocio.Interface;
using _3.TransaccionesNegocio.Negocio;
using _4.TransaccionesDatos.Datos;
using _4.TransaccionesDatos.Datos.Interface;
using _6.TransaccionesTransversal.Cache;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Enumerables;
using _6.TransaccionesTransversal.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;

namespace _7.TransaccionesNUnit.TransaccionesServicios
{
    [TestFixture]
    public class TransaccionesQRControllerTest
    {
        private Mock<INegocioRecarga> _negocioRecargaMock;
        private TransaccionesQRController _controller;

        [SetUp]
        public void Setup()
        {
            _negocioRecargaMock = new Mock<INegocioRecarga>();
            _controller = new TransaccionesQRController(_negocioRecargaMock.Object);
        }

        [Test]
        public async Task GenerarCodigoQRRecarga_DevuelveRespuesta()
        {
            var request = new RequestGeneracionQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdBanco = 1,
                Total = 1000
            };
            var respuesta = new RespuestaGeneral<ResponseGeneracionQR>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseGeneracionQR
                {
                    IdGeneracionCodigoQR = 1,
                    QR = "base64qr",
                    Estado = EnumEstadoCodigoQR.Aprobado,
                    TiempoExpiracionCodigoQR = 10,
                    TiempoIntervaloConsultaCodigoQR = 2
                },
                StatusCode = 200,
                Descripcion = "desc"
            };
            _negocioRecargaMock.Setup(n => n.GenerarCodigoQRRecarga(request)).ReturnsAsync(respuesta);

            var result = await _controller.GenerarCodigoQRRecarga(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task GenerarCodigoQRRecarga_NullRequest_ElseCatch()
        {
            var result = await _controller.GenerarCodigoQRRecarga(null);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("Error al generar el").And.Contain("QR"));
            Assert.That(result.StatusCode, Is.EqualTo(500));
            Assert.That(result.Descripcion, Does.Contain("Error al generar el").And.Contain("QR"));
            Assert.That(result.Resultado, Is.Null);
        }

        [Test]
        public async Task GenerarCodigoQRRecarga_ExcepcionEnNegocio_ElseCatch()
        {
            var request = new RequestGeneracionQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdBanco = 1,
                Total = 1000
            };
            _negocioRecargaMock.Setup(n => n.GenerarCodigoQRRecarga(request)).ThrowsAsync(new Exception("error"));

            var result = await _controller.GenerarCodigoQRRecarga(request);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("Error al generar el").And.Contain("QR"));
            Assert.That(result.StatusCode, Is.EqualTo(500));
            Assert.That(result.Descripcion, Does.Contain("Error al generar el").And.Contain("QR"));
            Assert.That(result.Resultado, Is.Null);
        }

        [Test]
        public async Task ConsultaEstadoCodigoQRRecarga_DevuelveRespuesta()
        {
            var request = new RequestConsultaCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1
            };
            var respuesta = new RespuestaGeneral<ResponseConsultaCodigoQR>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseConsultaCodigoQR
                {
                    EstadoCodigoQR = EnumEstadoCodigoQR.Aprobado,
                    NumeroAprobacionCodigoQR = "aprobado",
                    FranquiciaAprobacionCodigoQR = "franquicia"
                },
                StatusCode = 200,
                Descripcion = "desc"
            };
            _negocioRecargaMock.Setup(n => n.ConsultaEstadoCodigoQRRecarga(request)).ReturnsAsync(respuesta);

            var result = await _controller.ConsultaEstadoCodigoQRRecarga(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task ConsultaEstadoCodigoQRRecarga_RespuestaNula()
        {
            var request = new RequestConsultaCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1
            };
            _negocioRecargaMock.Setup(n => n.ConsultaEstadoCodigoQRRecarga(request)).ReturnsAsync((RespuestaGeneral<ResponseConsultaCodigoQR>?)null);

            var result = await _controller.ConsultaEstadoCodigoQRRecarga(request);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task CancelacionCodigoQRRecarga_DevuelveRespuesta()
        {
            var request = new RequestCancelarCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1,
                Expirado = false
            };
            var respuesta = new RespuestaGeneral<ResponseCancelarQR>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseCancelarQR
                {
                    Estado = EnumEstadoCodigoQR.Cancelado,
                    Mensaje = "Cancelado",
                    NumeroAprobacionCodigoQR = "aprobado",
                    FranquiciaAprobacionCodigoQR = "franquicia"
                },
                StatusCode = 200,
                Descripcion = "desc"
            };
            _negocioRecargaMock.Setup(n => n.CancerlarCodigoQRRecarga(request)).ReturnsAsync(respuesta);

            var result = await _controller.CancelacionCodigoQRRecarga(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task CancelacionCodigoQRRecarga_RespuestaNula()
        {
            var request = new RequestCancelarCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1,
                Expirado = false
            };
            _negocioRecargaMock.Setup(n => n.CancerlarCodigoQRRecarga(request)).ReturnsAsync((RespuestaGeneral<ResponseCancelarQR>?)null);

            var result = await _controller.CancelacionCodigoQRRecarga(request);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GenerarCodigoQRRecarga_RequestInvalido_DevuelveErrorValidacion()
        {
            // Arrange - Request con campos requeridos faltantes
            var request = new RequestGeneracionQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                // Falta NumeroDocumento
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                // Falta IdBanco
                Total = 0 // Total inv�lido
            };

            // El m�todo de negocio puede retornar null o una respuesta con error cuando el request es inv�lido
            var respuestaError = new RespuestaGeneral<ResponseGeneracionQR>
            {
                Error = true,
                Mensaje = "Error de validaci�n",
                StatusCode = 400
            };
            _negocioRecargaMock.Setup(n => n.GenerarCodigoQRRecarga(request)).ReturnsAsync(respuestaError);

            // Act
            var result = await _controller.GenerarCodigoQRRecarga(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo(400));
        }

        [Test]
        public async Task GenerarCodigoQRRecarga_RespuestaNegocioConError_PropagaErrorCorrectamente()
        {
            // Arrange
            var request = new RequestGeneracionQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdBanco = 1,
                Total = 1000
            };

            var respuestaNegocio = new RespuestaGeneral<ResponseGeneracionQR>
            {
                Error = true,
                Mensaje = "Error espec?fico del negocio",
                StatusCode = 400,
                Descripcion = "Detalle del error"
            };

            _negocioRecargaMock.Setup(n => n.GenerarCodigoQRRecarga(request)).ReturnsAsync(respuestaNegocio);

            // Act
            var result = await _controller.GenerarCodigoQRRecarga(request);

            // Assert
            Assert.That(result, Is.EqualTo(respuestaNegocio));
        }

        [Test]
        public async Task ConsultaEstadoCodigoQRRecarga_RequestInvalido_DevuelveBadRequest()
        {
            // Arrange
            RequestConsultaCodigoQR request = null;

            // Act & Assert
            // El controlador valida que el request no sea null y lanza ArgumentNullException
            Assert.ThrowsAsync<ArgumentNullException>(async () => await _controller.ConsultaEstadoCodigoQRRecarga(request));
        }

        [Test]
        public async Task ConsultaEstadoCodigoQRRecarga_EstadoRechazado_DevuelveRespuestaCorrecta()
        {
            // Arrange
            var request = new RequestConsultaCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1
            };

            var respuesta = new RespuestaGeneral<ResponseConsultaCodigoQR>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseConsultaCodigoQR
                {
                    EstadoCodigoQR = EnumEstadoCodigoQR.Rechazado,
                    NumeroAprobacionCodigoQR = "rechazado",
                    FranquiciaAprobacionCodigoQR = "franquicia"
                },
                StatusCode = 200,
                Descripcion = "desc"
            };

            _negocioRecargaMock.Setup(n => n.ConsultaEstadoCodigoQRRecarga(request)).ReturnsAsync(respuesta);

            // Act
            var result = await _controller.ConsultaEstadoCodigoQRRecarga(request);

            // Assert
            Assert.That(result, Is.EqualTo(respuesta));
            Assert.That(result.Resultado.EstadoCodigoQR, Is.EqualTo(EnumEstadoCodigoQR.Rechazado));
        }

        [Test]
        public async Task CancelacionCodigoQRRecarga_ExpiradoTrue_DevuelveRespuestaEspecifica()
        {
            // Arrange
            var request = new RequestCancelarCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1,
                Expirado = true
            };

            var respuesta = new RespuestaGeneral<ResponseCancelarQR>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseCancelarQR
                {
                    Estado = EnumEstadoCodigoQR.Expirado,
                    Mensaje = "C?digo QR expirado",
                    NumeroAprobacionCodigoQR = "expirado",
                    FranquiciaAprobacionCodigoQR = "franquicia"
                },
                StatusCode = 200,
                Descripcion = "desc"
            };

            _negocioRecargaMock.Setup(n => n.CancerlarCodigoQRRecarga(request)).ReturnsAsync(respuesta);

            // Act
            var result = await _controller.CancelacionCodigoQRRecarga(request);

            // Assert
            Assert.That(result, Is.EqualTo(respuesta));
            Assert.That(result.Resultado.Estado, Is.EqualTo(EnumEstadoCodigoQR.Expirado));
        }

        [Test]
        public async Task CancelacionCodigoQRRecarga_ErrorEnNegocio_DevuelveError()
        {
            // Arrange
            var request = new RequestCancelarCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1,
                Expirado = false
            };

            _negocioRecargaMock.Setup(n => n.CancerlarCodigoQRRecarga(request))
                .ThrowsAsync(new Exception("Error en capa de negocio"));

            // Act & Assert
            // El controlador no maneja excepciones, por lo que la excepci?n se propaga
            Assert.ThrowsAsync<Exception>(async () => await _controller.CancelacionCodigoQRRecarga(request));
        }

        [Test]
        public async Task GenerarCodigoQRRecarga_DiferentesTiposDocumento_ComportamientoCorrecto()
        {
            // Arrange
            var tiposDocumento = new[]
            {
                EnumTipoDocumento.CC,
                EnumTipoDocumento.CE,
                EnumTipoDocumento.TI
            };

            foreach (var tipoDoc in tiposDocumento)
            {
                var request = new RequestGeneracionQR
                {
                    TipoDocumento = tipoDoc,
                    NumeroDocumento = "123",
                    TipoPrepago = EnumTipoPrepago.PortalClientes,
                    IdBanco = 1,
                    Total = 1000
                };

                var respuesta = new RespuestaGeneral<ResponseGeneracionQR>
                {
                    Error = false,
                    Resultado = new ResponseGeneracionQR { IdGeneracionCodigoQR = 1 }
                };

                _negocioRecargaMock.Setup(n => n.GenerarCodigoQRRecarga(request)).ReturnsAsync(respuesta);

                // Act
                var result = await _controller.GenerarCodigoQRRecarga(request);

                // Assert
                Assert.That(result, Is.Not.Null);
                Assert.That(result.Error, Is.False);
            }
        }

        [Test]
        public async Task ConsultaEstadoCodigoQRRecarga_EstadoEnProceso_DevuelveRespuestaCorrecta()
        {
            // Arrange
            var request = new RequestConsultaCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1
            };

            var respuesta = new RespuestaGeneral<ResponseConsultaCodigoQR>
            {
                Error = false,
                Resultado = new ResponseConsultaCodigoQR
                {
                    EstadoCodigoQR = EnumEstadoCodigoQR.EnProceso
                }
            };

            _negocioRecargaMock.Setup(n => n.ConsultaEstadoCodigoQRRecarga(request)).ReturnsAsync(respuesta);

            // Act
            var result = await _controller.ConsultaEstadoCodigoQRRecarga(request);

            // Assert
            Assert.That(result, Is.EqualTo(respuesta));
            Assert.That(result.Resultado.EstadoCodigoQR, Is.EqualTo(EnumEstadoCodigoQR.EnProceso));
        }
    }
}