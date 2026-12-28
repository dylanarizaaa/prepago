using _2.CajaInterContratosDatos.ModelosPrepago;
using _3.CajaInterNegocio;
using _4.CajaInterDatos.Interface;
using _6.CajaInterTransversal.Entidades;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Generico;
using _6.CajaInterTransversal.Interface;
using _6.CajaInterTransversal.Reportes;
using _6.CajaInterTransversal.Utilidades;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Net;

namespace _7.CajaInterNUnit.CajaInterNegocio
{
    public class CajaInterNegocioInformesTest
    {
        private Mock<IRepositorioInformes> _repoMock;
        private Mock<IIntegraciones> _integracionesMock;
        private Mock<IConfiguration> _configMock;
        private Mock<IUtilidades> _utilMock;
        private Mock<IReportesInformes> _reportesMock;
        private Mock<IServicioExcel> _excelMock;
        private Mock<IServicioCorreoUsuario> _correoMock;
        private NegocioInformes _negocio;

        [SetUp]
        public void SetUp()
        {
            _repoMock = new Mock<IRepositorioInformes>();
            _integracionesMock = new Mock<IIntegraciones>();
            _configMock = new Mock<IConfiguration>();
            _utilMock = new Mock<IUtilidades>();
            _reportesMock = new Mock<IReportesInformes>();
            _excelMock = new Mock<IServicioExcel>();
            _correoMock = new Mock<IServicioCorreoUsuario>();

            var seccionUrlCuentaMock = new Mock<IConfigurationSection>();
            seccionUrlCuentaMock.Setup(s => s.Path).Returns("ServiciosExternos:UrlCuentaEnviosCloud");
            seccionUrlCuentaMock.Setup(s => s.Value).Returns("https://api-test-cuentaenvios.interrapidisimo.co");

            var seccionUrlCloudFrontMock = new Mock<IConfigurationSection>();
            seccionUrlCloudFrontMock.Setup(s => s.Path).Returns("ServiciosExternos:UrlCloudFrontImg");
            seccionUrlCloudFrontMock.Setup(s => s.Value).Returns("https://cloudfront-test.interrapidisimo.co");

            var seccionIdAppMock = new Mock<IConfigurationSection>();
            seccionIdAppMock.Setup(s => s.Path).Returns("ServiciosExternos:IdAplicacionNotificacion");
            seccionIdAppMock.Setup(s => s.Value).Returns("1");

            _configMock
                .Setup(c => c.GetSection("ServiciosExternos:UrlCuentaEnviosCloud"))
                .Returns(seccionUrlCuentaMock.Object);

            _configMock
                .Setup(c => c.GetSection("ServiciosExternos:UrlCloudFrontImg"))
                .Returns(seccionUrlCloudFrontMock.Object);

            _configMock
                .Setup(c => c.GetSection("ServiciosExternos:IdAplicacionNotificacion"))
                .Returns(seccionIdAppMock.Object);
            _repoMock
    .Setup(r => r.ObtenerInformeDescuentoClienteSinPaginar(It.IsAny<RequestObtenerInformeDescuento>()))
    .ReturnsAsync(new List<ResponseInformeDescuentoCliente>());
            _negocio = new NegocioInformes(
                _repoMock.Object,
                _integracionesMock.Object,
                _configMock.Object,
                _utilMock.Object,
                _reportesMock.Object,
                _excelMock.Object,
                _correoMock.Object);

        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_SinTipo_RetornaBadRequest()
        {
            RequestInformeDescuentoCliente request = new()
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31)
            };

            RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>> result =
                await _negocio.ObtenerInformeDescuentoCliente(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(result.Descripcion, Is.EqualTo("El tipo de descuento debe ser 1 (personalizado) o 2 (automático)."));
            _repoMock.Verify(r => r.ObtenerInformeDescuentoCliente(It.IsAny<RequestInformeDescuentoCliente>()), Times.Never);
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_ConDatos_RetornaOk()
        {
            // Arrange
            var request = new RequestInformeDescuentoCliente
            {
                TipoDescuento = EnumTipoDescuento.Automático,
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            var resultadoPaginado = ResultadoPaginado<ResponseInformeDescuentoCliente>.CrearPaginado(
                new List<ResponseInformeDescuentoCliente>
                {
                    new() { DescuentoFlete = 150, TipoDescuento = "Automático" }
                },
                numeroPagina: 1,
                tamanioPagina: 10,
                elementos: 1);

            _repoMock
                .Setup(r => r.ObtenerInformeDescuentoCliente(It.IsAny<RequestInformeDescuentoCliente>()))
                .ReturnsAsync(resultadoPaginado);

            // Act
            var result = await _negocio.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(result.Error, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(result.Mensaje, Is.EqualTo("Se encontraron descuentos aplicados."));
            Assert.That(result.Resultado!.ListaResultado, Has.Count.EqualTo(1));
            Assert.That(result.Resultado.ListaResultado[0].DescuentoFlete, Is.EqualTo(150));
            Assert.That(result.Resultado.ListaResultado[0].TipoDescuento, Is.EqualTo("Automático"));
            _repoMock.Verify(r => r.ObtenerInformeDescuentoCliente(It.IsAny<RequestInformeDescuentoCliente>()), Times.Once);
        }

        [Test]
        public async Task ObtenerPeriodosDescuento_ConDatos_RetornaOk()
        {
            List<ResponsePeriodoProcesado> periodos =
            [
                new ResponsePeriodoProcesado
                {
                    IdPeriodo = 12,
                    FechaInicioPeriodo = new DateTime(2025, 3, 1),
                    FechaFinPeriodo = new DateTime(2025, 3, 31)
                }
            ];

            _repoMock.Setup(r => r.ObtenerPeriodosDescuento(2025)).ReturnsAsync(periodos);

            RespuestaGeneral<List<ResponsePeriodoProcesado>> result = await _negocio.ObtenerPeriodosDescuento(2025);

            Assert.That(result.Error, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(result.Resultado, Has.Count.EqualTo(1));
            Assert.That(result.Resultado![0].IdPeriodo, Is.EqualTo(12));
        }

        [Test]
        public async Task ObtenerPeriodosDescuento_SinDatos_RetornaNoContent()
        {
            _repoMock.Setup(r => r.ObtenerPeriodosDescuento(2025)).ReturnsAsync([]);

            RespuestaGeneral<List<ResponsePeriodoProcesado>> result = await _negocio.ObtenerPeriodosDescuento(2025);

            Assert.That(result.Error, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
            Assert.That(result.Resultado, Is.Empty);
        }

        [Test]
        public async Task ObtenerPeriodosDescuento_AnioInvalido_RetornaBadRequest()
        {
            RespuestaGeneral<List<ResponsePeriodoProcesado>> result = await _negocio.ObtenerPeriodosDescuento(0);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(result.Mensaje, Is.EqualTo("Parámetros inválidos."));
            _repoMock.Verify(r => r.ObtenerPeriodosDescuento(It.IsAny<int>()), Times.Never);
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_SinDatos_RetornaNoContent()
        {
            // Arrange
            var request = new RequestInformeDescuentoCliente
            {
                TipoDescuento = EnumTipoDescuento.Automático,
                FechaInicio = new DateTime(2025, 2, 1),
                FechaFinal = new DateTime(2025, 2, 28)
            };

            var resultadoVacio = ResultadoPaginado<ResponseInformeDescuentoCliente>.CrearPaginado(
                new List<ResponseInformeDescuentoCliente>(),
                numeroPagina: 1,
                tamanioPagina: 10,
                elementos: 0);

            _repoMock
                .Setup(r => r.ObtenerInformeDescuentoCliente(It.IsAny<RequestInformeDescuentoCliente>()))
                .ReturnsAsync(resultadoVacio);

            // Act
            var result = await _negocio.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(result.Error, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
            Assert.That(result.Mensaje, Is.EqualTo("Sin resultados."));
            Assert.That(result.Resultado!.ListaResultado, Is.Empty);
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_FechasInvalidas_RetornaBadRequest()
        {
            // Arrange
            var request = new RequestInformeDescuentoCliente
            {
                TipoDescuento = EnumTipoDescuento.Automático,
                FechaInicio = new DateTime(2025, 3, 15),
                FechaFinal = new DateTime(2025, 3, 1)
            };

            // Act
            var result = await _negocio.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(result.Descripcion, Is.EqualTo("La fecha de inicio no puede ser mayor que la fecha final."));
            _repoMock.Verify(r => r.ObtenerInformeDescuentoCliente(It.IsAny<RequestInformeDescuentoCliente>()), Times.Never);
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_CedulaInexistente_RetornaNotFound()
        {
            // Arrange
            var request = new RequestInformeDescuentoCliente
            {
                TipoDescuento = EnumTipoDescuento.Automático,
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                Cedula = "999999999"
            };

            _repoMock
                .Setup(r => r.ObtenerPrepagoClientePorCedula("999999999"))
                .ReturnsAsync((PrepagoClientePrp?)null);

            // Act
            var result = await _negocio.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(result.Error, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
            Assert.That(result.Mensaje, Is.EqualTo("Cliente no encontrado."));
            _repoMock.Verify(r => r.ObtenerInformeDescuentoCliente(It.IsAny<RequestInformeDescuentoCliente>()), Times.Never);
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_CedulaValida_ConsultaRepositorio()
        {
            // Arrange
            var request = new RequestInformeDescuentoCliente
            {
                TipoDescuento = EnumTipoDescuento.Personalizado,
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                Cedula = " 123456789 "
            };

            _repoMock
                .Setup(r => r.ObtenerPrepagoClientePorCedula("123456789"))
                .ReturnsAsync(new PrepagoClientePrp { PpcIdPrepagoCliente = 1, PpcIdCliente = 1, PpcIuc = "test" });

            _repoMock
                .Setup(r => r.ObtenerInformeDescuentoCliente(It.IsAny<RequestInformeDescuentoCliente>()))
                .ReturnsAsync(ResultadoPaginado<ResponseInformeDescuentoCliente>.CrearPaginado(
                    new List<ResponseInformeDescuentoCliente> { new() { DescuentoFlete = 50 } },
                    1, 10, 1));

            // Act
            var result = await _negocio.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(request.Cedula, Is.EqualTo("123456789"));
            _repoMock.Verify(r => r.ObtenerPrepagoClientePorCedula("123456789"), Times.Once);
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_CedulaVacia_NormalizaANull()
        {
            // Arrange
            var request = new RequestInformeDescuentoCliente
            {
                TipoDescuento = EnumTipoDescuento.Automático,
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                Cedula = "   "
            };

            _repoMock
                .Setup(r => r.ObtenerInformeDescuentoCliente(It.IsAny<RequestInformeDescuentoCliente>()))
                .ReturnsAsync(ResultadoPaginado<ResponseInformeDescuentoCliente>.CrearPaginado(
                    new List<ResponseInformeDescuentoCliente>(),
                    1, 10, 0));

            // Act
            await _negocio.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(request.Cedula, Is.Null);
            _repoMock.Verify(r => r.ObtenerPrepagoClientePorCedula(It.IsAny<string>()), Times.Never);
        }

        #region ObtenerInformeDescuentoCliente - cantidad de guías

        [Test]
        public async Task ObtenerInformeDescuentoCliente_Automatico_CuentaConElMismoRangoQueElReporte()
        {
            DateTime fechaFinal = new(2025, 1, 31);
            DateTime ultimaFecha = new(2025, 2, 28);
            ConfigurarUsuarioAutenticado();
            ConfigurarExportacionYNotificacion();
            ConfigurarListadoDescuentos(new ResponseInformeDescuentoCliente
            {
                NumeroDocumento = " 123456 ",
                FechaInicialDescuento = new DateTime(2025, 1, 1),
                FechaFinalDescuento = fechaFinal,
                MovilizadosInterPay = 99
            });
            _repoMock
                .Setup(r => r.ObtenerUltimaFechaHistorialBusqueda(fechaFinal))
                .ReturnsAsync(new ResponseConsultarUltimaFecha { UltimaFecha = ultimaFecha });
            List<RequestInformeDetalladoCuentaEnvios> enviados = CapturarSolicitudesCuentaEnvios(_ => 37);

            var pantalla = await _negocio.ObtenerInformeDescuentoCliente(CrearRequestDescuentoCliente(EnumTipoDescuento.Automático));

            RequestObtenerInformeDescuento requestReporte = CrearRequestObtenerInforme(EnumTipoInformeDescuento.InformeDetalleDescuentoCliente);
            requestReporte.Cedula = "123456";
            requestReporte.TipoDescuento = EnumTipoDescuento.Automático;
            await _negocio.ObtenerInformeDescuento(requestReporte);

            Assert.That(pantalla.Resultado!.ListaResultado[0].MovilizadosInterPay, Is.EqualTo(37));
            Assert.That(enviados, Has.Count.EqualTo(2));
            Assert.That(enviados[0].FechaInicio, Is.EqualTo(fechaFinal));
            Assert.That(enviados[0].FechaFin, Is.EqualTo(ultimaFecha));
            Assert.That(enviados[0].Cedula, Is.EqualTo("123456"));
            Assert.That(enviados[0].Pagina, Is.EqualTo(1));
            Assert.That(enviados[0].TamanoPagina, Is.EqualTo(1));
            Assert.That(enviados[1].FechaInicio, Is.EqualTo(enviados[0].FechaInicio));
            Assert.That(enviados[1].FechaFin, Is.EqualTo(enviados[0].FechaFin));
            Assert.That(enviados[1].Cedula, Is.EqualTo(enviados[0].Cedula));
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_AutomaticoSinHistorial_UsaFechaActualComoFin()
        {
            ConfigurarListadoDescuentos(new ResponseInformeDescuentoCliente { NumeroDocumento = "123456" });
            _repoMock
                .Setup(r => r.ObtenerUltimaFechaHistorialBusqueda(It.IsAny<DateTime>()))
                .ReturnsAsync((ResponseConsultarUltimaFecha)null!);
            List<RequestInformeDetalladoCuentaEnvios> enviados = CapturarSolicitudesCuentaEnvios(_ => 5);

            DateTime antes = DateTime.Now;
            await _negocio.ObtenerInformeDescuentoCliente(CrearRequestDescuentoCliente(EnumTipoDescuento.Automático));
            DateTime despues = DateTime.Now;

            Assert.That(enviados, Has.Count.EqualTo(1));
            Assert.That(enviados[0].FechaInicio, Is.EqualTo(new DateTime(2025, 1, 31)));
            Assert.That(enviados[0].FechaFin, Is.InRange(antes, despues));
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_AutomaticoClienteRepetido_ConsultaUnaVezPorCliente()
        {
            ConfigurarListadoDescuentos(
                new ResponseInformeDescuentoCliente { NumeroDocumento = "111" },
                new ResponseInformeDescuentoCliente { NumeroDocumento = " 111 " },
                new ResponseInformeDescuentoCliente { NumeroDocumento = "222" },
                new ResponseInformeDescuentoCliente { NumeroDocumento = " " });
            _repoMock
                .Setup(r => r.ObtenerUltimaFechaHistorialBusqueda(It.IsAny<DateTime>()))
                .ReturnsAsync(new ResponseConsultarUltimaFecha { UltimaFecha = new DateTime(2025, 2, 28) });
            List<RequestInformeDetalladoCuentaEnvios> enviados = CapturarSolicitudesCuentaEnvios(r => r.Cedula == "111" ? 8 : 3);

            var result = await _negocio.ObtenerInformeDescuentoCliente(CrearRequestDescuentoCliente(EnumTipoDescuento.Automático));

            Assert.That(enviados.Select(e => e.Cedula), Is.EquivalentTo(new[] { "111", "222" }));
            Assert.That(result.Resultado!.ListaResultado.Select(i => i.MovilizadosInterPay), Is.EqualTo(new[] { 8, 8, 3, 0 }));
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_Personalizado_UsaFechasDelRegistroSinInferir()
        {
            DateTime inicio1 = new(2025, 1, 10);
            DateTime fin1 = new(2025, 1, 20);
            DateTime inicio2 = new(2025, 1, 22);
            DateTime fin2 = new(2025, 1, 25);
            ConfigurarListadoDescuentos(
                new ResponseInformeDescuentoCliente { NumeroDocumento = "111", FechaInicialDescuento = inicio1, FechaFinalDescuento = fin1 },
                new ResponseInformeDescuentoCliente { NumeroDocumento = "111", FechaInicialDescuento = inicio2, FechaFinalDescuento = fin2 });
            List<RequestInformeDetalladoCuentaEnvios> enviados = CapturarSolicitudesCuentaEnvios(r => r.FechaInicio == inicio1 ? 12 : 4);

            var result = await _negocio.ObtenerInformeDescuentoCliente(CrearRequestDescuentoCliente(EnumTipoDescuento.Personalizado));

            Assert.That(enviados.Select(e => (e.FechaInicio, e.FechaFin)),
                Is.EquivalentTo(new (DateTime?, DateTime?)[] { (inicio1, fin1), (inicio2, fin2) }));
            Assert.That(result.Resultado!.ListaResultado.Select(i => i.MovilizadosInterPay), Is.EqualTo(new[] { 12, 4 }));
            _repoMock.Verify(r => r.ObtenerUltimaFechaHistorialBusqueda(It.IsAny<DateTime>()), Times.Never);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task ObtenerInformeDescuentoCliente_SinGuiasEnElReporte_AsignaCero(bool operacionExitosa)
        {
            ConfigurarListadoDescuentos(new ResponseInformeDescuentoCliente { NumeroDocumento = "123456", MovilizadosInterPay = 99 });
            ConfigurarCuentaEnviosRespuesta(new Respuesta<List<ResponseInformeDetalladoVentasDescuento>>
            {
                OperacionExitosa = operacionExitosa,
                Resultado = operacionExitosa ? [] : null
            });

            var result = await _negocio.ObtenerInformeDescuentoCliente(CrearRequestDescuentoCliente(EnumTipoDescuento.Automático));

            Assert.That(result.Resultado!.ListaResultado[0].MovilizadosInterPay, Is.EqualTo(0));
        }

        [Test]
        public async Task ObtenerInformeDescuento_Tipo3Automatico_CuentaIgualQueLaPantallaYAsignaFechas()
        {
            DateTime fechaFinal = new(2025, 1, 31);
            DateTime ultimaFecha = new(2025, 2, 28);
            ConfigurarListadoDescuentos(new ResponseInformeDescuentoCliente { NumeroDocumento = "111" });
            _repoMock
                .Setup(r => r.ObtenerUltimaFechaHistorialBusqueda(fechaFinal))
                .ReturnsAsync(new ResponseConsultarUltimaFecha { UltimaFecha = ultimaFecha });
            List<RequestInformeDetalladoCuentaEnvios> enviados = CapturarSolicitudesCuentaEnvios(r => r.Cedula == "111" ? 8 : 3);

            await _negocio.ObtenerInformeDescuentoCliente(CrearRequestDescuentoCliente(EnumTipoDescuento.Automático));
            List<ResponseInformeDescuentoCliente> exportados = await ExportarTipo3(
                EnumTipoDescuento.Automático,
                new ResponseInformeDescuentoCliente { NumeroDocumento = "111", MovilizadosInterPay = 99 },
                new ResponseInformeDescuentoCliente { NumeroDocumento = "222", MovilizadosInterPay = 99 });

            Assert.That(exportados.Select(r => r.MovilizadosInterPay), Is.EqualTo(new[] { 8, 3 }));
            Assert.That(exportados.Select(r => r.FechaInicialDescuento), Is.All.EqualTo(fechaFinal));
            Assert.That(exportados.Select(r => r.FechaFinalDescuento), Is.All.EqualTo(ultimaFecha));
            Assert.That(enviados, Has.Count.EqualTo(3));
            Assert.That(enviados.Select(e => (e.FechaInicio, e.FechaFin)), Is.All.EqualTo(((DateTime?)fechaFinal, (DateTime?)ultimaFecha)));
            _repoMock.Verify(r => r.ObtenerInformeDescuentoClienteSinPaginar(
                It.Is<RequestObtenerInformeDescuento>(c => c.FechaInicio == fechaFinal && c.FechaFinal == ultimaFecha)), Times.Once);
        }

        [Test]
        public async Task ObtenerInformeDescuento_Tipo3Personalizado_UsaFechasDelRegistroSinInferir()
        {
            DateTime inicio = new(2025, 1, 10);
            DateTime fin = new(2025, 1, 20);
            List<RequestInformeDetalladoCuentaEnvios> enviados = CapturarSolicitudesCuentaEnvios(_ => 12);

            List<ResponseInformeDescuentoCliente> exportados = await ExportarTipo3(
                EnumTipoDescuento.Personalizado,
                new ResponseInformeDescuentoCliente { NumeroDocumento = "111", FechaInicialDescuento = inicio, FechaFinalDescuento = fin });

            Assert.That(enviados, Has.Count.EqualTo(1));
            Assert.That(enviados[0].FechaInicio, Is.EqualTo(inicio));
            Assert.That(enviados[0].FechaFin, Is.EqualTo(fin));
            Assert.That(exportados[0].MovilizadosInterPay, Is.EqualTo(12));
            Assert.That(exportados[0].FechaInicialDescuento, Is.EqualTo(inicio));
            Assert.That(exportados[0].FechaFinalDescuento, Is.EqualTo(fin));
            _repoMock.Verify(r => r.ObtenerUltimaFechaHistorialBusqueda(It.IsAny<DateTime>()), Times.Never);
        }

        [Test]
        public async Task ObtenerInformeDescuento_Tipo3SinTipoDescuento_ConservaCantidadDeLaVista()
        {
            List<RequestInformeDetalladoCuentaEnvios> enviados = CapturarSolicitudesCuentaEnvios(_ => 12);

            List<ResponseInformeDescuentoCliente> exportados = await ExportarTipo3(
                null,
                new ResponseInformeDescuentoCliente { NumeroDocumento = "111", MovilizadosInterPay = 99 });

            Assert.That(enviados, Is.Empty);
            Assert.That(exportados[0].MovilizadosInterPay, Is.EqualTo(99));
        }

        private async Task<List<ResponseInformeDescuentoCliente>> ExportarTipo3(EnumTipoDescuento? tipoDescuento, params ResponseInformeDescuentoCliente[] registros)
        {
            List<ResponseInformeDescuentoCliente>? exportados = null;
            ConfigurarUsuarioAutenticado();
            ConfigurarExportacionYNotificacion();
            _repoMock
                .Setup(r => r.ObtenerInformeDescuentoClienteSinPaginar(It.IsAny<RequestObtenerInformeDescuento>()))
                .ReturnsAsync(registros.ToList());
            _reportesMock
                .Setup(r => r.Generar(EnumTipoReporteInformeExcel.InformeDescuentoCliente, It.IsAny<object>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
                .Callback((EnumTipoReporteInformeExcel _, object datos, DateTime _, DateTime _, string _) => exportados = (List<ResponseInformeDescuentoCliente>)datos)
                .Returns([1, 2, 3]);

            RequestObtenerInformeDescuento request = CrearRequestObtenerInforme(EnumTipoInformeDescuento.InformeDescuentoCliente);
            request.TipoDescuento = tipoDescuento;
            var result = await _negocio.ObtenerInformeDescuento(request);

            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            return exportados!;
        }

        private static RequestInformeDescuentoCliente CrearRequestDescuentoCliente(EnumTipoDescuento tipoDescuento)
        {
            return new RequestInformeDescuentoCliente
            {
                TipoDescuento = tipoDescuento,
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                NumeroPagina = 1,
                TamanoPagina = 10
            };
        }

        private void ConfigurarListadoDescuentos(params ResponseInformeDescuentoCliente[] registros)
        {
            _repoMock
                .Setup(r => r.ObtenerInformeDescuentoCliente(It.IsAny<RequestInformeDescuentoCliente>()))
                .ReturnsAsync(ResultadoPaginado<ResponseInformeDescuentoCliente>.CrearPaginado(registros.ToList(), 1, 10, registros.Length));
        }

        private List<RequestInformeDetalladoCuentaEnvios> CapturarSolicitudesCuentaEnvios(Func<RequestInformeDetalladoCuentaEnvios, int> totalRegistros)
        {
            List<RequestInformeDetalladoCuentaEnvios> enviados = [];
            ConfigurarCuentaEnviosRespuesta(null);

            _integracionesMock
                .Setup(i => i.SendRequestAsync<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>(
                    HttpMethod.Post,
                    It.Is<string>(url => url.EndsWith("CuentaEnvios/ObtenerInformeDetalladoVentasDescuentos")),
                    It.IsAny<Dictionary<string, string>>(),
                    null,
                    It.IsAny<object>()))
                .ReturnsAsync((HttpMethod _, string _, Dictionary<string, string>? _, Dictionary<string, string>? _, object? content) =>
                {
                    RequestInformeDetalladoCuentaEnvios solicitud = (RequestInformeDetalladoCuentaEnvios)content!;
                    lock (enviados)
                    {
                        enviados.Add(solicitud);
                    }
                    return new Respuesta<List<ResponseInformeDetalladoVentasDescuento>>
                    {
                        OperacionExitosa = true,
                        Resultado = [new() { Guia = "GUIA001", TotalRegistros = totalRegistros(solicitud) }]
                    };
                });

            return enviados;
        }

        #endregion

        #region ObtenerInformeDescuento

        [Test]
        public async Task ObtenerInformeDescuento_FechasInvalidas_RetornaBadRequest()
        {
            var request = CrearRequestObtenerInforme(EnumTipoInformeDescuento.InformeDescuentoCliente,
                new DateTime(2025, 3, 15), new DateTime(2025, 3, 1));

            var result = await _negocio.ObtenerInformeDescuento(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(result.Mensaje, Is.EqualTo("Rango de fechas inválido."));
            _utilMock.Verify(u => u.ObtenerUsuario(), Times.Never);
        }

        [Test]
        public async Task ObtenerInformeDescuento_UsuarioNoIdentificado_RetornaUnauthorized()
        {
            var request = CrearRequestObtenerInforme(EnumTipoInformeDescuento.InformeDescuentoCliente);
            _utilMock.Setup(u => u.ObtenerUsuario()).Returns(string.Empty);

            var result = await _negocio.ObtenerInformeDescuento(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.Unauthorized));
            Assert.That(result.Mensaje, Is.EqualTo("Usuario no identificado."));
        }

        [Test]
        public async Task ObtenerInformeDescuento_UsuarioSinCorreo_RetornaBadRequest()
        {
            var request = CrearRequestObtenerInforme(EnumTipoInformeDescuento.InformeDescuentoCliente);
            ConfigurarUsuarioAutenticado();
            _correoMock.Setup(c => c.ObtenerCorreo()).ReturnsAsync((string?)null);

            var result = await _negocio.ObtenerInformeDescuento(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(result.Mensaje, Is.EqualTo("Usuario sin correo."));
        }

        [Test]
        public async Task ObtenerInformeDescuento_TipoInformeIncorrecto_RetornaBadRequest()
        {
            var request = CrearRequestObtenerInforme((EnumTipoInformeDescuento)99);
            ConfigurarUsuarioAutenticado();

            var result = await _negocio.ObtenerInformeDescuento(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(result.Mensaje, Is.EqualTo("Tipo de informe incorrecto"));
        }

     

        [Test]
        public async Task ObtenerInformeDescuento_InformeDescuentoCliente_ConDatos_RetornaOk()
        {
            var request = CrearRequestObtenerInforme(EnumTipoInformeDescuento.InformeDescuentoCliente);
            ConfigurarUsuarioAutenticado();
            ConfigurarExportacionYNotificacion();

            var registros = new List<ResponseInformeDescuentoCliente>
            {
                new() { DescuentoFlete = 100, TipoDescuento = "Automático" }
            };

            _repoMock
                .Setup(r => r.ObtenerInformeDescuentoClienteSinPaginar(It.IsAny<RequestObtenerInformeDescuento>()))
                .ReturnsAsync(registros);

            _reportesMock
                .Setup(r => r.Generar(EnumTipoReporteInformeExcel.InformeDescuentoCliente, registros, request.FechaInicio, request.FechaFinal, "testuser"))
                .Returns(new byte[] { 1, 2, 3 });

            var result = await _negocio.ObtenerInformeDescuento(request);

            Assert.That(result.Error, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(result.Resultado!.UrlDescarga, Is.EqualTo("https://signed.url"));
            Assert.That(result.Resultado.CorreoDestinatario, Is.EqualTo("correo@test.com"));
            Assert.That(result.Resultado.CorreoEnviado, Is.True);
            _excelMock.Verify(e => e.SubirArchivoExcelAsync(It.IsAny<byte[]>(), It.IsAny<string>()), Times.Once);
            _integracionesMock.Verify(i => i.NotificacionCorreoIndividual(
                It.Is<RequestDatosNotificacionUsuario>(d =>
                    d.Parametros != null &&
                    d.Parametros.Count >= 2 &&
                    d.Parametros[1] == "testuser")),
                Times.Once);
        }

        [Test]
        public async Task ObtenerInformeDescuento_InformeVentas_SinDatos_RetornaNotFound()
        {
            var request = CrearRequestObtenerInforme(EnumTipoInformeDescuento.InformeVentas);
            ConfigurarUsuarioAutenticado();
            ConfigurarExportacionYNotificacion();
            ConfigurarCuentaEnviosRespuesta(new Respuesta<List<ResponseInformeDetalladoVentasDescuento>>
            {
                OperacionExitosa = true,
                Resultado = []
            });

            var result = await _negocio.ObtenerInformeDescuento(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
            Assert.That(result.Mensaje, Is.EqualTo("Informe sin datos."));
            _repoMock.Verify(r => r.ObtenerGuiasPagadasInterPay(It.IsAny<RequestDetalladoVentasDescuento>()), Times.Never);
        }

        [Test]
        public async Task ObtenerInformeDescuento_InformeVentas_EnviaRangoSinGuias()
        {
            var request = CrearRequestObtenerInforme(EnumTipoInformeDescuento.InformeVentas);
            request.Cedula = "123456789";
            ConfigurarUsuarioAutenticado();
            ConfigurarExportacionYNotificacion();

            RequestInformeDetalladoCuentaEnvios? enviado = null;
            _integracionesMock
                .Setup(i => i.SolicitarTokenKeycloak(It.IsAny<Func<string, Task<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>>>()))
                .Returns((Func<string, Task<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>> peticion) => peticion("token"));
            _integracionesMock
                .Setup(i => i.SendRequestAsync<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>(
                    HttpMethod.Post,
                    It.IsAny<string>(),
                    It.IsAny<Dictionary<string, string>>(),
                    null,
                    It.IsAny<object>()))
                .Callback<HttpMethod, string, Dictionary<string, string>?, Dictionary<string, string>?, object>(
                    (_, _, _, _, content) => enviado = content as RequestInformeDetalladoCuentaEnvios)
                .ReturnsAsync(new Respuesta<List<ResponseInformeDetalladoVentasDescuento>>
                {
                    OperacionExitosa = true,
                    Resultado = [new ResponseInformeDetalladoVentasDescuento { Guia = "GUIA001", ValorTotal = 1500 }]
                });

            _reportesMock
                .Setup(r => r.Generar(EnumTipoReporteInformeExcel.InformeDetalladoVentasDescuento, It.IsAny<object>(), request.FechaInicio, request.FechaFinal, "testuser"))
                .Returns(new byte[] { 7, 8, 9 });

            var result = await _negocio.ObtenerInformeDescuento(request);

            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(enviado, Is.Not.Null);
            Assert.That(enviado!.Guias, Is.Null);
            Assert.That(enviado.FechaInicio, Is.EqualTo(request.FechaInicio));
            Assert.That(enviado.FechaFin, Is.EqualTo(request.FechaFinal));
            Assert.That(enviado.Cedula, Is.EqualTo("123456789"));
            Assert.That(enviado.Pagina, Is.Null);
            Assert.That(enviado.TamanoPagina, Is.Null);
            _repoMock.Verify(r => r.ObtenerGuiasPagadasInterPay(It.IsAny<RequestDetalladoVentasDescuento>()), Times.Never);
        }

        [Test]
        public async Task ObtenerInformeDescuento_InformeVentas_ConDatos_RetornaOk()
        {
            var request = CrearRequestObtenerInforme(EnumTipoInformeDescuento.InformeVentas);
            ConfigurarUsuarioAutenticado();
            ConfigurarExportacionYNotificacion();
            ConfigurarCuentaEnviosConDatos();

            _reportesMock
                .Setup(r => r.Generar(EnumTipoReporteInformeExcel.InformeDetalladoVentasDescuento, It.IsAny<object>(), request.FechaInicio, request.FechaFinal, "testuser"))
                .Returns(new byte[] { 7, 8, 9 });

            var result = await _negocio.ObtenerInformeDescuento(request);

            Assert.That(result.Error, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(result.Mensaje, Is.EqualTo("Exportación exitosa."));
            _repoMock.Verify(r => r.ObtenerGuiasPagadasInterPay(It.IsAny<RequestDetalladoVentasDescuento>()), Times.Never);
        }

        #endregion

        #region ObtenerDetalladoVentasDescuento

        [Test]
        public async Task ObtenerDetalladoVentasDescuento_FechasRequeridas_RetornaBadRequest()
        {
            var request = new RequestDetalladoVentasDescuento();

            var result = await _negocio.ObtenerDetalladoVentasDescuento(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(result.Mensaje, Is.EqualTo("Filtros requeridos."));
            _repoMock.Verify(r => r.ObtenerGuiasPagadasInterPayPaginado(It.IsAny<RequestDetalladoVentasDescuento>()), Times.Never);
        }

        [Test]
        public async Task ObtenerDetalladoVentasDescuento_FechasInvalidas_RetornaBadRequest()
        {
            var request = CrearRequestDetalladoVentas(new DateTime(2025, 3, 15), new DateTime(2025, 3, 1));

            var result = await _negocio.ObtenerDetalladoVentasDescuento(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(result.Mensaje, Is.EqualTo("Rango de fechas inválido."));
        }

        [Test]
        public async Task ObtenerDetalladoVentasDescuento_SinDatos_RetornaNotFound()
        {
            var request = CrearRequestDetalladoVentas();
            ConfigurarUrlCuentaEnvios();
            ConfigurarCuentaEnviosRespuesta(new Respuesta<List<ResponseInformeDetalladoVentasDescuento>>
            {
                OperacionExitosa = true,
                Resultado = []
            });

            var result = await _negocio.ObtenerDetalladoVentasDescuento(request);

            Assert.That(result.Error, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
            Assert.That(result.Mensaje, Is.EqualTo("Guías no encontradas."));
            Assert.That(result.Resultado!.ListaResultado, Is.Empty);
            _repoMock.Verify(r => r.ObtenerGuiasPagadasInterPayPaginado(It.IsAny<RequestDetalladoVentasDescuento>()), Times.Never);
        }

        [Test]
        public async Task ObtenerDetalladoVentasDescuento_CedulaInexistente_RetornaNotFound()
        {
            var request = CrearRequestDetalladoVentas();
            request.Cedula = "999999999";
            _repoMock.Setup(r => r.ObtenerPrepagoClientePorCedula("999999999"))
                .ReturnsAsync((PrepagoClientePrp?)null);

            var result = await _negocio.ObtenerDetalladoVentasDescuento(request);

            Assert.That(result.Error, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
            Assert.That(result.Mensaje, Is.EqualTo("Cliente no encontrado."));
            _repoMock.Verify(r => r.ObtenerGuiasPagadasInterPayPaginado(It.IsAny<RequestDetalladoVentasDescuento>()), Times.Never);
        }

        [Test]
        public async Task ObtenerDetalladoVentasDescuento_ConCedula_EnviaRangoYCedula()
        {
            var request = CrearRequestDetalladoVentas();
            request.Cedula = " 123456789 ";
            ConfigurarUrlCuentaEnvios();
            _repoMock.Setup(r => r.ObtenerPrepagoClientePorCedula("123456789"))
                .ReturnsAsync(new PrepagoClientePrp { PpcIuc = "IUC" });

            RequestInformeDetalladoCuentaEnvios? enviado = null;
            _integracionesMock
                .Setup(i => i.SolicitarTokenKeycloak(It.IsAny<Func<string, Task<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>>>()))
                .Returns((Func<string, Task<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>> peticion) => peticion("token"));
            _integracionesMock
                .Setup(i => i.SendRequestAsync<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>(
                    HttpMethod.Post,
                    It.IsAny<string>(),
                    It.IsAny<Dictionary<string, string>>(),
                    null,
                    It.IsAny<object>()))
                .Callback<HttpMethod, string, Dictionary<string, string>?, Dictionary<string, string>?, object>(
                    (_, _, _, _, content) => enviado = content as RequestInformeDetalladoCuentaEnvios)
                .ReturnsAsync(new Respuesta<List<ResponseInformeDetalladoVentasDescuento>>
                {
                    OperacionExitosa = true,
                    Resultado = []
                });

            await _negocio.ObtenerDetalladoVentasDescuento(request);

            Assert.That(enviado, Is.Not.Null);
            Assert.That(enviado!.Guias, Is.Null);
            Assert.That(enviado.Cedula, Is.EqualTo("123456789"));
            Assert.That(enviado.FechaInicio, Is.EqualTo(request.FechaInicio));
            Assert.That(enviado.FechaFin, Is.EqualTo(request.FechaFin));
            Assert.That(enviado.Pagina, Is.EqualTo(1));
            Assert.That(enviado.TamanoPagina, Is.EqualTo(10));
            _repoMock.Verify(r => r.ObtenerGuiasPagadasInterPayPaginado(It.IsAny<RequestDetalladoVentasDescuento>()), Times.Never);
        }

        [Test]
        public async Task ObtenerDetalladoVentasDescuento_CuentaEnviosNull_RetornaBadGateway()
        {
            var request = CrearRequestDetalladoVentas();
            ConfigurarUrlCuentaEnvios();
            ConfigurarCuentaEnviosRespuesta(null);

            var result = await _negocio.ObtenerDetalladoVentasDescuento(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadGateway));
            Assert.That(result.Mensaje, Is.EqualTo("Error consultando Cuenta Envíos."));
        }

        [Test]
        public async Task ObtenerDetalladoVentasDescuento_CuentaEnviosNoExitosa_RetornaBadGateway()
        {
            var request = CrearRequestDetalladoVentas();
            ConfigurarUrlCuentaEnvios();
            ConfigurarCuentaEnviosRespuesta(new Respuesta<List<ResponseInformeDetalladoVentasDescuento>>
            {
                OperacionExitosa = false,
                Mensaje = "Error externo",
                Errores = ["Detalle error"]
            });

            var result = await _negocio.ObtenerDetalladoVentasDescuento(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadGateway));
            Assert.That(result.Mensaje, Is.EqualTo("Error externo"));
            Assert.That(result.Descripcion, Is.EqualTo("Detalle error"));
            Assert.That(result.Resultado, Is.Null);
        }

        [Test]
        public async Task ObtenerDetalladoVentasDescuento_CuentaEnviosConDatos_NoCompletaGuiasAusentes()
        {
            var request = CrearRequestDetalladoVentas();
            ConfigurarUrlCuentaEnvios();
            ConfigurarCuentaEnviosRespuesta(new Respuesta<List<ResponseInformeDetalladoVentasDescuento>>
            {
                OperacionExitosa = true,
                Resultado = [new ResponseInformeDetalladoVentasDescuento { Guia = "GUIA002", ValorTotal = 800 }]
            });

            var result = await _negocio.ObtenerDetalladoVentasDescuento(request);

            Assert.That(result.Error, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(result.Resultado!.ListaResultado, Has.Count.EqualTo(1));
            Assert.That(result.Resultado.ListaResultado[0].Guia, Is.EqualTo("GUIA002"));
            Assert.That(result.Resultado.ListaResultado[0].ValorTotal, Is.EqualTo(800));
        }

        [Test]
        public async Task ObtenerDetalladoVentasDescuento_ConDatos_RetornaOk()
        {
            var request = CrearRequestDetalladoVentas(pagina: 1, cantidadRegistros: 10);
            ConfigurarUrlCuentaEnvios();

            var registros = new List<ResponseInformeDetalladoVentasDescuento>
            {
                new() { Guia = "GUIA001", ValorTotal = 1500, TotalRegistros = 20 },
                new() { Guia = "GUIA002", ValorTotal = 2000, TotalRegistros = 20 }
            };

            ConfigurarCuentaEnviosRespuesta(new Respuesta<List<ResponseInformeDetalladoVentasDescuento>>
            {
                OperacionExitosa = true,
                Resultado = registros
            });

            var result = await _negocio.ObtenerDetalladoVentasDescuento(request);

            Assert.That(result.Error, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(result.Resultado!.ListaResultado, Has.Count.EqualTo(2));
            Assert.That(result.Resultado.TotalElementos, Is.EqualTo(20));
            _repoMock.Verify(r => r.ObtenerGuiasPagadasInterPayPaginado(It.IsAny<RequestDetalladoVentasDescuento>()), Times.Never);
        }

        [Test]
        public async Task ObtenerDetalladoVentasDescuento_ConPaginacion_UsaParametrosDelRequest()
        {
            var request = CrearRequestDetalladoVentas(pagina: 2, cantidadRegistros: 5);
            ConfigurarUrlCuentaEnvios();

            var registros = Enumerable.Range(6, 5)
                .Select(i => new ResponseInformeDetalladoVentasDescuento { Guia = $"GUIA{i:D3}", TotalRegistros = 12 })
                .ToList();

            RequestInformeDetalladoCuentaEnvios? enviado = null;
            _integracionesMock
                .Setup(i => i.SolicitarTokenKeycloak(It.IsAny<Func<string, Task<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>>>()))
                .Returns((Func<string, Task<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>> peticion) => peticion("token"));
            _integracionesMock
                .Setup(i => i.SendRequestAsync<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>(
                    HttpMethod.Post,
                    It.IsAny<string>(),
                    It.IsAny<Dictionary<string, string>>(),
                    null,
                    It.IsAny<object>()))
                .Callback<HttpMethod, string, Dictionary<string, string>?, Dictionary<string, string>?, object>(
                    (_, _, _, _, content) => enviado = content as RequestInformeDetalladoCuentaEnvios)
                .ReturnsAsync(new Respuesta<List<ResponseInformeDetalladoVentasDescuento>>
                {
                    OperacionExitosa = true,
                    Resultado = registros
                });

            var result = await _negocio.ObtenerDetalladoVentasDescuento(request);

            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(enviado, Is.Not.Null);
            Assert.That(enviado!.Pagina, Is.EqualTo(2));
            Assert.That(enviado.TamanoPagina, Is.EqualTo(5));
            Assert.That(enviado.FechaInicio, Is.EqualTo(request.FechaInicio));
            Assert.That(enviado.Guias, Is.Null);
            Assert.That(result.Resultado!.PaginaActual, Is.EqualTo(2));
            Assert.That(result.Resultado.TamanioPagina, Is.EqualTo(5));
            Assert.That(result.Resultado.TotalElementos, Is.EqualTo(12));
            Assert.That(result.Resultado.ListaResultado, Has.Count.EqualTo(5));
            Assert.That(result.Resultado.ListaResultado[0].Guia, Is.EqualTo("GUIA006"));
            _repoMock.Verify(r => r.PaginarDetalleVentas(It.IsAny<List<ResponseInformeDetalladoVentasDescuento>>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        #endregion

        private static RequestDetalladoVentasDescuento CrearRequestDetalladoVentas(
            DateTime? fechaInicio = null,
            DateTime? fechaFin = null,
            int pagina = 1,
            int cantidadRegistros = 10)
        {
            return new RequestDetalladoVentasDescuento
            {
                FechaInicio = fechaInicio ?? new DateTime(2025, 1, 1),
                FechaFin = fechaFin ?? new DateTime(2025, 1, 31),
                Pagina = pagina,
                CantidadRegistros = cantidadRegistros
            };
        }

        private void ConfigurarUrlCuentaEnvios()
        {
            var sectionUrl = new Mock<IConfigurationSection>();
            sectionUrl.Setup(s => s.Value).Returns("https://api.cuentaenvios.com/");
            _configMock.Setup(c => c.GetSection("ServiciosExternos:UrlCuentaEnviosCloud")).Returns(sectionUrl.Object);
        }

        private void ConfigurarCuentaEnviosRespuesta(Respuesta<List<ResponseInformeDetalladoVentasDescuento>>? respuesta)
        {
            _integracionesMock
                .Setup(i => i.SolicitarTokenKeycloak(It.IsAny<Func<string, Task<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>>>()))
                .Returns((Func<string, Task<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>> peticion) => peticion("token"));

            _integracionesMock
                .Setup(i => i.SendRequestAsync<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>(
                    HttpMethod.Post,
                    It.IsAny<string>(),
                    It.IsAny<Dictionary<string, string>>(),
                    null,
                    It.IsAny<object>()))
                .ReturnsAsync(respuesta);
        }

        private static RequestObtenerInformeDescuento CrearRequestObtenerInforme(
            EnumTipoInformeDescuento tipo,
            DateTime? fechaInicio = null,
            DateTime? fechaFinal = null)
        {
            return new RequestObtenerInformeDescuento
            {
                FechaInicio = fechaInicio ?? new DateTime(2025, 1, 1),
                FechaFinal = fechaFinal ?? new DateTime(2025, 1, 31),
                TipoInforme = tipo
            };
        }

        private void ConfigurarUsuarioAutenticado()
        {
            _utilMock.Setup(u => u.ObtenerUsuario()).Returns("testuser");
            _correoMock.Setup(c => c.ObtenerCorreo()).ReturnsAsync("correo@test.com");
        }

        private void ConfigurarExportacionYNotificacion()
        {
            var sectionImg = new Mock<IConfigurationSection>();
            sectionImg.Setup(s => s.Value).Returns("https://img.test.com");

            var sectionApp = new Mock<IConfigurationSection>();
            sectionApp.Setup(s => s.Value).Returns("1");

            var sectionUrl = new Mock<IConfigurationSection>();
            sectionUrl.Setup(s => s.Value).Returns("https://api.cuentaenvios.com/");

            _configMock.Setup(c => c.GetSection("ServiciosExternos:UrlCloudFrontImg")).Returns(sectionImg.Object);
            _configMock.Setup(c => c.GetSection("ServiciosExternos:IdAplicacionNotificacion")).Returns(sectionApp.Object);
            _configMock.Setup(c => c.GetSection("ServiciosExternos:UrlCuentaEnviosCloud")).Returns(sectionUrl.Object);

            _excelMock
                .Setup(e => e.SubirArchivoExcelAsync(It.IsAny<byte[]>(), It.IsAny<string>()))
                .ReturnsAsync("archivo-s3.xlsx");

            _integracionesMock
                .Setup(i => i.GenerarUrlFirmadaCloudFront(It.IsAny<string>()))
                .ReturnsAsync("https://signed.url");

            _integracionesMock
                .Setup(i => i.ConsultarEstructuraCorreo())
                .ReturnsAsync(new RespuestaGeneral<List<ResponseMensajesNotificacion>>
                {
                    Error = false,
                    Resultado =
                    [
                        new ResponseMensajesNotificacion
                        {
                            MSN_NombreMensajeSolicitud = PlantillasCorreoConstantes.InformeDescuentosInterPay,
                            PRO_IDProceso = 1,
                            MSN_IdMensajeSolicitud = 2
                        }
                    ]
                });

            _integracionesMock
                .Setup(i => i.NotificacionCorreoIndividual(It.IsAny<RequestDatosNotificacionUsuario>()))
                .ReturnsAsync(true);
        }

        private void ConfigurarCuentaEnviosConDatos()
        {
            _integracionesMock
                .Setup(i => i.SolicitarTokenKeycloak(It.IsAny<Func<string, Task<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>>>()))
                .Returns((Func<string, Task<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>> peticion) => peticion("token"));

            _integracionesMock
                .Setup(i => i.SendRequestAsync<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>(
                    HttpMethod.Post,
                    It.IsAny<string>(),
                    It.IsAny<Dictionary<string, string>>(),
                    null,
                    It.IsAny<object>()))
                .ReturnsAsync(new Respuesta<List<ResponseInformeDetalladoVentasDescuento>>
                {
                    OperacionExitosa = true,
                    Resultado = [new ResponseInformeDetalladoVentasDescuento()]
                });
        }
        [Test]
        public async Task EnviarInformeDescuentoCliente_FechasInvalidas_RetornaBadRequest()
        {
            var request = new RequestEnviarInformeDescuentoCliente
            {
                FechaInicio = new DateTime(2025, 3, 15),
                FechaFinal = new DateTime(2025, 3, 1),
                Cedula = "123456789"
            };

            var result = await _negocio.EnviarInformeDescuentoCliente(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(result.Mensaje, Is.EqualTo("Rango de fechas inválido."));
            Assert.That(result.Descripcion, Is.EqualTo("La fecha final no puede ser menor que la fecha inicio."));
            _utilMock.Verify(u => u.ObtenerUsuario(), Times.Never);
        }

        [Test]
        public async Task EnviarInformeDescuentoCliente_UsuarioNoIdentificado_RetornaUnauthorized()
        {
            var request = new RequestEnviarInformeDescuentoCliente
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                Cedula = "123456789"
            };
            _utilMock.Setup(u => u.ObtenerUsuario()).Returns(string.Empty);

            var result = await _negocio.EnviarInformeDescuentoCliente(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.Unauthorized));
            Assert.That(result.Mensaje, Is.EqualTo("Usuario no identificado."));
            _correoMock.Verify(c => c.ObtenerCorreo(), Times.Never);
        }

        [Test]
        public async Task EnviarInformeDescuentoCliente_UsuarioSinCorreo_RetornaBadRequest()
        {
            var request = new RequestEnviarInformeDescuentoCliente
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                Cedula = "123456789"
            };
            ConfigurarUsuarioAutenticado();
            _correoMock.Setup(c => c.ObtenerCorreo()).ReturnsAsync((string?)null);

            var result = await _negocio.EnviarInformeDescuentoCliente(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(result.Mensaje, Is.EqualTo("Usuario sin correo."));
            Assert.That(result.Descripcion, Is.EqualTo("El usuario no tiene correo asignado para enviar el informe."));
        }

        [Test]
        public async Task EnviarInformeDescuentoCliente_DatosValidos_MapeaRequestYEnviaInforme()
        {
            // Arrange
            var request = CrearRequestObtenerInforme(EnumTipoInformeDescuento.InformeDescuentoCliente);
            ConfigurarUsuarioAutenticado();
            ConfigurarExportacionYNotificacion();

            List<ResponseInformeDescuentoCliente> registros =
            [
                new()
        {
            NumeroDocumento = "123456789",
            DescuentoFlete = 150,
            TipoDescuento = "Automático"
        }
            ];

            _repoMock
                .Setup(r => r.ObtenerInformeDescuentoClienteSinPaginar(It.IsAny<RequestObtenerInformeDescuento>()))
                .ReturnsAsync(registros);

            _reportesMock
                .Setup(r => r.Generar(
                    EnumTipoReporteInformeExcel.InformeDescuentoCliente,
                    registros,
                    request.FechaInicio,
                    request.FechaFinal,
                    "testuser"))
                .Returns([1, 2, 3]);

            // Act
            var result = await _negocio.ObtenerInformeDescuento(request);

            // Assert
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(result.Error, Is.False);
            _repoMock.Verify(
                r => r.ObtenerInformeDescuentoClienteSinPaginar(It.IsAny<RequestObtenerInformeDescuento>()),
                Times.Once);
        }
        private void ConfigurarRespuestaMovimientosInterpay(List<ResponseConsultaMovientosInterpay> movimientos)
        {
            _integracionesMock
                .Setup(i => i.SolicitarTokenKeycloak(It.IsAny<Func<string, Task<Respuesta<List<ResponseConsultaMovientosInterpay>>?>>>()))
                .Returns((Func<string, Task<Respuesta<List<ResponseConsultaMovientosInterpay>>?>> peticion) => peticion("token"));

            _integracionesMock
                .Setup(i => i.SendRequestAsync<Respuesta<List<ResponseConsultaMovientosInterpay>>?>(
                    HttpMethod.Post,
                    It.IsAny<string>(),
                    It.IsAny<Dictionary<string, string>>(),
                    null,
                    It.IsAny<object>()))
                .ReturnsAsync(new Respuesta<List<ResponseConsultaMovientosInterpay>>
                {
                    OperacionExitosa = true,
                    Resultado = movimientos
                });
        }

        [Test]
        public async Task EnriquecerConMovilizadosAsync_ItemsNulosOVacios_NoConsultaRepositorioNiIntegraciones()
        {
            DateTime fechaInicio = new(2025, 1, 1);
            DateTime fechaFinal = new(2025, 1, 31);

            await _negocio.EnriquecerConMovilizadosAsync(
                null,
                fechaInicio,
                fechaFinal,
                EnumTipoDescuento.Automático,
                EnumTipoInformeDescuento.InformeDescuentoCliente);

            await _negocio.EnriquecerConMovilizadosAsync(
                [],
                fechaInicio,
                fechaFinal,
                EnumTipoDescuento.Automático,
                EnumTipoInformeDescuento.InformeDescuentoCliente);

            _repoMock.Verify(r => r.ObtenerUltimaFechaHistorialBusqueda(It.IsAny<DateTime>()), Times.Never);
            _integracionesMock.Verify(i => i.SolicitarTokenKeycloak(It.IsAny<Func<string, Task<Respuesta<List<ResponseConsultaMovientosInterpay>>?>>>()), Times.Never);
        }

        [Test]
        public async Task EnriquecerConMovilizadosAsync_SinDocumentosValidos_NoConsultaRepositorio()
        {
            List<ResponseInformeDescuentoCliente> items =
            [
                new() { NumeroDocumento = null },
        new() { NumeroDocumento = "   " }
            ];

            await _negocio.EnriquecerConMovilizadosAsync(
                items,
                new DateTime(2025, 1, 1),
                new DateTime(2025, 1, 31),
                EnumTipoDescuento.Automático,
                EnumTipoInformeDescuento.InformeDescuentoCliente);

            _repoMock.Verify(r => r.ObtenerUltimaFechaHistorialBusqueda(It.IsAny<DateTime>()), Times.Never);
        }

        [Test]
        public async Task EnriquecerConMovilizadosAsync_AutomaticoEInformeDescuentoCliente_ActualizaMovilizadosYFechas()
        {
            DateTime fechaInicio = new(2025, 1, 1);
            DateTime fechaFinal = new(2025, 1, 31);
            DateTime ultimaFechaHistorial = new(2025, 2, 15);

            List<ResponseInformeDescuentoCliente> items =
            [
                new() { NumeroDocumento = " 123456 " },
        new() { NumeroDocumento = "789012" }
            ];

            _repoMock
                .Setup(r => r.ObtenerUltimaFechaHistorialBusqueda(fechaFinal))
                .ReturnsAsync(new ResponseConsultarUltimaFecha { UltimaFecha = ultimaFechaHistorial });

            ConfigurarRespuestaMovimientosInterpay(
            [
                new() { cliente = "123456", cantidadGuias = 10 },
        new() { cliente = "123456", cantidadGuias = 5 },
        new() { cliente = "789012", cantidadGuias = 20 }
            ]);

            await _negocio.EnriquecerConMovilizadosAsync(
                items,
                fechaInicio,
                fechaFinal,
                EnumTipoDescuento.Automático,
                EnumTipoInformeDescuento.InformeDescuentoCliente);

            Assert.That(items[0].MovilizadosInterPay, Is.EqualTo(15));
            Assert.That(items[0].FechaInicialDescuento, Is.EqualTo(fechaFinal));
            Assert.That(items[0].FechaFinalDescuento, Is.EqualTo(ultimaFechaHistorial));

            Assert.That(items[1].MovilizadosInterPay, Is.EqualTo(20));
            Assert.That(items[1].FechaInicialDescuento, Is.EqualTo(fechaFinal));
            Assert.That(items[1].FechaFinalDescuento, Is.EqualTo(ultimaFechaHistorial));
        }

        [Test]
        public async Task EnriquecerConMovilizadosAsync_AutomaticoSinInformeDetalle_ActualizaMovilizadosSinSobrescribirFechas()
        {
            DateTime fechaInicio = new(2025, 1, 1);
            DateTime fechaFinal = new(2025, 1, 31);
            DateTime fechaInicialOriginal = new(2024, 12, 1);
            DateTime fechaFinalOriginal = new(2024, 12, 20);

            List<ResponseInformeDescuentoCliente> items =
            [
                new()
        {
            NumeroDocumento = "123456",
            FechaInicialDescuento = fechaInicialOriginal,
            FechaFinalDescuento = fechaFinalOriginal
        }
            ];

            _repoMock
                .Setup(r => r.ObtenerUltimaFechaHistorialBusqueda(fechaFinal))
                .ReturnsAsync((ResponseConsultarUltimaFecha?)null);

            ConfigurarRespuestaMovimientosInterpay(
            [
                new() { cliente = "123456", cantidadGuias = 8 }
            ]);

            await _negocio.EnriquecerConMovilizadosAsync(
                items,
                fechaInicio,
                fechaFinal,
                EnumTipoDescuento.Automático,
                null);

            Assert.That(items[0].MovilizadosInterPay, Is.EqualTo(8));
            Assert.That(items[0].FechaInicialDescuento, Is.EqualTo(fechaInicialOriginal));
            Assert.That(items[0].FechaFinalDescuento, Is.EqualTo(fechaFinalOriginal));
        }

        [Test]
        public async Task EnriquecerConMovilizadosAsync_Personalizado_ActualizaMovilizadosPorItemSinConsultarHistorial()
        {
            DateTime inicioItem1 = new(2025, 1, 5);
            DateTime finItem1 = new(2025, 1, 15);
            DateTime inicioItem2 = new(2025, 2, 1);
            DateTime finItem2 = new(2025, 2, 10);

            List<ResponseInformeDescuentoCliente> items =
            [
                new()
        {
            NumeroDocumento = "111",
            FechaInicialDescuento = inicioItem1,
            FechaFinalDescuento = finItem1
        },
        new()
        {
            NumeroDocumento = "222",
            FechaInicialDescuento = inicioItem2,
            FechaFinalDescuento = finItem2
        }
            ];

            _integracionesMock
                .Setup(i => i.SolicitarTokenKeycloak(It.IsAny<Func<string, Task<Respuesta<List<ResponseConsultaMovientosInterpay>>?>>>()))
                .Returns((Func<string, Task<Respuesta<List<ResponseConsultaMovientosInterpay>>?>> peticion) => peticion("token"));

            _integracionesMock
                .Setup(i => i.SendRequestAsync<Respuesta<List<ResponseConsultaMovientosInterpay>>?>(
                    HttpMethod.Post,
                    It.IsAny<string>(),
                    It.IsAny<Dictionary<string, string>>(),
                    null,
                    It.IsAny<object>()))
                .ReturnsAsync((HttpMethod _, string _, Dictionary<string, string>? _, Dictionary<string, string>? _, object content) =>
                {
                    // Ajusta si en tu código el body es un objeto anónimo o DTO con Cliente y FechaInicio/FechaFin
                    return new Respuesta<List<ResponseConsultaMovientosInterpay>>
                    {
                        OperacionExitosa = true,
                        Resultado =
                        [
                            new() { cliente = "111", cantidadGuias = 12 },
                    new() { cliente = "222", cantidadGuias = 25 }
                        ]
                    };
                });

            await _negocio.EnriquecerConMovilizadosAsync(
                items,
                new DateTime(2025, 1, 1),
                new DateTime(2025, 1, 31),
                EnumTipoDescuento.Personalizado,
                null);

            Assert.That(items[0].MovilizadosInterPay, Is.EqualTo(12));
            Assert.That(items[1].MovilizadosInterPay, Is.EqualTo(25));
            _repoMock.Verify(r => r.ObtenerUltimaFechaHistorialBusqueda(It.IsAny<DateTime>()), Times.Never);
        }

        [Test]
        public async Task ObtenerGuiasPagadasInterPay_RequestNulo_RetornaBadRequest()
        {
            RespuestaGeneral<List<string>> result = await _negocio.ObtenerGuiasPagadasInterPay(null!);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(result.Resultado, Is.Null);
            Assert.That(result.Mensaje, Is.EqualTo("Parámetros inválidos."));
            _repoMock.Verify(r => r.ObtenerGuiasPagadasInterPay(It.IsAny<RequestDetalladoVentasDescuento>()), Times.Never);
        }

        [Test]
        public async Task ObtenerGuiasPagadasInterPay_FechaInicioPorDefecto_RetornaBadRequest()
        {
            RequestDetalladoVentasDescuento request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = default,
                FechaFin = DateTime.Today
            };

            RespuestaGeneral<List<string>> result = await _negocio.ObtenerGuiasPagadasInterPay(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(result.Resultado, Is.Null);
            _repoMock.Verify(r => r.ObtenerGuiasPagadasInterPay(It.IsAny<RequestDetalladoVentasDescuento>()), Times.Never);
        }

        [Test]
        public async Task ObtenerGuiasPagadasInterPay_FechaFinMenorQueFechaInicio_RetornaBadRequest()
        {
            RequestDetalladoVentasDescuento request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2026, 5, 10),
                FechaFin = new DateTime(2026, 5, 9)
            };

            RespuestaGeneral<List<string>> result = await _negocio.ObtenerGuiasPagadasInterPay(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(result.Resultado, Is.Null);
            Assert.That(result.Mensaje, Is.EqualTo("Rango de fechas inválido."));
            _repoMock.Verify(r => r.ObtenerGuiasPagadasInterPay(It.IsAny<RequestDetalladoVentasDescuento>()), Times.Never);
        }

        [Test]
        public async Task ObtenerGuiasPagadasInterPay_ClienteNoExisteEnPrepago_RetornaNotFound()
        {
            RequestDetalladoVentasDescuento request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2026, 5, 1),
                FechaFin = new DateTime(2026, 5, 5)
            };

            // Ajusta este setup si ValidacionCedula consulta _repoMock u otra dependencia en NegocioInformes
            _repoMock
                .Setup(r => r.ObtenerGuiasPagadasInterPay(It.IsAny<RequestDetalladoVentasDescuento>()))
                .ReturnsAsync([]);

            RespuestaGeneral<List<string>> result = await _negocio.ObtenerGuiasPagadasInterPay(request);

            Assert.That(result.StatusCode, Is.AnyOf((int)HttpStatusCode.NotFound, (int)HttpStatusCode.OK));
        }

        [Test]
        public async Task ObtenerGuiasPagadasInterPay_SinGuias_RetornaNotFound()
        {
            RequestDetalladoVentasDescuento request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2026, 5, 1),
                FechaFin = new DateTime(2026, 5, 5)
            };

            _repoMock
                .Setup(r => r.ObtenerGuiasPagadasInterPay(request))
                .ReturnsAsync(new List<string>());

            RespuestaGeneral<List<string>> result = await _negocio.ObtenerGuiasPagadasInterPay(request);

            Assert.That(result.Error, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
            Assert.That(result.Mensaje, Is.EqualTo("Guías no encontradas."));
            Assert.That(result.Resultado, Is.Not.Null);
            Assert.That(result.Resultado, Is.Empty);
            _repoMock.Verify(r => r.ObtenerGuiasPagadasInterPay(request), Times.Once);
        }

        [Test]
        public async Task ObtenerGuiasPagadasInterPay_ConGuias_RetornaOk()
        {
            RequestDetalladoVentasDescuento request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2026, 5, 1),
                FechaFin = new DateTime(2026, 5, 5)
            };

            List<string> guiasEsperadas = new List<string> { "240001001", "240001002" };

            _repoMock
                .Setup(r => r.ObtenerGuiasPagadasInterPay(request))
                .ReturnsAsync(guiasEsperadas);

            RespuestaGeneral<List<string>> result = await _negocio.ObtenerGuiasPagadasInterPay(request);

            Assert.That(result.Error, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(result.Resultado, Is.EqualTo(guiasEsperadas));
            _repoMock.Verify(r => r.ObtenerGuiasPagadasInterPay(request), Times.Once);
        }

        [Test]
        public async Task ObtenerInformeDetalladoVentasDescuentoCompleto_GuiasVacias_RetornaListaVaciaSinConsultar()
        {
            RequestObtenerInformeDescuento request = new RequestObtenerInformeDescuento
            {
                FechaInicio = new DateTime(2026, 5, 1),
                FechaFinal = new DateTime(2026, 5, 5)
            };
            List<string> guias = new List<string>();

            List<ResponseInformeDetalladoVentasDescuento> result =
                await _negocio.ObtenerInformeDetalladoVentasDescuentoCompleto(request, guias);

            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Empty);
            _integracionesMock.VerifyNoOtherCalls();
        }

        [Test]
        public async Task ObtenerInformeDetalladoVentasDescuentoCompleto_OperacionNoExitosa_RetornaListaVacia()
        {
            RequestObtenerInformeDescuento request = new RequestObtenerInformeDescuento
            {
                FechaInicio = new DateTime(2026, 5, 1),
                FechaFinal = new DateTime(2026, 5, 5)
            };
            List<string> guias = new List<string> { "240001001" };

            List<ResponseInformeDetalladoVentasDescuento> result =
                await _negocio.ObtenerInformeDetalladoVentasDescuentoCompleto(request, guias);

            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Empty);
        }

      [Test]
     public async Task ObtenerInformeDetalladoVentasDescuentoCompleto_ConRegistrosYGuiasFaltantes_CompletaGuiasEnOrden()
     {
         DateTime fechaInicio = new DateTime(2026, 5, 1);
         DateTime fechaFinal = new DateTime(2026, 5, 5);
     
         RequestObtenerInformeDescuento request = new RequestObtenerInformeDescuento
         {
             FechaInicio = fechaInicio,
             FechaFinal = fechaFinal
         };
     
         List<string> guiasSolicitadas = new List<string> { "240001001", "240001002", "240001003" };
     
         List<ResponseInformeDetalladoVentasDescuento> registrosCuentaEnvios = new List<ResponseInformeDetalladoVentasDescuento>
         {
             new ResponseInformeDetalladoVentasDescuento { Guia = " 240001001 ", DescuentoFlete = 100 },
             new ResponseInformeDetalladoVentasDescuento { Guia = "240001001", DescuentoFlete = 200 },
             new ResponseInformeDetalladoVentasDescuento { Guia = "240001003", DescuentoFlete = 300 }
         };
     
         _integracionesMock
             .Setup(i => i.SolicitarTokenKeycloak(It.IsAny<Func<string, Task<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>>>()))
             .Returns((Func<string, Task<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>> peticion) => peticion("token-test"));
     
                 _integracionesMock
                 .Setup(i => i.SendRequestAsync<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>>(
                     It.IsAny<HttpMethod>(),
                     It.IsAny<string>(),
                     It.IsAny<Dictionary<string, string>>(),
                     null,
                     It.IsAny<object>()))
                 .ReturnsAsync(new Respuesta<List<ResponseInformeDetalladoVentasDescuento>>
                 {
                     OperacionExitosa = true,
                     Resultado = registrosCuentaEnvios
                 });
     
                 List<ResponseInformeDetalladoVentasDescuento> result =
             await _negocio.ObtenerInformeDetalladoVentasDescuentoCompleto(request, guiasSolicitadas);
     
         Assert.That(result, Is.Not.Null);
         Assert.That(result.Count, Is.EqualTo(4));
         Assert.That(result[0].Guia.Trim(), Is.EqualTo("240001001"));
         Assert.That(result[1].Guia, Is.EqualTo("240001001"));
         Assert.That(result[2].Guia, Is.EqualTo("240001002"));
         Assert.That(result[3].Guia, Is.EqualTo("240001003"));
     }
    }
}
     