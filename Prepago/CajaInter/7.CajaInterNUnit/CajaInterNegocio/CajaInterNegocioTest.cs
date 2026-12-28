using _2.CajaInterContratosDatos.ModelosPrepago;
using _3.CajaInterNegocio;
using _4.CajaInterDatos.Interface;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Generico;
using _6.CajaInterTransversal.Interface;
using Moq;
using System.Data;
using System.Net;

namespace _7.CajaInterNUnit.CajaInterNegocio
{
    public class CajaInterNegocioTest
    {
        private Mock<IRepositorio> _repoMock;
        private Mock<IUtilidades> _utilMock;
        private Negocio _negocio;

        [SetUp]
        public void SetUp()
        {
            _repoMock = new Mock<IRepositorio>();
            _utilMock = new Mock<IUtilidades>();
            _utilMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilMock.Setup(u => u.DescargarExcelCifrado(It.IsAny<DataTable>(), It.IsAny<string>(), It.IsAny<string>())).Returns(new byte[] { 1, 2, 3 });
            _utilMock.Setup(u => u.ReemplazarNumerosPorEspacio(It.IsAny<string>())).Returns<string>(s => s);

            _negocio = new Negocio(_repoMock.Object, _utilMock.Object);
        }

        [Test]
        public async Task ObtenerArchivoDistribucionPagosPendientes_ReturnsFile_WhenDataExists()
        {
            var pagos = new List<SolicitudTransferenciaPrp>
        {
            new SolicitudTransferenciaPrp
            {
                StpValor = 100,
                StpBancoTransferencia = "Banco1",
                StpFechaPago = DateTime.Now,
                StpIdMovimiento = 1,
                StpIdEstadoMovimientoNavigation = new EstadoMovimientoPrp { EmpNombreEstadoMovimientoPrp = "Aprobado" },
                StpFechaSolicitud = DateTime.Now.AddDays(-1)
            }
        };
            _repoMock.Setup(r => r.ObtenerDistribucionPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(pagos);

            var result = await _negocio.ObtenerArchivoDistribucionPagosPendientes(DateTime.Now.AddDays(-1), DateTime.Now, "archivo.xlsx");

            Assert.That(result, Is.Not.Null.And.Length.GreaterThan(0));
        }

        [Test]
        public async Task ObtenerArchivoDistribucionPagosPendientes_ReturnsEmpty_WhenNoData()
        {
            _repoMock.Setup(r => r.ObtenerDistribucionPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(new List<SolicitudTransferenciaPrp>());

            var result = await _negocio.ObtenerArchivoDistribucionPagosPendientes(DateTime.Now.AddDays(-1), DateTime.Now, "archivo.xlsx");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task ObtenerConsolidadoDistribucionPagosPendientes_ReturnsConsolidado_WhenDataExists()
        {
            var pagos = new List<SolicitudTransferenciaPrp>
        {
            new SolicitudTransferenciaPrp
            {
                StpValor = 100,
                StpBancoTransferencia = "Banco1",
                StpFechaPago = DateTime.Now,
                StpIdMovimiento = 1,
                StpIdEstadoMovimientoNavigation = new EstadoMovimientoPrp { EmpNombreEstadoMovimientoPrp = "Aprobado" },
                StpFechaSolicitud = DateTime.Now.AddDays(-1)
            }
        };
            _repoMock.Setup(r => r.ObtenerDistribucionPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(pagos);

            var result = await _negocio.ObtenerConsolidadoDistribucionPagosPendientes(DateTime.Now.AddDays(-1), DateTime.Now);

            Assert.That(result.Resultado, Is.Not.Null.And.Count.GreaterThan(0));
        }

        [Test]
        public async Task ObtenerConsolidadoDistribucionPagosPendientes_ReturnsEmpty_WhenNoData()
        {
            _repoMock.Setup(r => r.ObtenerDistribucionPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(new List<SolicitudTransferenciaPrp>());

            var result = await _negocio.ObtenerConsolidadoDistribucionPagosPendientes(DateTime.Now.AddDays(-1), DateTime.Now);

            Assert.That(result.Resultado, Is.Empty);
        }

        [Test]
        public async Task ObtenerPagosPendientes_ReturnsData_WhenListNotEmpty()
        {
            var lista = new ResultadoPaginado<ResponseReportePagosPendientesTransferencias>(
                new List<ResponseReportePagosPendientesTransferencias>
                {
                    new ResponseReportePagosPendientesTransferencias
                    {
                        Valor = 100,
                        Entidad = "Entidad1"
                    }
                },
                numeroPagina: 1,
                tamanioPagina: 10,
                elementos: 1
            );

            _repoMock.Setup(r => r.ObtenerPagosPendientes(It.IsAny<RequestReportePagosPendientesTransferencias>())).ReturnsAsync(lista);

            var result = await _negocio.ObtenerPagosPendientes(new RequestReportePagosPendientesTransferencias());

            Assert.That(result.Resultado.ListaResultado, Is.Not.Empty);
            Assert.That(result.Resultado.ListaResultado[0].Entidad, Is.EqualTo("Entidad1"));
        }

        [Test]
        public async Task ObtenerPagosPendientes_ReturnsEmpty_WhenListEmpty()
        {
            var lista = new ResultadoPaginado<ResponseReportePagosPendientesTransferencias>(
                new List<ResponseReportePagosPendientesTransferencias>(),
                numeroPagina: 1,
                tamanioPagina: 10,
                elementos: 0
            );

            _repoMock.Setup(r => r.ObtenerPagosPendientes(It.IsAny<RequestReportePagosPendientesTransferencias>())).ReturnsAsync(lista);

            var result = await _negocio.ObtenerPagosPendientes(new RequestReportePagosPendientesTransferencias());

            Assert.That(result.Resultado.ListaResultado, Is.Empty);
        }

        [Test]
        public async Task ObtenerArchivoPagosPendientes_ReturnsFile_WhenDataExists()
        {
            var lista = new List<ResponseReportePagosPendientesTransferencias>
        {
            new ResponseReportePagosPendientesTransferencias
            {
                Valor = 100,
                Entidad = "Entidad1"
            }
        };
            _repoMock.Setup(r => r.ObtenerListaPagosPendientes(It.IsAny<RequestReportePagosPendientesTransferencias>())).ReturnsAsync(lista);

            var result = await _negocio.ObtenerArchivoPagosPendientes(DateTime.Now.AddDays(-1), DateTime.Now, "Entidad1", "archivo.xlsx");

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public async Task ObtenerArchivoPagosPendientes_ReturnsEmpty_WhenNoData()
        {
            _repoMock.Setup(r => r.ObtenerListaPagosPendientes(It.IsAny<RequestReportePagosPendientesTransferencias>())).ReturnsAsync(new List<ResponseReportePagosPendientesTransferencias>());

            var result = await _negocio.ObtenerArchivoPagosPendientes(DateTime.Now.AddDays(-1), DateTime.Now, "Entidad1", "archivo.xlsx");

            Assert.That(result, Is.Empty);
        }

        // Repite la estructura para los métodos de PagosRealizados, TiempoPago, CajaInterpay y DineroMovido
        // Incluye pruebas para los else y para asignar valores a todas las propiedades de las entidades consumidas

        // Ejemplo para método estático ConvertirTabla
        [Test]
        public void ConvertirTabla_ReturnsDataTable()
        {
            var data = new List<ResponseDineroMovido>
        {
            new ResponseDineroMovido { Valor = 100 }
        };

            var dt = Negocio.ConvertirTabla(data);

            Assert.That(dt.Rows.Count, Is.EqualTo(1));
            Assert.That(dt.Columns.Contains("Valor"));
        }

        [Test]
        public async Task ObtenerPagosRealizados_MultiplesBancos_IncluyeOtros()
        {
            // Arrange
            var pagos = new List<SolicitudTransferenciaPrp>
    {
        new() { StpValor = 100, StpBancoTransferencia = "Banco1" },
        new() { StpValor = 200, StpBancoTransferencia = "Banco2" },
        new() { StpValor = 300, StpBancoTransferencia = "Banco3" },
        new() { StpValor = 400, StpBancoTransferencia = "Banco4" },
        new() { StpValor = 500, StpBancoTransferencia = "Banco5" }
    };
            _repoMock.Setup(r => r.ObtenerPagosRealizados(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(pagos);

            // Act
            var result = await _negocio.ObtenerPagosRealizados(DateTime.Now, DateTime.Now);

            // Assert
            Assert.That(result.Resultado.Count, Is.EqualTo(5)); // 4 bancos + "Otros"
            Assert.That(result.Resultado.Any(x => x.Banco == "Otros"));
        }

        [Test]
        public async Task ObtenerArchivoPagosRealizados_EmptyData_ReturnsEmptyArray()
        {
            // Arrange
            _repoMock.Setup(r => r.ObtenerPagosRealizados(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(new List<SolicitudTransferenciaPrp>());

            // Act
            var result = await _negocio.ObtenerArchivoPagosRealizados(DateTime.Now, DateTime.Now, "test.xlsx");

            // Assert
            Assert.That(result, Is.Empty);
            _repoMock.Verify(r => r.ObtenerPagosRealizados(It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Once);
        }

        [Test]
        public async Task ObtenerArchivoTiempoPago_ValidData_ReturnsFile()
        {
            // Arrange
            var pagos = new List<SolicitudTransferenciaPrp>
    {
        new() { StpFechaSolicitud = DateTime.Now.AddDays(-2), StpFechaPago = DateTime.Now, StpIdMovimiento = 1 }
    };
            _repoMock.Setup(r => r.ObtenerPagosRealizadosporFechaSolicitud(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(pagos);

            // Act
            var result = await _negocio.ObtenerArchivoTiempoPago(DateTime.Now.AddDays(-5), DateTime.Now, "tiempos.xlsx");

            // Assert
            Assert.That(result, Is.Not.Empty);
            _utilMock.Verify(u => u.DescargarExcelCifrado(It.IsAny<DataTable>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        [Test]
        public async Task ObtenerTiemposPagos_EmptyData_ReturnsZero()
        {
            // Arrange
            _repoMock.Setup(r => r.ObtenerPagosRealizadosporFechaSolicitud(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(new List<SolicitudTransferenciaPrp>());

            // Act
            var result = await _negocio.ObtenerTiemposPagos(DateTime.Now, DateTime.Now);

            // Assert
            Assert.That(result.Resultado, Is.EqualTo(0));
        }

        [Test]
        public async Task ObtenerArchivoCajaInterpay_FilteredByTipoMovimiento_ReturnsFilteredData()
        {
            // Arrange
            var movimientos = new List<ResponseReporteMovimientoCajaInterpay>
            {
                new() { TipoMovimiento = "RecargaQR", Valor = 100 },
                new() { TipoMovimiento = "Retiro", Valor = 50 }
            };
            _repoMock.Setup(r => r.ObtenerListadoMovimientosCajaInterpay(It.IsAny<RequestReporteCajaInterpay>())).ReturnsAsync(movimientos);

            // Act
            var result = await _negocio.ObtenerArchivoCajaInterpay(
                DateTime.Now,
                DateTime.Now,
                "caja.xlsx",
                EnumTipoMovimiento.RecargaQR, // Corrected Enum value
                null,
                null,
                null);

            // Assert
            Assert.That(result, Is.Not.Empty);
            _repoMock.Verify(r => r.ObtenerListadoMovimientosCajaInterpay(It.Is<RequestReporteCajaInterpay>(r =>
                r.TipoMovimiento == EnumTipoMovimiento.RecargaQR)), Times.Once); // Corrected Enum value
        }

        [Test]
        public async Task ObtenerSaldoCajaInterpay_RetornaResultadoCorrecto()
        {
            // Arrange
            int saldoEsperado = 1000;
            _repoMock
                .Setup(r => r.ObtenerSaldoCajaInterpay(It.IsAny<DateTime?>(), It.IsAny<DateTime?>()))
                .ReturnsAsync(saldoEsperado);

            // Act
            var resultado = await _negocio.ObtenerSaldoCajaInterpay(DateTime.Now.AddYears(-1), DateTime.Now);

            // Assert
            Assert.NotNull(resultado);
            Assert.GreaterOrEqual(saldoEsperado, resultado.Resultado);
        }

        [Test]
        public async Task ObtenerDineroMovido_MultipleStates_CalculatesPercentages()
        {
            // Arrange
            var pagos = new List<SolicitudTransferenciaPrp>
    {
        new() { StpValor = 100, StpIdEstadoMovimiento = 1, StpIdEstadoMovimientoNavigation = new() { EmpNombreEstadoMovimientoPrp = "Aprobado" } },
        new() { StpValor = 200, StpIdEstadoMovimiento = 2, StpIdEstadoMovimientoNavigation = new() { EmpNombreEstadoMovimientoPrp = "Pendiente" } }
    };
            _repoMock.Setup(r => r.ObtenerDineroMovido(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(pagos);

            // Act
            var result = await _negocio.ObtenerDineroMovido(DateTime.Now, DateTime.Now);

            // Assert
            Assert.That(result.Resultado.Count, Is.EqualTo(2));
            Assert.That(result.Resultado.Sum(x => x.Porcentaje), Is.EqualTo(100));
        }

        [Test]
        public async Task ObtenerArchivoDineroMovido_WithOmitColumns_ExcludesColumns()
        {
            // Arrange
            var pagos = new List<SolicitudTransferenciaPrp>
    {
        new() { StpValor = 100, StpIdMovimiento = 1, StpIdEstadoMovimientoNavigation = new() { EmpNombreEstadoMovimientoPrp = "Aprobado" } }
    };
            _repoMock.Setup(r => r.ObtenerDineroMovido(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(pagos);

            // Act
            var result = await _negocio.ObtenerArchivoDineroMovido(DateTime.Now, DateTime.Now, "dinero.xlsx");

            // Assert
            Assert.That(result, Is.Not.Empty);
            _utilMock.Verify(u => u.DescargarExcelCifrado(
                It.Is<DataTable>(dt => !dt.Columns.Contains("IdEstado")),
                It.IsAny<string>(),
                It.IsAny<string>()),
                Times.Once);
        }

        [Test]
        public async Task ObtenerArchivoDistribucionPagosPendientes_FormatsBankNamesCorrectly()
        {
            // Arrange
            var pagos = new List<SolicitudTransferenciaPrp>
            {
                new SolicitudTransferenciaPrp
                {
                    StpValor = 100,
                    StpBancoTransferencia = "Banco123",
                    StpFechaSolicitud = DateTime.Now
                }
            };

            _repoMock.Setup(r => r.ObtenerDistribucionPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                     .ReturnsAsync(pagos);

            _utilMock.Setup(u => u.ReemplazarNumerosPorEspacio("Banco123")).Returns("Banco");

            // Act
            var result = await _negocio.ObtenerArchivoDistribucionPagosPendientes(DateTime.Now, DateTime.Now, "test.xlsx");

            // Assert
            _utilMock.Verify(u => u.ReemplazarNumerosPorEspacio("Banco123"), Times.Once);
        }

        [Test]
        public async Task ObtenerConsolidadoDistribucionPagosPendientes_CalculatesCorrectPercentages()
        {
            // Arrange
            var pagos = new List<SolicitudTransferenciaPrp>
            {
                new() { StpValor = 100, StpBancoTransferencia = "BancoA" },
                new() { StpValor = 200, StpBancoTransferencia = "BancoB" }
            };

            _repoMock.Setup(r => r.ObtenerDistribucionPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                     .ReturnsAsync(pagos);

            // Act
            var result = await _negocio.ObtenerConsolidadoDistribucionPagosPendientes(DateTime.Now, DateTime.Now);

            // Assert
            Assert.That(result.Resultado.Sum(x => x.Porcentaje), Is.EqualTo(100));
        }

        [Test]
        public async Task ObtenerPagosPendientes_HandlesNullEntityNames()
        {
            // Arrange
            var lista = new ResultadoPaginado<ResponseReportePagosPendientesTransferencias>(
                new List<ResponseReportePagosPendientesTransferencias>
                {
                    new() { Valor = 100, Entidad = null }
                },
                numeroPagina: 1,
                tamanioPagina: 10,
                elementos: 1
            );

            _repoMock.Setup(r => r.ObtenerPagosPendientes(It.IsAny<RequestReportePagosPendientesTransferencias>()))
                     .ReturnsAsync(lista);

            // Act
            var result = await _negocio.ObtenerPagosPendientes(new RequestReportePagosPendientesTransferencias());

            // Assert
            Assert.That(result.Resultado.ListaResultado[0].Entidad, Is.EqualTo(string.Empty));
        }

        [Test]
        public async Task ObtenerArchivoPagosPendientes_WithNullEntity_ReturnsAllRecords()
        {
            // Arrange
            var lista = new List<ResponseReportePagosPendientesTransferencias>
            {
                new() { Valor = 100, Entidad = "BancoA" },
                new() { Valor = 200, Entidad = "BancoB" }
            };

            _repoMock.Setup(r => r.ObtenerListaPagosPendientes(It.IsAny<RequestReportePagosPendientesTransferencias>()))
                     .ReturnsAsync(lista);

            // Act
            var result = await _negocio.ObtenerArchivoPagosPendientes(
                DateTime.Now,
                DateTime.Now,
                null, // Entidad nula
                "test.xlsx");

            // Assert
            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void ConvertirTabla_WithOmittedColumns_ExcludesSpecifiedColumns()
        {
            // Arrange
            var data = new List<ResponseDineroMovido>
            {
                new() { Valor = 100, IdEstado = 1 }
            };

            // Act
            var dt = Negocio.ConvertirTabla(data, new List<string> { "IdEstado" });

            // Assert
            Assert.That(dt.Columns.Contains("IdEstado"), Is.False);
            Assert.That(dt.Columns.Contains("Valor"), Is.True);
        }

        [Test]
        public async Task ObtenerPagosRealizados_WithSingleBank_DoesNotIncludeOthers()
        {
            // Arrange
            var pagos = new List<SolicitudTransferenciaPrp>
            {
                new() { StpValor = 100, StpBancoTransferencia = "Banco1" }
            };

            _repoMock.Setup(r => r.ObtenerPagosRealizados(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                     .ReturnsAsync(pagos);

            // Act
            var result = await _negocio.ObtenerPagosRealizados(DateTime.Now, DateTime.Now);

            // Assert
            Assert.That(result.Resultado.Count, Is.EqualTo(1));
            Assert.That(result.Resultado.Any(x => x.Banco == "Otros"), Is.False);
        }

        [Test]
        public async Task ObtenerArchivoPagosRealizados_FormatsBankNamesCorrectly()
        {
            // Arrange
            var pagos = new List<SolicitudTransferenciaPrp>
            {
                new() { StpValor = 100, StpBancoTransferencia = "Banco123", StpFechaPago = DateTime.Now }
            };

            _repoMock.Setup(r => r.ObtenerPagosRealizados(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                     .ReturnsAsync(pagos);

            _utilMock.Setup(u => u.ReemplazarNumerosPorEspacio("Banco123")).Returns("Banco");

            // Act
            var result = await _negocio.ObtenerArchivoPagosRealizados(DateTime.Now, DateTime.Now, "test.xlsx");

            // Assert
            _utilMock.Verify(u => u.ReemplazarNumerosPorEspacio("Banco123"), Times.Once);
        }

        [Test]
        public async Task ObtenerTiemposPagos_WithNullPaymentDates_ExcludesFromCalculation()
        {
            // Arrange
            var pagos = new List<SolicitudTransferenciaPrp>
            {
                new() { StpFechaSolicitud = DateTime.Now.AddDays(-2), StpFechaPago = null },
                new() { StpFechaSolicitud = DateTime.Now.AddDays(-1), StpFechaPago = DateTime.Now }
            };

            _repoMock.Setup(r => r.ObtenerPagosRealizadosporFechaSolicitud(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                     .ReturnsAsync(pagos);

            // Act
            var result = await _negocio.ObtenerTiemposPagos(DateTime.Now.AddDays(-3), DateTime.Now);

            // Assert
            Assert.That(result.Resultado, Is.EqualTo(1)); // Solo debe considerar el pago con fecha válida
        }

        [Test]
        public async Task ObtenerArchivoCajaInterpay_WithNullParameters_ReturnsAllRecords()
        {
            // Arrange
            var movimientos = new List<ResponseReporteMovimientoCajaInterpay>
            {
                new() { TipoMovimiento = "RecargaQR", Valor = 100 },
                new() { TipoMovimiento = "Retiro", Valor = 50 }
            };

            _repoMock.Setup(r => r.ObtenerListadoMovimientosCajaInterpay(It.IsAny<RequestReporteCajaInterpay>()))
                     .ReturnsAsync(movimientos);

            // Act
            var result = await _negocio.ObtenerArchivoCajaInterpay(
                DateTime.Now,
                DateTime.Now,
                "caja.xlsx",
                null, // TipoMovimiento nulo
                null, // Naturaleza nula
                null, // Tipo Documento nulo
                null); // Numero Documento nulo

            // Assert
            Assert.That(result, Is.Not.Empty);
            _repoMock.Verify(r => r.ObtenerListadoMovimientosCajaInterpay(It.Is<RequestReporteCajaInterpay>(r =>
                r.TipoMovimiento == default && r.Naturaleza == default)), Times.Once);
        }

        [Test]
        public async Task ObtenerDineroMovido_WithZeroTotal_HandlesDivisionByZero()
        {
            // Arrange
            var pagos = new List<SolicitudTransferenciaPrp>();

            _repoMock.Setup(r => r.ObtenerDineroMovido(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                     .ReturnsAsync(pagos);

            // Act
            var result = await _negocio.ObtenerDineroMovido(DateTime.Now, DateTime.Now);

            // Assert
            Assert.That(result.Resultado, Is.Empty);
            // Cuando ListaPagos está vacía, la implementación no asigna Mensaje
        }

        [Test]
        public async Task GuardarHistorialDescarga_SetsCorrectProperties()
        {
            // Arrange  
            var fechaTest = DateTime.Now;
            _utilMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaTest);

            var pagos = new List<SolicitudTransferenciaPrp>
            {
                new SolicitudTransferenciaPrp
                {
                    StpValor = 100,
                    StpBancoTransferencia = "Banco1",
                    StpFechaPago = DateTime.Now,
                    StpIdMovimiento = 1,
                    StpIdEstadoMovimientoNavigation = new EstadoMovimientoPrp { EmpNombreEstadoMovimientoPrp = "Aprobado" },
                    StpFechaSolicitud = DateTime.Now.AddDays(-1)
                }
            };
            _repoMock.Setup(r => r.ObtenerDistribucionPagosPendientes(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(pagos);

            var historialDescarga = new HistorialDescargaPrp
            {
                HdpTipoArchivo = EnumTipoArchivo.ReporteDistribucionPagosPendientes.ToString(),
                HdpNombreArchivo = "test.xlsx",
                HdpUsuarioDescarga = "usuario",
                HdpFechaCreacion = fechaTest
            };

            // Act  
            await _negocio.ObtenerArchivoDistribucionPagosPendientes(DateTime.Now, DateTime.Now, "test.xlsx");

            // Assert  
            _repoMock.Verify(r => r.GuardarHistorialDescarga(It.Is<HistorialDescargaPrp>(h =>
                h.HdpTipoArchivo == historialDescarga.HdpTipoArchivo &&
                h.HdpNombreArchivo == historialDescarga.HdpNombreArchivo &&
                h.HdpUsuarioDescarga == historialDescarga.HdpUsuarioDescarga &&
                h.HdpFechaCreacion == historialDescarga.HdpFechaCreacion)), Times.Once);
        }

        [Test]
        public async Task BuscarClientes_ConFiltroVacio_RetornaBadRequest()
        {
            // Arrange
            string filtro = null;

            // Act
            var result = await _negocio.BuscarClientes(filtro);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Error, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo(400));
            Assert.That(result.Mensaje, Is.EqualTo("Debe especificar el nombre o número de documento del cliente a buscar."));
            _repoMock.Verify(r => r.BuscarClientesAsync(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task BuscarClientes_NoEncuentraClientes_RetornaNotFound()
        {
            // Arrange
            string filtro = "NoExistente";
            _repoMock.Setup(r => r.BuscarClientesAsync(filtro)).ReturnsAsync(new List<ClientePrp>());

            // Act
            var result = await _negocio.BuscarClientes(filtro);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Error, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo(404));
            Assert.That(result.Mensaje, Is.EqualTo("Clientes no encontrados."));
            Assert.That(result.Resultado, Is.Empty);
        }

        [Test]
        public async Task BuscarClientes_EncuentraClientes_RetornaOKConDatos()
        {
            // Arrange
            string filtro = "Juan";
            var clientesMock = new List<ClientePrp>
            {
                new ClientePrp { CppPrimerNombre = "Juan", CppPrimerApellido = "Perez", CppNumeroDocumento = "123" },
                new ClientePrp { CppPrimerNombre = "Juanita", CppPrimerApellido = "Gomez", CppNumeroDocumento = "456" },
            };
            _repoMock.Setup(r => r.BuscarClientesAsync(filtro)).ReturnsAsync(clientesMock);

            // Act
            var result = await _negocio.BuscarClientes(filtro);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Error, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo(200));
            Assert.That(result.Mensaje, Is.EqualTo("Búsqueda exitosa."));
            Assert.That(result.Resultado, Is.Not.Null);
            Assert.That(result.Resultado.Count, Is.EqualTo(2));
            Assert.That(result.Resultado.First().NombreCliente, Is.EqualTo("Juan  Perez"));
        }

        [Test]
        public async Task ObtenerResumenMovimientos_ConMovimientos_RetornaRespuestaExitosaConDatos()
        {
            // Arrange
            var movimientosMock = new List<ResumenMovimientosCliente>
            {
                new ResumenMovimientosCliente { Anio = 2024, NombreCompleto = "Cliente de Prueba" }
            };
            var resultadoPaginadoMock = new ResultadoPaginado<ResumenMovimientosCliente>(movimientosMock, 1, 1, 10);
            var request = new RequestReporteMovimientosCliente();

            _repoMock.Setup(r => r.ObtenertenerResumenMovimientosAsync(request))
                            .ReturnsAsync(resultadoPaginadoMock);

            // Act
            var result = await _negocio.ObtenerResumenMovimientos(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(result.Mensaje, Is.EqualTo("Se encontraron movimientos."));
            Assert.That(result.Resultado, Is.Not.Null);
            Assert.That(result.Resultado.ListaResultado, Is.Not.Empty);
        }

        [Test]
        public async Task ObtenerResumenMovimientos_SinMovimientos_RetornaRespuestaNotFound()
        {
            // Arrange
            var resultadoPaginadoVacio = new ResultadoPaginado<ResumenMovimientosCliente>(new List<ResumenMovimientosCliente>(), 0, 1, 10);
            var request = new RequestReporteMovimientosCliente();

            _repoMock.Setup(r => r.ObtenertenerResumenMovimientosAsync(request))
                            .ReturnsAsync(resultadoPaginadoVacio);

            // Act
            var result = await _negocio.ObtenerResumenMovimientos(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
            Assert.That(result.Mensaje, Is.EqualTo("Datos no encontrados."));
            Assert.That(result.Resultado, Is.Null);
        }

        [Test]
        public async Task ObtenerArchivoMovimientosCliente_SinMovimientos_RetornaArrayVacio()
        {
            // Arrange
            var request = new RequestReporteMovimientosCliente { Cedula = "123", Anio = 2024 };
            _repoMock.Setup(r => r.ObtenertenerArchivoMovimientos(request.Cedula, request.Anio))
                            .ReturnsAsync(new List<ResumenMovimientosCliente>());

            // Act
            var result = await _negocio.ObtenerArchivoMovimientosCliente(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Empty);
            _utilMock.Verify(u => u.DescargarExcelCifrado(It.IsAny<DataTable>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task ObtenerArchivoMovimientosCliente_ConMovimientos_RetornaArrayDeBytes()
        {
            // Arrange
            var request = new RequestReporteMovimientosCliente { Cedula = "123", Anio = 2024 };
            var movimientosMock = new List<ResumenMovimientosCliente>
            {
                new ResumenMovimientosCliente { Anio = 2024, NombreCompleto = "Cliente A" },
            };
            var bytesMock = new byte[] { 1, 2, 3 };

            _repoMock.Setup(r => r.ObtenertenerArchivoMovimientos(request.Cedula, request.Anio))
                            .ReturnsAsync(movimientosMock);

            _utilMock.Setup(u => u.ObtenerUsuario()).Returns("usuario_test");

            _utilMock.Setup(u => u.DescargarExcelCifrado(
                It.IsAny<DataTable>(),
                It.IsAny<string>(),
                It.IsAny<string>()
            )).Returns(bytesMock);

            // Act
            var result = await _negocio.ObtenerArchivoMovimientosCliente(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.EqualTo(bytesMock));
            _utilMock.Verify(u => u.DescargarExcelCifrado(
                It.IsAny<DataTable>(),
                "usuario_test*",
                "MovimientousuarioInterPay_2024"
            ), Times.Once);
        }
    }
}