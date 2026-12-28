using _1.DescuentoServicios.Controllers;
using _3.DescuentoNegocio.Interface;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Entidades.ProyeccionDescuento;
using _6.DescuentoTransversal.Enumerables;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using System;
using System.Net;
using System.Threading.Tasks;

namespace _7.DescuentoNUnit.DescuentoServicios
{
    public class ProcesamientoAutomaticoControllerTest
    {
        private Mock<INegocioProcesamientoAutomatico> _negocioMock;
        private Mock<ILogger<ProcesamientoAutomaticoController>> _loggerMock;
        private ProcesamientoAutomaticoController _controller;

        [SetUp]
        public void Setup()
        {
            _negocioMock = new Mock<INegocioProcesamientoAutomatico>();
            _loggerMock = new Mock<ILogger<ProcesamientoAutomaticoController>>();
            _controller = new ProcesamientoAutomaticoController(_negocioMock.Object, _loggerMock.Object);
        }

        #region EjecucionDescuentoAutomatico Tests

        [Test]
        public async Task EjecucionDescuentoAutomatico_RetornaOk()
        {
            // Arrange
            var respuestaEsperada = new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Proceso completado exitosamente",
                Descripcion = "Se ejecutó el descuento automático correctamente"
            };

            _negocioMock
                .Setup(n => n.EjecucionDescuentoAutomaticoHoy())
                .ReturnsAsync(respuestaEsperada);

            // Act
            RespuestaGeneral<bool> resultado = await _controller.EjecucionDescuentoAutomatico();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado, Is.Not.Null);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Mensaje, Is.EqualTo("Proceso completado exitosamente"));
            });

            _negocioMock.Verify(n => n.EjecucionDescuentoAutomaticoHoy(), Times.Once);
        }

        [Test]
        public async Task EjecucionDescuentoAutomatico_NegocioRetornaError_RetornaError()
        {
            // Arrange
            var respuestaError = new RespuestaGeneral<bool>
            {
                Resultado = false,
                Error = true,
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Mensaje = "Error al ejecutar descuento automático",
                Descripcion = "Error interno del servidor"
            };

            _negocioMock
                .Setup(n => n.EjecucionDescuentoAutomaticoHoy())
                .ReturnsAsync(respuestaError);

            // Act
            RespuestaGeneral<bool> resultado = await _controller.EjecucionDescuentoAutomatico();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado, Is.Not.Null);
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.Mensaje, Is.EqualTo("Error al ejecutar descuento automático"));
            });

            _negocioMock.Verify(n => n.EjecucionDescuentoAutomaticoHoy(), Times.Once);
        }

        [Test]
        public async Task EjecucionDescuentoAutomatico_NoHayPeriodos_RetornaNotFound()
        {
            // Arrange
            var respuestaEsperada = new RespuestaGeneral<bool>
            {
                Resultado = false,
                Error = false,
                StatusCode = (int)HttpStatusCode.NotFound,
                Mensaje = "No se encontraron periodos para ejecutar",
                Descripcion = "No se encontraron periodos para ejecutar"
            };

            _negocioMock
                .Setup(n => n.EjecucionDescuentoAutomaticoHoy())
                .ReturnsAsync(respuestaEsperada);

            // Act
            RespuestaGeneral<bool> resultado = await _controller.EjecucionDescuentoAutomatico();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado, Is.Not.Null);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.Mensaje, Is.EqualTo("No se encontraron periodos para ejecutar"));
            });

            _negocioMock.Verify(n => n.EjecucionDescuentoAutomaticoHoy(), Times.Once);
        }

        #endregion

        #region EjecucionDescuentoAutomaticoPorFecha Tests

        [Test]
        public async Task EjecucionDescuentoAutomaticoPorFecha_ConFecha_RetornaOk()
        {
            // Arrange
            DateTime fechaEjecucion = new DateTime(2025, 12, 15);
            var respuestaEsperada = new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Proceso completado exitosamente",
                Descripcion = "Se ejecutó el descuento automático correctamente"
            };

            _negocioMock
                .Setup(n => n.EjecucionDescuentoAutomaticoPorFecha(fechaEjecucion, null))
                .ReturnsAsync(respuestaEsperada);

            // Act
            RespuestaGeneral<bool> resultado = await _controller.EjecucionDescuentoAutomatico(fechaEjecucion);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado, Is.Not.Null);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Mensaje, Is.EqualTo("Proceso completado exitosamente"));
            });

            _negocioMock.Verify(n => n.EjecucionDescuentoAutomaticoPorFecha(It.Is<DateTime>(d => d == fechaEjecucion), null), Times.Once);
        }

        [Test]
        public async Task EjecucionDescuentoAutomaticoPorFecha_NegocioRetornaError_RetornaError()
        {
            // Arrange
            DateTime fechaEjecucion = new DateTime(2025, 12, 15);
            var respuestaError = new RespuestaGeneral<bool>
            {
                Resultado = false,
                Error = true,
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Mensaje = "Error al ejecutar descuento automático",
                Descripcion = "Error interno del servidor"
            };

            _negocioMock
                .Setup(n => n.EjecucionDescuentoAutomaticoPorFecha(fechaEjecucion, null))
                .ReturnsAsync(respuestaError);

            // Act
            RespuestaGeneral<bool> resultado = await _controller.EjecucionDescuentoAutomatico(fechaEjecucion);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado, Is.Not.Null);
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.Mensaje, Is.EqualTo("Error al ejecutar descuento automático"));
            });

            _negocioMock.Verify(n => n.EjecucionDescuentoAutomaticoPorFecha(
                It.Is<DateTime>(d => d == fechaEjecucion), null),
                Times.Once);
        }

        [Test]
        public async Task EjecucionDescuentoAutomaticoPorFecha_NoHayPeriodos_RetornaNotFound()
        {
            // Arrange
            DateTime fechaEjecucion = new DateTime(2025, 12, 15);
            var respuestaEsperada = new RespuestaGeneral<bool>
            {
                Resultado = false,
                Error = false,
                StatusCode = (int)HttpStatusCode.NotFound,
                Mensaje = "No se encontraron periodos para ejecutar",
                Descripcion = "No se encontraron periodos para ejecutar"
            };

            _negocioMock
                .Setup(n => n.EjecucionDescuentoAutomaticoPorFecha(fechaEjecucion, null))
                .ReturnsAsync(respuestaEsperada);

            // Act
            RespuestaGeneral<bool> resultado = await _controller.EjecucionDescuentoAutomatico(fechaEjecucion);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado, Is.Not.Null);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.Mensaje, Is.EqualTo("No se encontraron periodos para ejecutar"));
            });

            _negocioMock.Verify(n => n.EjecucionDescuentoAutomaticoPorFecha(
                It.Is<DateTime>(d => d == fechaEjecucion), null),
                Times.Once);
        }

        [Test]
        public async Task EjecucionDescuentoAutomaticoPorFecha_VerificaPasoParametros()
        {
            // Arrange
            DateTime fechaEjecucion = new DateTime(2025, 11, 1);
            var respuestaEsperada = new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK
            };

            _negocioMock
                .Setup(n => n.EjecucionDescuentoAutomaticoPorFecha(It.IsAny<DateTime>(), null))
                .ReturnsAsync(respuestaEsperada);

            // Act
            await _controller.EjecucionDescuentoAutomatico(fechaEjecucion);

            // Assert
            _negocioMock.Verify(n => n.EjecucionDescuentoAutomaticoPorFecha(
                It.Is<DateTime>(d => d == fechaEjecucion), null),
                Times.Once);
        }

        [Test]
        public async Task EjecucionDescuentoAutomaticoPorFecha_DiferentesFechas_RetornaCorrecto()
        {
            // Arrange
            DateTime fecha1 = new DateTime(2025, 1, 15);
            DateTime fecha2 = new DateTime(2025, 6, 15);
            DateTime fecha3 = new DateTime(2025, 12, 15);

            var respuestaEsperada = new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK
            };

            _negocioMock
                .Setup(n => n.EjecucionDescuentoAutomaticoPorFecha(It.IsAny<DateTime>(), null))
                .ReturnsAsync(respuestaEsperada);

            // Act & Assert
            var resultado1 = await _controller.EjecucionDescuentoAutomatico(fecha1);
            var resultado2 = await _controller.EjecucionDescuentoAutomatico(fecha2);
            var resultado3 = await _controller.EjecucionDescuentoAutomatico(fecha3);

            Assert.Multiple(() =>
            {
                Assert.That(resultado1.Resultado, Is.True);
                Assert.That(resultado2.Resultado, Is.True);
                Assert.That(resultado3.Resultado, Is.True);
            });

            _negocioMock.Verify(n => n.EjecucionDescuentoAutomaticoPorFecha(fecha1, null), Times.Once);
            _negocioMock.Verify(n => n.EjecucionDescuentoAutomaticoPorFecha(fecha2, null), Times.Once);
            _negocioMock.Verify(n => n.EjecucionDescuentoAutomaticoPorFecha(fecha3, null), Times.Once);
        }

        #endregion

        [Test]
        public async Task EvaluarBeneficiosCliente_ProcesoExitoso_RetornaOk()
        {
            // Arrange
            RequestEvaluarBeneficiosCliente request = new()
            {
                NumeroDocumento = "123456789",
                TipoDocumento = (EnumTipoDocumento)1,
                TipoPrepago = (EnumTipoPrepago)1,
                Concepto = EnumConceptoDescuento.Flete
            };

            RespuestaGeneral<ResponseDescuentoBeneficio> respuestaEsperada = new()
            {
                Resultado = new ResponseDescuentoBeneficio(),
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Consulta ejecutada correctamente.",
                Descripcion = "Exitoso"
            };

            _negocioMock
                .Setup(n => n.EvaluarDescuentosCliente(It.IsAny<RequestEvaluarBeneficiosCliente>()))
                .ReturnsAsync(respuestaEsperada);

            // Act
            RespuestaGeneral<ResponseDescuentoBeneficio> resultado = await _controller.EvaluarBeneficiosCliente(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado, Is.Not.Null);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Mensaje, Is.EqualTo("Consulta ejecutada correctamente."));
            });

            _negocioMock.Verify(n => n.EvaluarDescuentosCliente(It.Is<RequestEvaluarBeneficiosCliente>(req =>
                req.NumeroDocumento == request.NumeroDocumento &&
                req.TipoDocumento == request.TipoDocumento &&
                req.Concepto == request.Concepto)),
                Times.Once);
        }

        [Test]
        public async Task EvaluarBeneficiosCliente_NegocioRetornaError_RetornaError()
        {
            // Arrange
            RequestEvaluarBeneficiosCliente request = new()
            {
                NumeroDocumento = "987654321",
                TipoDocumento = (EnumTipoDocumento)1,
                TipoPrepago = (EnumTipoPrepago)1,
                Concepto = EnumConceptoDescuento.Flete
            };

            RespuestaGeneral<ResponseDescuentoBeneficio> respuestaError = new()
            {
                Resultado = null!,
                Error = true,
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Mensaje = "No se encontró un periodo de descuento automático activo.",
                Descripcion = "Error interno"
            };

            _negocioMock
                .Setup(n => n.EvaluarDescuentosCliente(It.IsAny<RequestEvaluarBeneficiosCliente>()))
                .ReturnsAsync(respuestaError);

            // Act
            RespuestaGeneral<ResponseDescuentoBeneficio> resultado = await _controller.EvaluarBeneficiosCliente(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado, Is.Not.Null);
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
                Assert.That(resultado.Resultado, Is.Null);
                Assert.That(resultado.Mensaje, Is.EqualTo("No se encontró un periodo de descuento automático activo."));
            });

            _negocioMock.Verify(n => n.EvaluarDescuentosCliente(It.Is<RequestEvaluarBeneficiosCliente>(req =>
                req.NumeroDocumento == request.NumeroDocumento &&
                req.TipoDocumento == request.TipoDocumento &&
                req.Concepto == request.Concepto)),
                Times.Once);
        }
    }
}
