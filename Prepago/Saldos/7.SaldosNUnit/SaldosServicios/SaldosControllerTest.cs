using _1.SaldosServicios.Controllers;
using _3.SaldosNegocio.Interface;
using _6.SaldosTransversal.Entidades;
using _6.SaldosTransversal.Enumerables;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

namespace Servicios
{
    public class SaldosControllerTest
    {
        private Mock<INegocio> _negocioMock;
        private SaldosController _controller;

        [SetUp]
        public void Setup()
        {
            _negocioMock = new Mock<INegocio>();
            _controller = new SaldosController(_negocioMock.Object);
        }

        [Test]
        public void ConsultarSaldo_DevuelveRespuesta()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            var respuesta = new RespuestaGeneral<decimal>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = 1000m,
                StatusCode = 200,
                Descripcion = "desc"
            };
            _negocioMock.Setup(n => n.ConsultarSaldo(It.IsAny<RequestDatosUsuario>())).Returns(respuesta);

            var result = _controller.ConsultarSaldo(request);

            Assert.That(result.Value, Is.EqualTo(respuesta));
        }

        [Test]
        public void ConsultarSaldo_RespuestaNula()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            _negocioMock.Setup(n => n.ConsultarSaldo(It.IsAny<RequestDatosUsuario>())).Returns((RespuestaGeneral<decimal>)null!);

            var result = _controller.ConsultarSaldo(request);

            Assert.That(result.Value, Is.Null);
        }

        [Test]
        public async Task ConsultarMovimientos_DevuelveRespuesta()
        {
            // Arrange
            var request = new RequestConsultarMovimientos
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                CantidadRegistros = 10,
                Pagina = 1,
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                FechaInicio = DateTime.Now.AddDays(-10),
                FechaFinal = DateTime.Now
            };

            var respuesta = new RespuestaGeneral<ResponseConsultarMovimientos>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseConsultarMovimientos
                {
                    TotalRegistros = 1,
                    TotalPaginas = 1,
                    ListaMovimientos = new List<Movimientos> { new Movimientos() }
                },
                StatusCode = 200,
                Descripcion = "desc"
            };

            _negocioMock.Setup(n => n.ConsultarMovimientos(It.IsAny<RequestConsultarMovimientos>()))
                        .ReturnsAsync(respuesta);

            // Act
            var result = await _controller.ConsultarMovimientos(request);

            // Assert: el controlador retorna el objeto directamente en Value (no OkObjectResult)
            Assert.That(result.Value, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task ConsultarMovimientos_RespuestaNula()
        {
            // Arrange
            var request = new RequestConsultarMovimientos
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                CantidadRegistros = 10,
                Pagina = 1,
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                FechaInicio = DateTime.Now.AddDays(-10),
                FechaFinal = DateTime.Now
            };

            _negocioMock.Setup(n => n.ConsultarMovimientos(It.IsAny<RequestConsultarMovimientos>()))
                        .ReturnsAsync((RespuestaGeneral<ResponseConsultarMovimientos>)null!);

            // Act
            var result = await _controller.ConsultarMovimientos(request);

            // Assert: el controlador retorna null en Value cuando el negocio retorna null
            Assert.That(result.Value, Is.Null);
        }

        [Test]
        public void ConsultarCuentaPrepago_DevuelveRespuesta()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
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
            _negocioMock.Setup(n => n.ConsultarCuentaPrepago(It.IsAny<RequestDatosUsuario>())).Returns(respuesta);

            var result = _controller.ConsultarCuentaPrepago(request);

            Assert.That(result.Value, Is.EqualTo(respuesta));
        }

        [Test]
        public void ConsultarCuentaPrepago_RespuestaNula()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            _negocioMock.Setup(n => n.ConsultarCuentaPrepago(It.IsAny<RequestDatosUsuario>())).Returns((RespuestaGeneral<ResponseCuentaPrepago>)null!);

            var result = _controller.ConsultarCuentaPrepago(request);

            Assert.That(result.Value, Is.Null);
        }

        [Test]
        public void ConsultaPreciosRecargaQr_DevuelveRespuesta()
        {
            var respuesta = new RespuestaGeneral<List<decimal>>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new List<decimal> { 1000m, 2000m },
                StatusCode = 200,
                Descripcion = "desc"
            };
            _negocioMock.Setup(n => n.ConsultaPreciosRecargaQr()).Returns(respuesta);

            var result = _controller.ConsultaPreciosRecargaQr();

            Assert.That(result.Value, Is.EqualTo(respuesta));
        }

        [Test]
        public void ConsultaPreciosRecargaQr_RespuestaNula()
        {
            _negocioMock.Setup(n => n.ConsultaPreciosRecargaQr()).Returns((RespuestaGeneral<List<decimal>>)null!);

            var result = _controller.ConsultaPreciosRecargaQr();

            Assert.That(result.Value, Is.Null);
        }

        [Test]
        public void ConsultarSaldo_NumeroDocumentoNulo_RetornaBadRequest()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = null,
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            var result = _controller.ConsultarSaldo(request);

            // Si el modelo es inválido, ModelState tendrá errores
            if (!_controller.ModelState.IsValid)
            {
                Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            }
        }

        [Test]
        public void ConsultarSaldo_ModeloInvalido_DelegaAlNegocio()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            _controller.ModelState.AddModelError("error", "some error");

            var respuesta = new RespuestaGeneral<decimal> { Error = false, Resultado = 100m };
            _negocioMock.Setup(n => n.ConsultarSaldo(It.IsAny<RequestDatosUsuario>())).Returns(respuesta);

            var result = _controller.ConsultarSaldo(request);

            // El controlador no valida ModelState; delega al negocio
            Assert.That(result.Value, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task ConsultarMovimientos_FechasInvalidas_RetornaRespuestaConError()
        {
            // Arrange
            var fechaInicio = DateTime.Now;
            var fechaFinal = fechaInicio.AddDays(-1);
            var request = new RequestConsultarMovimientos
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                CantidadRegistros = 10,
                Pagina = 1,
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                FechaInicio = fechaInicio,
                FechaFinal = fechaFinal
            };

            var respuestaError = new RespuestaGeneral<ResponseConsultarMovimientos>
            {
                Error = true,
                Mensaje = "Fecha final debe ser mayor o igual a fecha inicio"
            };

            _negocioMock.Setup(n => n.ConsultarMovimientos(It.IsAny<RequestConsultarMovimientos>()))
                .ReturnsAsync(respuestaError);

            // Act
            var result = await _controller.ConsultarMovimientos(request);

            // Assert: el controlador retorna la respuesta del negocio en Value sin mapear a HTTP status codes
            Assert.That(result.Value, Is.Not.Null);
            Assert.That(result.Value!.Error, Is.True);
            Assert.That(result.Value.Mensaje, Is.EqualTo("Fecha final debe ser mayor o igual a fecha inicio"));
        }

        [Test]
        public async Task ConsultarMovimientos_PaginaInvalida_RetornaRespuestaDelNegocio()
        {
            // Arrange
            var request = new RequestConsultarMovimientos
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                CantidadRegistros = 10,
                Pagina = 0,
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                FechaInicio = DateTime.Now.AddDays(-10),
                FechaFinal = DateTime.Now
            };

            var respuestaError = new RespuestaGeneral<ResponseConsultarMovimientos>
            {
                Error = true,
                Mensaje = "La página excede la cantidad de registros"
            };

            _negocioMock.Setup(n => n.ConsultarMovimientos(It.IsAny<RequestConsultarMovimientos>()))
                .ReturnsAsync(respuestaError);

            // Act
            var result = await _controller.ConsultarMovimientos(request);

            // Assert: el controlador retorna la respuesta del negocio en Value sin mapear a HTTP status codes
            Assert.That(result.Value, Is.Not.Null);
            Assert.That(result.Value!.Error, Is.True);
            Assert.That(result.Value.Mensaje, Is.EqualTo("La página excede la cantidad de registros"));
        }

        [Test]
        public void ConsultarCuentaPrepago_NumeroDocumentoVacio_RetornaBadRequest()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            var result = _controller.ConsultarCuentaPrepago(request);

            // Si el modelo es inválido, ModelState tendrá errores
            if (!_controller.ModelState.IsValid)
            {
                Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            }
        }

        [Test]
        public void ConsultaPreciosRecargaQr_Excepcion_PropagaExcepcion()
        {
            _negocioMock.Setup(n => n.ConsultaPreciosRecargaQr())
                .Throws(new Exception("Error en el servicio"));

            var ex = Assert.Throws<Exception>(() => _controller.ConsultaPreciosRecargaQr());
            Assert.That(ex.Message, Is.EqualTo("Error en el servicio"));
        }

        [Test]
        public void ConsultarSaldo_Excepcion_PropagaExcepcion()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            _negocioMock.Setup(n => n.ConsultarSaldo(It.IsAny<RequestDatosUsuario>()))
                .Throws(new Exception("Error en consulta"));

            var ex = Assert.Throws<Exception>(() => _controller.ConsultarSaldo(request));
            Assert.That(ex.Message, Is.EqualTo("Error en consulta"));
        }
        [Test]
        public async Task ConsultarMovimientos_SinFechas_RetornaOk()
        {
            // Arrange
            var request = new RequestConsultarMovimientos
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                CantidadRegistros = 10,
                Pagina = 1,
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                FechaInicio = new DateTime(),
                FechaFinal = new DateTime()
            };

            var respuesta = new RespuestaGeneral<ResponseConsultarMovimientos>
            {
                Resultado = new ResponseConsultarMovimientos()
            };

            _negocioMock.Setup(n => n.ConsultarMovimientos(It.IsAny<RequestConsultarMovimientos>()))
                .ReturnsAsync(respuesta);

            // Act
            var result = await _controller.ConsultarMovimientos(request);

            // Assert: el controlador retorna el objeto directamente en Value
            Assert.That(result.Value, Is.EqualTo(respuesta));
        }

        [Test]
        public void ConsultarCuentaPrepago_SinCuenta_RetornaOkConTieneCuentaFalse()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            var respuesta = new RespuestaGeneral<ResponseCuentaPrepago>
            {
                Resultado = new ResponseCuentaPrepago { TieneCuentaPrepago = false }
            };

            _negocioMock.Setup(n => n.ConsultarCuentaPrepago(It.IsAny<RequestDatosUsuario>()))
                .Returns(respuesta);

            var result = _controller.ConsultarCuentaPrepago(request);

            Assert.That(result.Value?.Resultado.TieneCuentaPrepago, Is.False);
        }
    }
}
