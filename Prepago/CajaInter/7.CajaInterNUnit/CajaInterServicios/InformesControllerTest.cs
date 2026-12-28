using _1.CajaInterServicios.Controllers;
using _3.CajaInterNegocio.Interface;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Generico;
using Moq;
using System.Net;

namespace _7.CajaInterNUnit.CajaInterServicios
{
    public class InformesControllerTest
    {
        private Mock<INegocioInformes> _negocioMock;
        private InformesController _controller;

        [SetUp]
        public void Setup()
        {
            _negocioMock = new Mock<INegocioInformes>();
            _controller = new InformesController(_negocioMock.Object);
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_CuandoNegocioEsExitoso_RetornaRespuestaDelNegocio()
        {
            // Arrange
            var request = new RequestInformeDescuentoCliente
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                Cedula = "123456789",
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            var respuestaNegocio = new RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>
            {
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se encontraron descuentos aplicados.",
                Descripcion = "Consulta exitosa.",
                Resultado = ResultadoPaginado<ResponseInformeDescuentoCliente>.CrearPaginado(
                    new List<ResponseInformeDescuentoCliente>
                    {
                        new ResponseInformeDescuentoCliente
                        {
                            DescuentoFlete = 100,
                            TipoDescuento = "Automático"
                        }
                    },
                    numeroPagina: 1,
                    tamanioPagina: 10,
                    elementos: 1)
            };

            _negocioMock
                .Setup(n => n.ObtenerInformeDescuentoCliente(request))
                .ReturnsAsync(respuestaNegocio);

            // Act
            var result = await _controller.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(result, Is.EqualTo(respuestaNegocio));
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(result.Resultado!.ListaResultado, Has.Count.EqualTo(1));
            _negocioMock.Verify(n => n.ObtenerInformeDescuentoCliente(request), Times.Once);
        }

        [Test]
        public async Task ObtenerPeriodosDescuento_RetornaRespuestaDelNegocio()
        {
            var respuestaNegocio = new RespuestaGeneral<List<ResponsePeriodoProcesado>>
            {
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se encontraron periodos procesados.",
                Resultado =
                [
                    new ResponsePeriodoProcesado
                    {
                        IdPeriodo = 10,
                        FechaInicioPeriodo = new DateTime(2025, 1, 1),
                        FechaFinPeriodo = new DateTime(2025, 1, 31)
                    }
                ]
            };

            _negocioMock
                .Setup(n => n.ObtenerPeriodosDescuento(2025))
                .ReturnsAsync(respuestaNegocio);

            RespuestaGeneral<List<ResponsePeriodoProcesado>> result = await _controller.ObtenerPeriodosDescuento(2025);

            Assert.That(result, Is.EqualTo(respuestaNegocio));
            Assert.That(result.Resultado, Has.Count.EqualTo(1));
            _negocioMock.Verify(n => n.ObtenerPeriodosDescuento(2025), Times.Once);
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_CuandoSinResultados_RetornaRespuestaDelNegocio()
        {
            // Arrange
            var request = new RequestInformeDescuentoCliente
            {
                FechaInicio = new DateTime(2025, 2, 1),
                FechaFinal = new DateTime(2025, 2, 28),
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            var respuestaNegocio = new RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>
            {
                Error = false,
                StatusCode = (int)HttpStatusCode.NoContent,
                Mensaje = "Sin resultados.",
                Descripcion = "No se encontraron descuentos aplicados con los filtros especificados.",
                Resultado = ResultadoPaginado<ResponseInformeDescuentoCliente>.CrearPaginado(
                    new List<ResponseInformeDescuentoCliente>(),
                    numeroPagina: 1,
                    tamanioPagina: 10,
                    elementos: 0)
            };

            _negocioMock
                .Setup(n => n.ObtenerInformeDescuentoCliente(It.IsAny<RequestInformeDescuentoCliente>()))
                .ReturnsAsync(respuestaNegocio);

            // Act
            var result = await _controller.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(result, Is.EqualTo(respuestaNegocio));
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
            Assert.That(result.Resultado!.ListaResultado, Is.Empty);
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_CuandoFechasInvalidas_RetornaBadRequest()
        {
            // Arrange
            var request = new RequestInformeDescuentoCliente
            {
                FechaInicio = new DateTime(2025, 3, 15),
                FechaFinal = new DateTime(2025, 3, 1)
            };

            var respuestaError = new RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>
            {
                Error = true,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Mensaje = "Parámetros inválidos.",
                Descripcion = "La fecha de inicio no puede ser mayor que la fecha final.",
                Resultado = null
            };

            _negocioMock
                .Setup(n => n.ObtenerInformeDescuentoCliente(request))
                .ReturnsAsync(respuestaError);

            // Act
            var result = await _controller.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(result.Resultado, Is.Null);
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_CuandoClienteNoExiste_RetornaNotFound()
        {
            // Arrange
            var request = new RequestInformeDescuentoCliente
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                Cedula = "999999999"
            };

            var respuestaNegocio = new RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>
            {
                Error = false,
                StatusCode = (int)HttpStatusCode.NotFound,
                Mensaje = "Cliente no encontrado.",
                Descripcion = "El cliente no existe en la base de prepago.",
                Resultado = null
            };

            _negocioMock
                .Setup(n => n.ObtenerInformeDescuentoCliente(request))
                .ReturnsAsync(respuestaNegocio);

            // Act
            var result = await _controller.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
            Assert.That(result.Mensaje, Is.EqualTo("Cliente no encontrado."));
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_RespuestaNula()
        {
            // Arrange
            var request = new RequestInformeDescuentoCliente
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31)
            };

            _negocioMock
                .Setup(n => n.ObtenerInformeDescuentoCliente(It.IsAny<RequestInformeDescuentoCliente>()))
                .ReturnsAsync((RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>)null!);

            // Act
            var result = await _controller.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void ObtenerInformeDescuentoCliente_ErrorNegocio_PropagaExcepcion()
        {
            // Arrange
            var request = new RequestInformeDescuentoCliente
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31)
            };

            _negocioMock
                .Setup(n => n.ObtenerInformeDescuentoCliente(It.IsAny<RequestInformeDescuentoCliente>()))
                .ThrowsAsync(new Exception("Error en negocio"));

            // Act & Assert
            var ex = Assert.ThrowsAsync<Exception>(async () =>
                await _controller.ObtenerInformeDescuentoCliente(request));

            Assert.That(ex!.Message, Is.EqualTo("Error en negocio"));
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_PasaRequestAlNegocio()
        {
            // Arrange
            var request = new RequestInformeDescuentoCliente
            {
                FechaInicio = new DateTime(2025, 6, 1),
                FechaFinal = new DateTime(2025, 6, 30),
                Cedula = "1122334455",
                NumeroPagina = 2,
                TamanoPagina = 25
            };

            _negocioMock
                .Setup(n => n.ObtenerInformeDescuentoCliente(It.IsAny<RequestInformeDescuentoCliente>()))
                .ReturnsAsync(new RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>
                {
                    StatusCode = (int)HttpStatusCode.OK,
                    Resultado = ResultadoPaginado<ResponseInformeDescuentoCliente>.CrearPaginado(
                        new List<ResponseInformeDescuentoCliente>(),
                        numeroPagina: 2,
                        tamanioPagina: 25,
                        elementos: 0)
                });

            // Act
            await _controller.ObtenerInformeDescuentoCliente(request);

            // Assert
            _negocioMock.Verify(n => n.ObtenerInformeDescuentoCliente(
                It.Is<RequestInformeDescuentoCliente>(r =>
                    r.FechaInicio == request.FechaInicio &&
                    r.FechaFinal == request.FechaFinal &&
                    r.Cedula == request.Cedula &&
                    r.NumeroPagina == request.NumeroPagina &&
                    r.TamanoPagina == request.TamanoPagina)),
                Times.Once);
        }

        [Test]
        public async Task ObtenerInformeDescuento_CuandoNegocioEsExitoso_RetornaRespuestaDelNegocio()
        {
            // Arrange
            var request = new RequestObtenerInformeDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                TipoInforme = EnumTipoInformeDescuento.InformeDescuentoCliente
            };

            var respuestaNegocio = new RespuestaGeneral<ResponseObtenerInformeDescuento>
            {
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Exportación exitosa.",
                Resultado = new ResponseObtenerInformeDescuento
                {
                    UrlDescarga = "https://signed.url",
                    CorreoDestinatario = "correo@test.com",
                    CorreoEnviado = true
                }
            };

            _negocioMock
                .Setup(n => n.ObtenerInformeDescuento(request))
                .ReturnsAsync(respuestaNegocio);

            // Act
            var result = await _controller.ObtenerInformeDescuento(request);

            // Assert
            Assert.That(result, Is.EqualTo(respuestaNegocio));
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(result.Resultado!.UrlDescarga, Is.EqualTo("https://signed.url"));
            _negocioMock.Verify(n => n.ObtenerInformeDescuento(request), Times.Once);
        }

        [Test]
        public async Task ObtenerInformeDescuento_CuandoFechasInvalidas_RetornaBadRequest()
        {
            var request = new RequestObtenerInformeDescuento
            {
                FechaInicio = new DateTime(2025, 3, 15),
                FechaFinal = new DateTime(2025, 3, 1),
                TipoInforme = EnumTipoInformeDescuento.InformeDescuentoCliente
            };

            var respuestaError = new RespuestaGeneral<ResponseObtenerInformeDescuento>
            {
                Error = true,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Mensaje = "Rango de fechas inválido.",
                Resultado = null
            };

            _negocioMock.Setup(n => n.ObtenerInformeDescuento(request)).ReturnsAsync(respuestaError);

            var result = await _controller.ObtenerInformeDescuento(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task ObtenerInformeDescuento_CuandoUsuarioNoAutenticado_RetornaUnauthorized()
        {
            var request = new RequestObtenerInformeDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                TipoInforme = EnumTipoInformeDescuento.InformeDescuentoCliente
            };

            _negocioMock.Setup(n => n.ObtenerInformeDescuento(request)).ReturnsAsync(
                new RespuestaGeneral<ResponseObtenerInformeDescuento>
                {
                    Error = true,
                    StatusCode = (int)HttpStatusCode.Unauthorized,
                    Mensaje = "Usuario no identificado.",
                    Resultado = null
                });

            var result = await _controller.ObtenerInformeDescuento(request);

            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task ObtenerInformeDescuento_CuandoSinResultados_RetornaNoContent()
        {
            var request = new RequestObtenerInformeDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                TipoInforme = EnumTipoInformeDescuento.InformeDescuentoCliente
            };

            _negocioMock.Setup(n => n.ObtenerInformeDescuento(request)).ReturnsAsync(
                new RespuestaGeneral<ResponseObtenerInformeDescuento>
                {
                    Error = false,
                    StatusCode = (int)HttpStatusCode.NoContent,
                    Mensaje = "Sin resultados.",
                    Resultado = null
                });

            var result = await _controller.ObtenerInformeDescuento(request);

            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
        }

        [Test]
        public async Task ObtenerInformeDescuento_RespuestaNula()
        {
            var request = new RequestObtenerInformeDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                TipoInforme = EnumTipoInformeDescuento.InformeDescuentoCliente
            };

            _negocioMock
                .Setup(n => n.ObtenerInformeDescuento(It.IsAny<RequestObtenerInformeDescuento>()))
                .ReturnsAsync((RespuestaGeneral<ResponseObtenerInformeDescuento>)null!);

            var result = await _controller.ObtenerInformeDescuento(request);

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ObtenerInformeDescuento_ErrorNegocio_PropagaExcepcion()
        {
            var request = new RequestObtenerInformeDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                TipoInforme = EnumTipoInformeDescuento.InformeDescuentoCliente
            };

            _negocioMock
                .Setup(n => n.ObtenerInformeDescuento(It.IsAny<RequestObtenerInformeDescuento>()))
                .ThrowsAsync(new Exception("Error en negocio"));

            var ex = Assert.ThrowsAsync<Exception>(async () =>
                await _controller.ObtenerInformeDescuento(request));

            Assert.That(ex!.Message, Is.EqualTo("Error en negocio"));
        }

        [Test]
        public async Task ObtenerInformeDescuento_PasaRequestAlNegocio()
        {
            var request = new RequestObtenerInformeDescuento
            {
                FechaInicio = new DateTime(2025, 6, 1),
                FechaFinal = new DateTime(2025, 6, 30),
                TipoInforme = EnumTipoInformeDescuento.InformeVentas,
                Cedula = "123456789",
                Guias = ["GUIA001", "GUIA002"]
            };

            _negocioMock
                .Setup(n => n.ObtenerInformeDescuento(It.IsAny<RequestObtenerInformeDescuento>()))
                .ReturnsAsync(new RespuestaGeneral<ResponseObtenerInformeDescuento>
                {
                    StatusCode = (int)HttpStatusCode.OK,
                    Resultado = new ResponseObtenerInformeDescuento()
                });

            await _controller.ObtenerInformeDescuento(request);

            _negocioMock.Verify(n => n.ObtenerInformeDescuento(
                It.Is<RequestObtenerInformeDescuento>(r =>
                    r.FechaInicio == request.FechaInicio &&
                    r.FechaFinal == request.FechaFinal &&
                    r.TipoInforme == request.TipoInforme &&
                    r.Cedula == request.Cedula &&
                    r.Guias!.SequenceEqual(request.Guias!))),
                Times.Once);
        }

        [Test]
        public async Task ObtenerInformeDetalladoVentasDescuento_CuandoNegocioEsExitoso_RetornaRespuestaDelNegocio()
        {
            var request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFin = new DateTime(2025, 1, 31),
                Pagina = 1,
                CantidadRegistros = 10
            };

            var respuestaNegocio = new RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>
            {
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Resultado = ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>.CrearPaginado(
                    new List<ResponseInformeDetalladoVentasDescuento>
                    {
                        new() { Guia = "GUIA001", ValorTotal = 1000 }
                    },
                    numeroPagina: 1,
                    tamanioPagina: 10,
                    elementos: 1)
            };

            _negocioMock
                .Setup(n => n.ObtenerDetalladoVentasDescuento(request))
                .ReturnsAsync(respuestaNegocio);

            var result = await _controller.ObtenerInformeDetalladoVentasDescuento(request);

            Assert.That(result, Is.EqualTo(respuestaNegocio));
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(result.Resultado!.ListaResultado, Has.Count.EqualTo(1));
            _negocioMock.Verify(n => n.ObtenerDetalladoVentasDescuento(request), Times.Once);
        }

        [Test]
        public async Task ObtenerInformeDetalladoVentasDescuento_CuandoFechasInvalidas_RetornaBadRequest()
        {
            var request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2025, 3, 15),
                FechaFin = new DateTime(2025, 3, 1)
            };

            _negocioMock.Setup(n => n.ObtenerDetalladoVentasDescuento(request)).ReturnsAsync(
                new RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>
                {
                    Error = true,
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Mensaje = "Rango de fechas inválido.",
                    Resultado = null
                });

            var result = await _controller.ObtenerInformeDetalladoVentasDescuento(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task ObtenerInformeDetalladoVentasDescuento_CuandoSinGuias_RetornaNotFound()
        {
            var request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFin = new DateTime(2025, 1, 31)
            };

            _negocioMock.Setup(n => n.ObtenerDetalladoVentasDescuento(request)).ReturnsAsync(
                new RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>
                {
                    Error = false,
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Mensaje = "Guías no encontradas.",
                    Resultado = ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>.CrearPaginado(new List<ResponseInformeDetalladoVentasDescuento>(), 1, 10, 0)
                });

            var result = await _controller.ObtenerInformeDetalladoVentasDescuento(request);

            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
            Assert.That(result.Resultado!.ListaResultado, Is.Empty);
        }

        [Test]
        public async Task ObtenerInformeDetalladoVentasDescuento_CuandoErrorCuentaEnvios_RetornaBadGateway()
        {
            var request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFin = new DateTime(2025, 1, 31)
            };

            _negocioMock.Setup(n => n.ObtenerDetalladoVentasDescuento(request)).ReturnsAsync(
                new RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>
                {
                    Error = true,
                    StatusCode = (int)HttpStatusCode.BadGateway,
                    Mensaje = "Error consultando Cuenta Envíos.",
                    Resultado = null
                });

            var result = await _controller.ObtenerInformeDetalladoVentasDescuento(request);

            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadGateway));
        }

        [Test]
        public async Task ObtenerInformeDetalladoVentasDescuento_RespuestaNula()
        {
            var request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFin = new DateTime(2025, 1, 31)
            };

            _negocioMock
                .Setup(n => n.ObtenerDetalladoVentasDescuento(It.IsAny<RequestDetalladoVentasDescuento>()))
                .ReturnsAsync((RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>)null!);

            var result = await _controller.ObtenerInformeDetalladoVentasDescuento(request);

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ObtenerInformeDetalladoVentasDescuento_ErrorNegocio_PropagaExcepcion()
        {
            var request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFin = new DateTime(2025, 1, 31)
            };

            _negocioMock
                .Setup(n => n.ObtenerDetalladoVentasDescuento(It.IsAny<RequestDetalladoVentasDescuento>()))
                .ThrowsAsync(new Exception("Error en negocio"));

            var ex = Assert.ThrowsAsync<Exception>(async () =>
                await _controller.ObtenerInformeDetalladoVentasDescuento(request));

            Assert.That(ex!.Message, Is.EqualTo("Error en negocio"));
        }

        [Test]
        public async Task ObtenerInformeDetalladoVentasDescuento_PasaRequestAlNegocio()
        {
            var request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2025, 6, 1),
                FechaFin = new DateTime(2025, 6, 30),
                Pagina = 2,
                CantidadRegistros = 5
            };

            _negocioMock
                .Setup(n => n.ObtenerDetalladoVentasDescuento(It.IsAny<RequestDetalladoVentasDescuento>()))
                .ReturnsAsync(new RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>
                {
                    StatusCode = (int)HttpStatusCode.OK,
                    Resultado = ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>.CrearPaginado(new List<ResponseInformeDetalladoVentasDescuento>(), 2, 5, 0)
                });

            await _controller.ObtenerInformeDetalladoVentasDescuento(request);

            _negocioMock.Verify(n => n.ObtenerDetalladoVentasDescuento(
                It.Is<RequestDetalladoVentasDescuento>(r =>
                    r.FechaInicio == request.FechaInicio &&
                    r.FechaFin == request.FechaFin &&
                    r.Pagina == request.Pagina &&
                    r.CantidadRegistros == request.CantidadRegistros)),
                Times.Once);
        }
    }
}
