using _1.CajaInterServicios.Controllers;
using _2.CajaInterContratosDatos.ModelosPrepago;
using _3.CajaInterNegocio.Interface;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Generico;
using _6.CajaInterTransversal.Interface;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Net;

namespace _7.CajaInterNUnit.CanjaInterServicio
{
    public class CajaInterControllerTest
    {
        private Mock<INegocio> _negocioMock;
        private Mock<IUtilidades> _utilidadesMock;
        private CajaInterController _controller;

        [SetUp]
        public void Setup()
        {
            _negocioMock = new Mock<INegocio>();
            _utilidadesMock = new Mock<IUtilidades>();
            _controller = new CajaInterController(_negocioMock.Object, _utilidadesMock.Object);
        }

        [Test]
        public async Task ObtenerArchivoDistribucionPagosPendientes_UsuarioValido_ArchivoGenerado()
        {
            // Arrange
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(new DateTime(2025, 6, 16));
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("Reporte");
            _negocioMock.Setup(n => n.ObtenerArchivoDistribucionPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
                .ReturnsAsync(new byte[] { 1, 2, 3 });

            // Act
            var result = await _controller.ObtenerArchivoDistribucionPagosPendientes(DateTime.Now, DateTime.Now);

            // Assert
            var fileResult = result as FileContentResult;
            Assert.That(fileResult, Is.Not.Null);
            Assert.That(fileResult.ContentType, Is.EqualTo("application/zip"));
            Assert.That(fileResult.FileDownloadName, Does.Contain("Reporte_"));
            Assert.That(fileResult.FileContents, Is.EquivalentTo(new byte[] { 1, 2, 3 }));
        }

        [Test]
        public async Task ObtenerArchivoDistribucionPagosPendientes_UsuarioValido_SinDatos()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("Reporte");
            _negocioMock.Setup(n => n.ObtenerArchivoDistribucionPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
                .ReturnsAsync(Array.Empty<byte>());

            var result = await _controller.ObtenerArchivoDistribucionPagosPendientes(DateTime.Now, DateTime.Now);

            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test]
        public async Task ObtenerArchivoDistribucionPagosPendientes_UsuarioInvalido()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(string.Empty);

            var result = await _controller.ObtenerArchivoDistribucionPagosPendientes(DateTime.Now, DateTime.Now);

            Assert.That(result, Is.TypeOf<UnauthorizedObjectResult>());
        }

        [Test]
        public async Task ObtenerConsolidadoDistribucionPagosPendientes_DevuelveRespuesta()
        {
            var respuesta = new RespuestaGeneral<List<ResponseReportePagosPendientes>>
            {
                Error = false,
                Mensaje = "ok",
                StatusCode = 200,
                Resultado = new List<ResponseReportePagosPendientes> // Cambiar 'Datos' por 'Resultado'
                {
                    new ResponseReportePagosPendientes { ValorPendiente = 1000 }
                }
            };
            _negocioMock.Setup(n => n.ObtenerConsolidadoDistribucionPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(respuesta);

            var result = await _controller.ObtenerConsolidadoDistribucionPagosPendientes(DateTime.Now, DateTime.Now);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task ObtenerPagosPendientes_DevuelveRespuesta()
        {
            var request = new RequestReportePagosPendientesTransferencias
            {
                FechaInicial = DateTime.Now,
                FechaFinal = DateTime.Now,
                Entidad = "Banco XYZ",
                NumeroPagina = 1,
                TamanioPagina = 10
            };

            var respuesta = new RespuestaGeneral<ResultadoPaginado<ResponseReportePagosPendientesTransferencias>>
            {
                Error = false,
                Mensaje = "ok",
                StatusCode = 200,
                Resultado = ResultadoPaginado<ResponseReportePagosPendientesTransferencias>.CrearPaginado(
                    new List<ResponseReportePagosPendientesTransferencias>
                    {
                        new ResponseReportePagosPendientesTransferencias { Valor = 100 }
                    },
                    numeroPagina: 1,
                    tamanioPagina: 10,
                    elementos: 1
                )
            };

            _negocioMock.Setup(n => n.ObtenerPagosPendientes(It.IsAny<RequestReportePagosPendientesTransferencias>()))
                .ReturnsAsync(respuesta);

            var result = await _controller.ObtenerPagosPendientes(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task ObtenerArchivoPagosPendientes_UsuarioValido_ArchivoGenerado()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("Reporte");
            _negocioMock.Setup(n => n.ObtenerArchivoPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new byte[] { 1, 2, 3 });

            var result = await _controller.ObtenerArchivoPagosPendientes(DateTime.Now, DateTime.Now, "Banco");

            Assert.That(result, Is.TypeOf<FileContentResult>());
        }

        [Test]
        public async Task ObtenerArchivoPagosPendientes_UsuarioValido_SinDatos()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("Reporte");
            _negocioMock.Setup(n => n.ObtenerArchivoPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(Array.Empty<byte>());

            var result = await _controller.ObtenerArchivoPagosPendientes(DateTime.Now, DateTime.Now, "Banco");

            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test]
        public async Task ObtenerArchivoPagosPendientes_UsuarioInvalido()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(string.Empty);

            var result = await _controller.ObtenerArchivoPagosPendientes(DateTime.Now, DateTime.Now, "Banco");

            Assert.That(result, Is.TypeOf<UnauthorizedObjectResult>());
        }

        [Test]
        public async Task ObtenerPagosPendientes_FechasExtremas_RetornaResultadoValido()
        {
            var request = new RequestReportePagosPendientesTransferencias
            {
                FechaInicial = DateTime.MinValue, // Fecha mínima posible
                FechaFinal = DateTime.MaxValue,   // Fecha máxima posible
                Entidad = "Banco XYZ",
                NumeroPagina = 1,
                TamanioPagina = 10
            };

            _negocioMock.Setup(n => n.ObtenerPagosPendientes(It.IsAny<RequestReportePagosPendientesTransferencias>()))
                .ReturnsAsync(new RespuestaGeneral<ResultadoPaginado<ResponseReportePagosPendientesTransferencias>>
                {
                    Error = false,
                    Resultado = ResultadoPaginado<ResponseReportePagosPendientesTransferencias>.CrearPaginado(
                        new List<ResponseReportePagosPendientesTransferencias>(), 1, 10, 0)
                });

            var result = await _controller.ObtenerPagosPendientes(request);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Error, Is.False);
            Assert.That(result.Resultado.ListaResultado.Count, Is.EqualTo(0));
        }

        [Test]
        public async Task ObtenerPagosPendientes_PaginacionExtrema_ComportamientoCorrecto()
        {
            // Caso 1: Página 0 (debería manejarse como página 1)
            var request1 = new RequestReportePagosPendientesTransferencias
            {
                NumeroPagina = 0,
                TamanioPagina = int.MaxValue
            };

            // Caso 2: Tamaño de página excesivo
            var request2 = new RequestReportePagosPendientesTransferencias
            {
                NumeroPagina = 1,
                TamanioPagina = 10000 // Valor muy alto
            };

            // Configurar mock para ambos casos
            _negocioMock.Setup(n => n.ObtenerPagosPendientes(It.IsAny<RequestReportePagosPendientesTransferencias>()))
                .ReturnsAsync((RequestReportePagosPendientesTransferencias req) =>
                    new RespuestaGeneral<ResultadoPaginado<ResponseReportePagosPendientesTransferencias>>
                    {
                        Resultado = ResultadoPaginado<ResponseReportePagosPendientesTransferencias>.CrearPaginado(
                            new List<ResponseReportePagosPendientesTransferencias>(),
                            req.NumeroPagina <= 0 ? 1 : req.NumeroPagina,
                            req.TamanioPagina > 100 ? 100 : req.TamanioPagina,
                            0)
                    });

            // Ejecutar y verificar
            var result1 = await _controller.ObtenerPagosPendientes(request1);
            Assert.That(result1.Resultado.PaginaActual, Is.EqualTo(1));

            var result2 = await _controller.ObtenerPagosPendientes(request2);
            Assert.That(result2.Resultado.TamanioPagina, Is.LessThanOrEqualTo(100));
        }

        [Test]
        public async Task ObtenerArchivoPagosPendientes_ArchivoMuyGrande_ComportamientoCorrecto()
        {
            // Arrange: Reducir el tamaño del archivo para la prueba (5MB en lugar de 50MB)
            var largeFile = new byte[1024 * 1024 * 5]; // 5MB
            new Random().NextBytes(largeFile);

            var fechaValida = new DateTime(2025, 6, 15);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaValida);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("Reporte");

            _negocioMock.Setup(n => n.ObtenerArchivoPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(largeFile);

            var result = await _controller.ObtenerArchivoPagosPendientes(DateTime.Now, DateTime.Now, "Banco");

            // Assert
            var fileResult = result as FileContentResult;
            Assert.That(fileResult, Is.Not.Null);
            Assert.That(fileResult.FileContents.Length, Is.EqualTo(largeFile.Length));
            Assert.That(fileResult.ContentType, Is.EqualTo("application/zip"));
        }

        [Test]
        public async Task ObtenerArchivoPagosPendientes_NombresEntidadExtremos_ComportamientoCorrecto()
        {
            var casos = new[] {
                "", " ", new string('A', 100), "Banco@123#!$%", "銀行"
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("Reporte");

            foreach (var entidad in casos)
            {
                _negocioMock.Setup(n => n.ObtenerArchivoPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>(), entidad, It.IsAny<string>()))
                    .ReturnsAsync(new byte[] { 1, 2, 3 });

                var result = await _controller.ObtenerArchivoPagosPendientes(DateTime.Now, DateTime.Now, entidad);

                Assert.That(result, Is.TypeOf<FileContentResult>());
            }
        }

        [Test]
        public void ObtenerConsolidadoDistribucionPagosPendientes_ErrorInesperado_PropagaExcepcion()
        {
            _negocioMock.Setup(n => n.ObtenerConsolidadoDistribucionPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ThrowsAsync(new Exception("Error inesperado"));

            var ex = Assert.ThrowsAsync<Exception>(async () => await _controller.ObtenerConsolidadoDistribucionPagosPendientes(DateTime.Now, DateTime.Now));
            Assert.That(ex.Message, Is.EqualTo("Error inesperado"));
        }

        [Test]
        public async Task ObtenerPagosPendientes_RequestsConcurrentes_ComportamientoCorrecto()
        {
            _negocioMock.Setup(n => n.ObtenerPagosPendientes(It.IsAny<RequestReportePagosPendientesTransferencias>()))
                .ReturnsAsync(new RespuestaGeneral<ResultadoPaginado<ResponseReportePagosPendientesTransferencias>>
                {
                    Resultado = ResultadoPaginado<ResponseReportePagosPendientesTransferencias>.CrearPaginado(
                        new List<ResponseReportePagosPendientesTransferencias> { new() }, 1, 10, 1)
                });

            var tasks = new List<Task>();
            for (int i = 0; i < 100; i++)
            {
                tasks.Add(Task.Run(async () => {
                    var result = await _controller.ObtenerPagosPendientes(new RequestReportePagosPendientesTransferencias());
                    Assert.That(result, Is.Not.Null);
                }));
            }

            await Task.WhenAll(tasks);
        }

        [Test]
        public async Task ObtenerConsolidadoDistribucionPagosPendientes_RespuestaNula()
        {
            _negocioMock.Setup(n => n.ObtenerConsolidadoDistribucionPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync((RespuestaGeneral<List<ResponseReportePagosPendientes>>)null!);

            var result = await _controller.ObtenerConsolidadoDistribucionPagosPendientes(DateTime.Now, DateTime.Now);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task ObtenerPagosPendientes_RespuestaNula()
        {
            var request = new RequestReportePagosPendientesTransferencias();
            _negocioMock.Setup(n => n.ObtenerPagosPendientes(It.IsAny<RequestReportePagosPendientesTransferencias>()))
                .ReturnsAsync((RespuestaGeneral<ResultadoPaginado<ResponseReportePagosPendientesTransferencias>>)null!);

            var result = await _controller.ObtenerPagosPendientes(request);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task ObtenerArchivoPagosPendientes_EntidadNula_ArchivoGenerado()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("Reporte");
            _negocioMock.Setup(n => n.ObtenerArchivoPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>(), null, It.IsAny<string>()))
                .ReturnsAsync(new byte[] { 1, 2, 3 });

            var result = await _controller.ObtenerArchivoPagosPendientes(DateTime.Now, DateTime.Now, null);

            Assert.That(result, Is.TypeOf<FileContentResult>());
        }

        [Test]
        public void ObtenerArchivoPagosPendientes_Excepcion_PropagaExcepcion()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("Reporte");
            _negocioMock.Setup(n => n.ObtenerArchivoPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>()))
                .ThrowsAsync(new Exception("Error interno"));

            var ex = Assert.ThrowsAsync<Exception>(async () => await _controller.ObtenerArchivoPagosPendientes(DateTime.Now, DateTime.Now, "Banco"));
            Assert.That(ex.Message, Is.EqualTo("Error interno"));
        }

        [Test]
        public async Task ObtenerArchivoDistribucionPagosPendientes_Excepcion_PropagaExcepcion()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("Reporte");
            _negocioMock.Setup(n => n.ObtenerArchivoDistribucionPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
                .ThrowsAsync(new Exception("Error interno"));

            var ex = Assert.ThrowsAsync<Exception>(async () => await _controller.ObtenerArchivoDistribucionPagosPendientes(DateTime.Now, DateTime.Now));
            Assert.That(ex.Message, Is.EqualTo("Error interno"));
        }

        [Test]
        public async Task ObtenerArchivoDistribucionPagosPendientes_ArchivoVacio_RetornaOkConMensaje()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("Reporte");
            _negocioMock.Setup(n => n.ObtenerArchivoDistribucionPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
                .ReturnsAsync(Array.Empty<byte>());

            var result = await _controller.ObtenerArchivoDistribucionPagosPendientes(DateTime.Now, DateTime.Now);

            var okResult = result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            var respuesta = okResult.Value as RespuestaGeneral<bool>;
            Assert.That(respuesta?.Mensaje, Is.EqualTo("No se encontró información"));
        }

        [Test]
        public void ObtenerConsolidadoDistribucionPagosPendientes_ErrorNegocio_PropagaExcepcion()
        {
            _negocioMock.Setup(n => n.ObtenerConsolidadoDistribucionPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ThrowsAsync(new Exception("Error en negocio"));

            var ex = Assert.ThrowsAsync<Exception>(async () => await _controller.ObtenerConsolidadoDistribucionPagosPendientes(DateTime.Now, DateTime.Now));
            Assert.That(ex.Message, Is.EqualTo("Error en negocio"));
        }

        [Test]
        public async Task ObtenerPagosPendientes_DatosInvalidos_RetornaBadRequest()
        {
            var request = new RequestReportePagosPendientesTransferencias
            {
                FechaInicial = DateTime.Now.AddDays(1),
                FechaFinal = DateTime.Now
            };
            var respuestaError = new RespuestaGeneral<ResultadoPaginado<ResponseReportePagosPendientesTransferencias>>
            {
                Error = true,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Mensaje = "Las fechas son inválidas."
            };
            _negocioMock.Setup(n => n.ObtenerPagosPendientes(request)).ReturnsAsync(respuestaError);

            var result = await _controller.ObtenerPagosPendientes(request);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task ObtenerArchivoPagosPendientes_EntidadVacia_ProcesaCorrectamente()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("Reporte");
            _negocioMock.Setup(n => n.ObtenerArchivoPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>(), "", It.IsAny<string>()))
                .ReturnsAsync(new byte[] { 1, 2, 3 });

            var result = await _controller.ObtenerArchivoPagosPendientes(DateTime.Now, DateTime.Now, "");

            Assert.That(result, Is.TypeOf<FileContentResult>());
        }

        [Test]
        public async Task ObtenerListaPagosRealizados_Success_RetornaLista()
        {
            var expected = new RespuestaGeneral<List<ResponseReportePagosRealizadosDashboard>>
            {
                Resultado = new List<ResponseReportePagosRealizadosDashboard>
                {
                    new ResponseReportePagosRealizadosDashboard { ValorTotal = 1000 } // Cambiar 'Valor' por 'ValorTotal'
                }
            };
            _negocioMock.Setup(n => n.ObtenerPagosRealizados(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(expected);

            var result = await _controller.ObtenerPagosRealizados(DateTime.Now, DateTime.Now);

            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public async Task ObtenerArchivoPagosRealizados_UsuarioInvalido_RetornaUnauthorized()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(string.Empty);

            var result = await _controller.ObtenerArchivoPagosRealizados(DateTime.Now, DateTime.Now);

            Assert.That(result, Is.TypeOf<UnauthorizedObjectResult>());
        }

        [Test]
        public void ObtenerArchivoTiempoPago_Excepcion_PropagaExcepcion()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("TiempoPago");
            _negocioMock.Setup(n => n.ObtenerArchivoTiempoPago(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
                .ThrowsAsync(new Exception("Error"));

            var ex = Assert.ThrowsAsync<Exception>(async () => await _controller.ObtenerArchivoTiempoPago(DateTime.Now, DateTime.Now));
            Assert.That(ex.Message, Is.EqualTo("Error"));
        }

        [Test]
        public async Task ObtenerTiempoPago_Success_RetornaValorPositivo()
        {
            _negocioMock.Setup(n => n.ObtenerTiemposPagos(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new RespuestaGeneral<int> { Resultado = 5 });

            var result = await _controller.ObtenerTiempoPago(DateTime.Now, DateTime.Now);

            Assert.That(result.Resultado, Is.GreaterThan(0));
        }

        [Test]
        public async Task ObtenerDineroMovido_DevuelveRespuesta()
        {
            var respuesta = new RespuestaGeneral<List<ResponseDineroMovido>>
            {
                Error = false,
                Mensaje = "ok",
                StatusCode = 200,
                Resultado = new List<ResponseDineroMovido> { new ResponseDineroMovido() }
            };
            _negocioMock.Setup(n => n.ObtenerDineroMovido(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(respuesta);

            var result = await _controller.ObtenerDineroMovido(DateTime.Now, DateTime.Now);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task ObtenerDineroMovido_RespuestaNula()
        {
            _negocioMock.Setup(n => n.ObtenerDineroMovido(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync((RespuestaGeneral<List<ResponseDineroMovido>>)null!);

            var result = await _controller.ObtenerDineroMovido(DateTime.Now, DateTime.Now);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task ObtenerArchivoDineroMovido_UsuarioValido_ArchivoGenerado()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("DineroMovido");
            _negocioMock.Setup(n => n.ObtenerArchivoDineroMovido(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
                .ReturnsAsync(new byte[] { 1, 2, 3 });

            var result = await _controller.ObtenerArchivoDineroMovido(DateTime.Now, DateTime.Now);

            Assert.That(result, Is.TypeOf<FileContentResult>());
        }

        [Test]
        public async Task ObtenerArchivoDineroMovido_UsuarioValido_SinDatos()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("DineroMovido");
            _negocioMock.Setup(n => n.ObtenerArchivoDineroMovido(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
                .ReturnsAsync(Array.Empty<byte>());

            var result = await _controller.ObtenerArchivoDineroMovido(DateTime.Now, DateTime.Now);

            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test]
        public async Task ObtenerArchivoDineroMovido_UsuarioInvalido()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(string.Empty);

            var result = await _controller.ObtenerArchivoDineroMovido(DateTime.Now, DateTime.Now);

            Assert.That(result, Is.TypeOf<UnauthorizedObjectResult>());
        }

        [Test]
        public async Task ObtenerArchivoDineroMovido_Excepcion_PropagaExcepcion()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("DineroMovido");
            _negocioMock.Setup(n => n.ObtenerArchivoDineroMovido(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
                .ThrowsAsync(new Exception("Error interno"));

            var ex = Assert.ThrowsAsync<Exception>(async () => await _controller.ObtenerArchivoDineroMovido(DateTime.Now, DateTime.Now));
            Assert.That(ex.Message, Is.EqualTo("Error interno"));
        }

        [Test]
        public async Task ObtenerArchivoMovimientoCajaInterpay_UsuarioValido_ArchivoGenerado()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("CajaInterpay");
            _negocioMock.Setup(n => n.ObtenerArchivoCajaInterpay(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<EnumTipoMovimiento?>(), It.IsAny<EnumNaturalezaMovimiento?>(), null, null))
                .ReturnsAsync(new byte[] { 1, 2, 3 });

            var result = await _controller.ObtenerArchivoMovimientoCajaInterpay(DateTime.Now, DateTime.Now, EnumTipoMovimiento.RecargaQR, EnumNaturalezaMovimiento.Ingreso, null, null);

            Assert.That(result, Is.TypeOf<FileContentResult>());
        }

        [Test]
        public async Task ObtenerArchivoMovimientoCajaInterpay_UsuarioInvalido()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(string.Empty);

            var result = await _controller.ObtenerArchivoMovimientoCajaInterpay(DateTime.Now, DateTime.Now, null, null, null, null);

            Assert.That(result, Is.TypeOf<UnauthorizedObjectResult>());
        }

        [Test]
        public async Task ObtenerArchivoMovimientoCajaInterpay_Excepcion_PropagaExcepcion()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("CajaInterpay");
            _negocioMock.Setup(n => n.ObtenerArchivoCajaInterpay(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<EnumTipoMovimiento?>(), It.IsAny<EnumNaturalezaMovimiento?>(), null, null))
                .ThrowsAsync(new Exception("Error interno"));

            var ex = Assert.ThrowsAsync<Exception>(async () => await _controller.ObtenerArchivoMovimientoCajaInterpay(DateTime.Now, DateTime.Now, null, null, null, null));
            Assert.That(ex.Message, Is.EqualTo("Error interno"));
        }

        [Test]
        public async Task ObtenerMovimientoCajaInterpay_DevuelveRespuesta()
        {
            var respuesta = new RespuestaGeneral<ResultadoPaginado<ResponseReporteMovimientoCajaInterpay>>
            {
                Error = false,
                Mensaje = "ok",
                StatusCode = 200,
                Resultado = ResultadoPaginado<ResponseReporteMovimientoCajaInterpay>.CrearPaginado(
                    new List<ResponseReporteMovimientoCajaInterpay> { new ResponseReporteMovimientoCajaInterpay() },
                    1, 10, 1)
            };
            _negocioMock.Setup(n => n.ObtenerReporteCajaInterpay(It.IsAny<RequestReporteCajaInterpay>())).ReturnsAsync(respuesta);

            var result = await _controller.ObtenerMovimientoCajaInterpay(new RequestReporteCajaInterpay());

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task ObtenerMovimientoCajaInterpay_RespuestaNula()
        {
            _negocioMock.Setup(n => n.ObtenerReporteCajaInterpay(It.IsAny<RequestReporteCajaInterpay>())).ReturnsAsync((RespuestaGeneral<ResultadoPaginado<ResponseReporteMovimientoCajaInterpay>>)null!);

            var result = await _controller.ObtenerMovimientoCajaInterpay(new RequestReporteCajaInterpay());

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task ObtenerSaldoCajaInterpay_DevuelveRespuesta()
        {
            var respuesta = new RespuestaGeneral<long> { Error = false, Mensaje = "ok", StatusCode = 200, Resultado = 100 };
            _negocioMock.Setup(n => n.ObtenerSaldoCajaInterpay(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(respuesta);

            var result = await _controller.ObtenerSaldoCajaInterpay(DateTime.Now, DateTime.Now);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task ObtenerSaldoCajaInterpay_RespuestaNula()
        {
            _negocioMock.Setup(n => n.ObtenerSaldoCajaInterpay(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync((RespuestaGeneral<long>)null!);

            var result = await _controller.ObtenerSaldoCajaInterpay(DateTime.Now, DateTime.Now);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task ObtenerArchivoPagosRealizados_UsuarioValido_ArchivoGenerado()
        {
            // Arrange
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("Reporte");
            _negocioMock.Setup(n => n.ObtenerArchivoPagosRealizados(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
                .ReturnsAsync(new byte[] { 1, 2, 3 });

            // Act
            var result = await _controller.ObtenerArchivoPagosRealizados(DateTime.Now, DateTime.Now);

            // Assert
            Assert.That(result, Is.TypeOf<FileContentResult>());
            var fileResult = result as FileContentResult;
            Assert.That(fileResult.FileContents, Is.EquivalentTo(new byte[] { 1, 2, 3 }));
        }

        [Test]
        public async Task ObtenerArchivoPagosRealizados_UsuarioValido_SinDatos()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(new DateTime(2025, 6, 15));
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("Reporte");
            _negocioMock.Setup(n => n.ObtenerArchivoPagosRealizados(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
                .ReturnsAsync(Array.Empty<byte>());

            var result = await _controller.ObtenerArchivoPagosRealizados(DateTime.Now, DateTime.Now);

            Assert.That(result, Is.TypeOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.That((okResult.Value as RespuestaGeneral<bool>)?.Mensaje, Is.EqualTo("No se encontró información"));
        }

        [Test]
        public void ObtenerArchivoPagosRealizados_Excepcion_PropagaExcepcion()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(new DateTime(2025, 6, 15));
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("Reporte");
            _negocioMock.Setup(n => n.ObtenerArchivoPagosRealizados(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
                .ThrowsAsync(new Exception("Error"));

            var ex = Assert.ThrowsAsync<Exception>(async () => await _controller.ObtenerArchivoPagosRealizados(DateTime.Now, DateTime.Now));
            Assert.That(ex.Message, Is.EqualTo("Error"));
        }

        [Test]
        public async Task ObtenerArchivoTiempoPago_UsuarioValido_ArchivoGenerado()
        {
            // Arrange
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("TiempoPago");
            _negocioMock.Setup(n => n.ObtenerArchivoTiempoPago(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
                .ReturnsAsync(new byte[] { 1, 2, 3 });

            // Act
            var result = await _controller.ObtenerArchivoTiempoPago(DateTime.Now, DateTime.Now);

            // Assert
            Assert.That(result, Is.TypeOf<FileContentResult>());
        }

        [Test]
        public async Task ObtenerArchivoTiempoPago_UsuarioValido_SinDatos()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(new DateTime(2025, 6, 15));
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("TiempoPago");
            _negocioMock.Setup(n => n.ObtenerArchivoTiempoPago(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
                .ReturnsAsync(Array.Empty<byte>());

            var result = await _controller.ObtenerArchivoTiempoPago(DateTime.Now, DateTime.Now);

            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test]
        public async Task ObtenerTiempoPago_DevuelveRespuesta()
        {
            // Arrange
            var respuesta = new RespuestaGeneral<int> { Resultado = 5 };
            _negocioMock.Setup(n => n.ObtenerTiemposPagos(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(respuesta);

            // Act
            var result = await _controller.ObtenerTiempoPago(DateTime.Now, DateTime.Now);

            // Assert
            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task ObtenerTiempoPago_RespuestaNula()
        {
            // Arrange
            _negocioMock.Setup(n => n.ObtenerTiemposPagos(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync((RespuestaGeneral<int>)null!);

            // Act
            var result = await _controller.ObtenerTiempoPago(DateTime.Now, DateTime.Now);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void ObtenerDineroMovido_ErrorNegocio_PropagaExcepcion()
        {
            _negocioMock.Setup(n => n.ObtenerDineroMovido(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ThrowsAsync(new Exception("Error en negocio"));

            var ex = Assert.ThrowsAsync<Exception>(async () => await _controller.ObtenerDineroMovido(DateTime.Now, DateTime.Now));
            Assert.That(ex.Message, Is.EqualTo("Error en negocio"));
        }

        [Test]
        public async Task ObtenerArchivoDineroMovido_FechasInvalidas_RetornaOkSinDatos()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("DineroMovido");
            _negocioMock.Setup(n => n.ObtenerArchivoDineroMovido(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
                .ReturnsAsync(Array.Empty<byte>());

            var fechaInicio = DateTime.Now.AddDays(1);
            var fechaFin = DateTime.Now;

            var result = await _controller.ObtenerArchivoDineroMovido(fechaInicio, fechaFin);

            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test]
        public async Task ObtenerMovimientoCajaInterpay_FiltrosNulos_ProcesaCorrectamente()
        {
            // Arrange
            var respuesta = new RespuestaGeneral<ResultadoPaginado<ResponseReporteMovimientoCajaInterpay>>
            {
                Resultado = ResultadoPaginado<ResponseReporteMovimientoCajaInterpay>.CrearPaginado(
                    new List<ResponseReporteMovimientoCajaInterpay>(), 1, 10, 0)
            };
            _negocioMock.Setup(n => n.ObtenerReporteCajaInterpay(It.IsAny<RequestReporteCajaInterpay>()))
                .ReturnsAsync(respuesta);

            // Act
            var result = await _controller.ObtenerMovimientoCajaInterpay(new RequestReporteCajaInterpay());

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Resultado.ListaResultado.Count, Is.EqualTo(0));
        }

        [Test]
        public async Task ObtenerSaldoCajaInterpay_FechasInvalidas_RetornaBadRequest()
        {
             // Arrange
            var fechaInicio = DateTime.Now.AddDays(1);
            var fechaFin = DateTime.Now;

            var respuestaNegocioMock = new RespuestaGeneral<long>
            {
                StatusCode = (int)HttpStatusCode.BadRequest,
                Resultado = 0,
                Mensaje = "Las fechas de inicio y fin deben ser válidas y la fecha de inicio no puede ser posterior a la fecha de fin",
                Error = true,
            };

            _negocioMock.Setup(n => n.ObtenerSaldoCajaInterpay(fechaInicio, fechaFin))
                        .ReturnsAsync(respuestaNegocioMock);

            // Act
            var result = await _controller.ObtenerSaldoCajaInterpay(fechaInicio, fechaFin);

            // Assert
            Assert.That(result, Is.InstanceOf<RespuestaGeneral<long>>());
            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo(400));
        }

        [Test]
        public async Task ObtenerArchivoMovimientoCajaInterpay_FiltrosNulos_ProcesaCorrectamente()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerDescripcionEnumerable(It.IsAny<EnumTipoArchivo>())).Returns("CajaInterpay");
            _negocioMock.Setup(n => n.ObtenerArchivoCajaInterpay(
                It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>(), null, null, null, null))
                .ReturnsAsync(new byte[] { 1, 2, 3 });

            var result = await _controller.ObtenerArchivoMovimientoCajaInterpay(
                DateTime.Now, DateTime.Now, null, null, null, null);

            Assert.That(result, Is.TypeOf<FileContentResult>());
        }

        [Test]
        public void ObtenerListaPagosRealizados_ErrorNegocio_PropagaExcepcion()
        {
            _negocioMock.Setup(n => n.ObtenerPagosRealizados(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ThrowsAsync(new Exception("Error en negocio"));

            var ex = Assert.ThrowsAsync<Exception>(async () => await _controller.ObtenerPagosRealizados(DateTime.Now, DateTime.Now));
            Assert.That(ex.Message, Is.EqualTo("Error en negocio"));
        }

        [Test]
        public async Task ObtenerListaPagosRealizados_FechasInvalidas_RetornaBadRequest()
        {
            // Arrange: el controlador delega en negocio; negocio devuelve error cuando las fechas son inválidas
            var fechaInicio = DateTime.Now.AddDays(1);
            var fechaFin = DateTime.Now;
            var respuestaError = new RespuestaGeneral<List<ResponseReportePagosRealizadosDashboard>>
            {
                Error = true,
                StatusCode = 400,
                Mensaje = "Las fechas son inválidas."
            };
            _negocioMock.Setup(n => n.ObtenerPagosRealizados(fechaInicio, fechaFin))
                .ReturnsAsync(respuestaError);

            // Act
            var result = await _controller.ObtenerPagosRealizados(fechaInicio, fechaFin);

            // Assert
            Assert.That(result, Is.InstanceOf<RespuestaGeneral<List<ResponseReportePagosRealizadosDashboard>>>());
            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo(400));
        }

        [Test]
        public async Task ObtenerConsolidadoDistribucionPagosPendientes_FechasInvalidas_RetornaBadRequest()
        {
            // Arrange: el controlador delega en negocio; negocio devuelve error cuando las fechas son inválidas
            var fechaInicio = DateTime.Now.AddDays(1);
            var fechaFin = DateTime.Now;
            var respuestaError = new RespuestaGeneral<List<ResponseReportePagosPendientes>>
            {
                Error = true,
                StatusCode = 400,
                Mensaje = "Las fechas son inválidas."
            };
            _negocioMock.Setup(n => n.ObtenerConsolidadoDistribucionPagosPendientes(fechaInicio, fechaFin))
                .ReturnsAsync(respuestaError);

            // Act
            var result = await _controller.ObtenerConsolidadoDistribucionPagosPendientes(fechaInicio, fechaFin);

            // Assert
            Assert.That(result, Is.InstanceOf<RespuestaGeneral<List<ResponseReportePagosPendientes>>>());
            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo(400));
        }

        [Test]
        public async Task BuscarClientes_ConFiltroVacio_RetornaBadRequest()
        {
            // Arrange
            var respuestaNegocio = new RespuestaGeneral<List<ResponseCliente>>
            {
                Error = true,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Mensaje = "El filtro no puede estar vacío."
            };
            _negocioMock.Setup(n => n.BuscarClientes(It.IsAny<string>())).ReturnsAsync(respuestaNegocio);

            // Act
            var result = await _controller.BuscarClientes(string.Empty);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo(400));
            Assert.That(result.Mensaje, Is.EqualTo("El filtro no puede estar vacío."));
        }

        [Test]
        public async Task BuscarClientes_NoEncuentraClientes_RetornaNotFound()
        {
            // Arrange
            var respuestaNegocio = new RespuestaGeneral<List<ResponseCliente>>
            {
                Error = false,
                StatusCode = (int)HttpStatusCode.NotFound,
                Mensaje = "Clientes no encontrados."
            };
            _negocioMock.Setup(n => n.BuscarClientes("filtro")).ReturnsAsync(respuestaNegocio);

            // Act
            var result = await _controller.BuscarClientes("filtro");

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo(404));
            Assert.That(result.Mensaje, Is.EqualTo("Clientes no encontrados."));
        }

        [Test]
        public async Task BuscarClientes_EncuentraClientes_RetornaOK()
        {
            // Arrange
            var respuestaNegocio = new RespuestaGeneral<List<ResponseCliente>>
            {
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Búsqueda exitosa.",
                Resultado = new List<ResponseCliente> { new() { NombreCliente = "Juan" } }
            };
            _negocioMock.Setup(n => n.BuscarClientes("Juan")).ReturnsAsync(respuestaNegocio);

            // Act
            var result = await _controller.BuscarClientes("Juan");

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo(200));
            Assert.That(result.Mensaje, Is.EqualTo("Búsqueda exitosa."));
            Assert.That(result.Resultado.Count, Is.EqualTo(1));
        }

        [Test]
        public async Task ObtenerResumenMovimientos_CuandoNegocioEsExitoso_RetornaRespuestaDelNegocio()
        {
            // Arrange
            var request = new RequestReporteMovimientosCliente { Anio = 2024 };

            var respuestaNegocioMock = new RespuestaGeneral<ResultadoPaginado<ResumenMovimientosCliente>>
            {
                StatusCode = (int)HttpStatusCode.OK,
                Resultado = new ResultadoPaginado<ResumenMovimientosCliente>(new List<ResumenMovimientosCliente> { new() }, 1, 1, 10),
                Mensaje = "Se encontraron movimientos."
            };

            _negocioMock.Setup(n => n.ObtenerResumenMovimientos(request))
                        .ReturnsAsync(respuestaNegocioMock);

            // Act
            var resultadoDelControlador = await _controller.ObtenerResumenMovimientos(request);

            // Assert
            Assert.That(resultadoDelControlador, Is.Not.Null);
            Assert.That(resultadoDelControlador.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(resultadoDelControlador.Resultado, Is.Not.Null);
            Assert.That(resultadoDelControlador, Is.EqualTo(respuestaNegocioMock));

            _negocioMock.Verify(n => n.ObtenerResumenMovimientos(request), Times.Once);
        }

        [Test]
        public async Task ObtenerResumenMovimientos_CuandoNegocioNoEncuentraDatos_RetornaRespuestaDelNegocio()
        {
            // Arrange
            var request = new RequestReporteMovimientosCliente { Anio = 2020 };

            var respuestaNegocioMock = new RespuestaGeneral<ResultadoPaginado<ResumenMovimientosCliente>>
            {
                StatusCode = (int)HttpStatusCode.NotFound,
                Resultado = null,
                Mensaje = "Datos no encontrados."
            };

            _negocioMock.Setup(n => n.ObtenerResumenMovimientos(request))
                        .ReturnsAsync(respuestaNegocioMock);

            // Act
            var resultadoDelControlador = await _controller.ObtenerResumenMovimientos(request);

            // Assert
            Assert.That(resultadoDelControlador, Is.Not.Null);
            Assert.That(resultadoDelControlador.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
            Assert.That(resultadoDelControlador.Resultado, Is.Null);

            _negocioMock.Verify(n => n.ObtenerResumenMovimientos(request), Times.Once);
        }

        [Test]
        public async Task DescargarResumenMovimientos_UsuarioNoAutenticado_RetornaUnauthorized()
        {
            // Arrange
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(string.Empty);

            // Act
            var result = await _controller.DescargarResumenMovimientos("123", 2024);

            // Assert
            Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());
            var unauthorizedResult = result as UnauthorizedObjectResult;
            Assert.That(unauthorizedResult.StatusCode, Is.EqualTo(401));
        }

        [Test]
        public async Task DescargarResumenMovimientos_ConDatos_RetornaArchivo()
        {
            // Arrange
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("testUser");
            _negocioMock.Setup(n => n.ObtenerArchivoMovimientosCliente(It.IsAny<RequestReporteMovimientosCliente>()))
                        .ReturnsAsync(new byte[] { 1, 2, 3 });

            // Act
            int anioDePrueba = 2024;
            var result = await _controller.DescargarResumenMovimientos("123", anioDePrueba);

            // Assert
            Assert.That(result, Is.InstanceOf<FileContentResult>());
            var fileResult = result as FileContentResult;

            string nombreArchivoEsperado = $"MovimientousuarioInterPay_{anioDePrueba}.zip";
            Assert.That(fileResult.FileDownloadName, Is.EqualTo(nombreArchivoEsperado));

            Assert.That(fileResult.ContentType, Is.EqualTo("application/zip"));
            Assert.That(fileResult.FileContents, Is.EqualTo(new byte[] { 1, 2, 3 }));
        }

        [Test]
        public async Task DescargarResumenMovimientos_SinDatos_RetornaNoContent()
        {
            // Arrange
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("testUser");
            _negocioMock.Setup(n => n.ObtenerArchivoMovimientosCliente(It.IsAny<RequestReporteMovimientosCliente>()))
                        .ReturnsAsync(Array.Empty<byte>());

            // Act
            var result = await _controller.DescargarResumenMovimientos("123", 2024);

            // Assert
            Assert.That(result, Is.InstanceOf<NoContentResult>());
            var noContentResult = result as NoContentResult;
            Assert.That(noContentResult.StatusCode, Is.EqualTo(204));
        }
    }
}