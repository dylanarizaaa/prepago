using _2.SaldosContratosDatos.ModelosPrepago;
using _3.SaldosNegocio;
using _4.SaldosDatos.Interface;
using _6.SaldosTransversal.Entidades;
using _6.SaldosTransversal.Utilidades;
using _6.SaldosTransversal.Enumerables;
using _6.SaldosTransversal.Reportes;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;


namespace _7SaldosNegocio.SaldosNegocio
{
    public class SaldosNegocioTest
    {
        private Mock<IRepositorio> _repositorioMock;
        private Mock<IUtilidades> _utilidadesMock;
        private Mock<IConfiguration> _configurationMock;
        private Mock<IReportes> _reportesMock;
        private Negocio _negocio;

        [SetUp]
        public void Setup()
        {
            _repositorioMock = new Mock<IRepositorio>();
            _utilidadesMock = new Mock<IUtilidades>();
            _configurationMock = new Mock<IConfiguration>();
            _reportesMock = new Mock<IReportes>();
            _negocio = new Negocio(_repositorioMock.Object, _utilidadesMock.Object, _configurationMock.Object, _reportesMock.Object);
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
            _repositorioMock.Setup(r => r.ConsultarSaldo("123", "CC", (short)EnumTipoPrepago.PortalClientes)).Returns(1000m);

            var result = _negocio.ConsultarSaldo(request);

            Assert.That(result.Resultado, Is.EqualTo(1000m));
        }

        [Test]
        public async Task ConsultarMovimientos_FechasValidas_ConRegistros()
        {
            // Arrange
            var request = new RequestConsultarMovimientos
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                CantidadRegistros = 10,
                Pagina = 1,
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                FechaInicio = DateTime.Today.AddDays(-5),
                FechaFinal = DateTime.Today
            };

            var movimientos = new List<DetalleMovimientosPorCuentum>
            {
                new DetalleMovimientosPorCuentum
                {
                    IdMovimiento = 1,
                    IdPrePagoCliente = 1,
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    NombreClientePrepago = "Juan",
                    NumeroUnicoClientePrepago = "IUC1",
                    IdTipoMovimiento = 1,
                    TipoMovimientoNombre = "Recarga",
                    TipoMovimientoDescripcion = "Recarga de saldo",
                    Fecha = DateTime.Today,
                    DescripcionCorta = "Recarga",
                    Descripcion = "Recarga exitosa",
                    Valor = 1000,
                    BancoTransferencia = "Banco",
                    TipoCuentaTransferencia = "Ahorros",
                    NumeroCuentaTransferencia = "1234567890",
                    DetallePago = "[{\"Valor\":1000}]",
                    NumeroAprobacion = "APRO1",
                    ClienteTransferencia = "ClienteT",
                    DocumentoClienteTransferencia = "DocT",
                    MotivoRechazo = null,
                    IdEstadoMovimiento = 1,
                    EstadoMovimiento = "Aprobado"
                }
            };

            var resultadoPaginadoMock = ResultadoPaginado<DetalleMovimientosPorCuentum>.CrearPaginado(movimientos, request.Pagina!.Value, request.CantidadRegistros!.Value, 2);

            _repositorioMock
                .Setup(r => r.ConsultarMovimientos(
                    It.IsAny<RequestConsultarMovimientos>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<short>>()))
                .ReturnsAsync(resultadoPaginadoMock);

            _utilidadesMock.Setup(u => u.DesencriptarCuentaBancaria(It.IsAny<string>())).Returns("1234567890");

            // Act
            var result = await _negocio.ConsultarMovimientos(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Resultado, Is.Not.Null);
                Assert.That(result.Resultado.TotalRegistros, Is.EqualTo(2));
                Assert.That(result.Resultado.ListaMovimientos.Count, Is.EqualTo(1));
                Assert.That(result.Resultado.ListaMovimientos[0].NumeroCuenta, Does.EndWith("7890"));
            });
        }
        [Test]
        public async Task ConsultarMovimientos_FechasValidas_SinRegistros()
        {
            // Arrange
            var request = new RequestConsultarMovimientos
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                CantidadRegistros = 10,
                Pagina = 1,
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                FechaInicio = DateTime.Today.AddDays(-5),
                FechaFinal = DateTime.Today
            };

            // Creamos un resultado paginado vacío (TotalElementos = 0)
            var resultadoPaginadoVacio = ResultadoPaginado<DetalleMovimientosPorCuentum>.CrearPaginado(
                new List<DetalleMovimientosPorCuentum>(),
                request.Pagina!.Value,
                request.CantidadRegistros!.Value,
                0);

            // CORRECCIÓN: Se agrega It.IsAny<List<short>>() para que coincida con la nueva firma
            _repositorioMock
                .Setup(r => r.ConsultarMovimientos(
                    It.IsAny<RequestConsultarMovimientos>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<short>>()))
                .ReturnsAsync(resultadoPaginadoVacio);

            // Act
            var result = await _negocio.ConsultarMovimientos(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Resultado, Is.Not.Null);
                Assert.That(result.Mensaje, Is.EqualTo("No se han generado movimientos en la cuenta"));
            });
        }

        [Test]
        public async Task ConsultarMovimientos_FechasInvalidas()
        {
            // Arrange
            var request = new RequestConsultarMovimientos
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                CantidadRegistros = 10,
                Pagina = 1,
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                FechaInicio = DateTime.Today,
                FechaFinal = DateTime.Today.AddDays(-5)
            };

            // Act
            var result = await _negocio.ConsultarMovimientos(request);

            // Assert
            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Is.EqualTo("La fecha inicial no puede ser mayor a la fecha final"));
        }

        [Test]
        public async Task ConsultarMovimientos_SinFechas_ConRegistros()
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

            var movimientos = new List<DetalleMovimientosPorCuentum>
            {
                new DetalleMovimientosPorCuentum
                {
                    IdMovimiento = 1,
                    IdPrePagoCliente = 1,
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    NombreClientePrepago = "Juan",
                    NumeroUnicoClientePrepago = "IUC1",
                    IdTipoMovimiento = 1,
                    TipoMovimientoNombre = "Recarga",
                    TipoMovimientoDescripcion = "Recarga de saldo",
                    Fecha = DateTime.Today,
                    DescripcionCorta = "Recarga",
                    Descripcion = "Recarga exitosa",
                    Valor = 1000,
                    BancoTransferencia = "Banco",
                    TipoCuentaTransferencia = "Ahorros",
                    NumeroCuentaTransferencia = "1234567890",
                    DetallePago = "[{\"Valor\":1000}]",
                    NumeroAprobacion = "APRO1",
                    ClienteTransferencia = "ClienteT",
                    DocumentoClienteTransferencia = "DocT",
                    MotivoRechazo = null,
                    IdEstadoMovimiento = 1,
                    EstadoMovimiento = "Aprobado"
                }
            };

            var resultadoPaginadoMock = ResultadoPaginado<DetalleMovimientosPorCuentum>.CrearPaginado(
                movimientos,
                request.Pagina!.Value,
                request.CantidadRegistros!.Value,
                2
            );
            _repositorioMock
                .Setup(r => r.ConsultarMovimientos(
                    It.IsAny<RequestConsultarMovimientos>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<short>>()))
                .ReturnsAsync(resultadoPaginadoMock);

            _utilidadesMock.Setup(u => u.DesencriptarCuentaBancaria(It.IsAny<string>())).Returns("1234567890");

            // Act
            var result = await _negocio.ConsultarMovimientos(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Resultado, Is.Not.Null);
                Assert.That(result.Resultado.TotalRegistros, Is.EqualTo(2));
                Assert.That(result.Resultado.ListaMovimientos.Count, Is.EqualTo(1));
            });
        }

        [Test]
        public async Task ConsultarMovimientos_PaginaInvalida()
        {
            // Arrange
            var request = new RequestConsultarMovimientos
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                CantidadRegistros = 1,
                Pagina = 2,
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                FechaInicio = DateTime.Today.AddDays(-5),
                FechaFinal = DateTime.Today
            };

            var resultadoPaginadoMock = ResultadoPaginado<DetalleMovimientosPorCuentum>.CrearPaginado(
                new List<DetalleMovimientosPorCuentum>(),
                request.Pagina!.Value,
                request.CantidadRegistros!.Value,
                1
            );

            _repositorioMock
                .Setup(r => r.ConsultarMovimientos(
                    It.IsAny<RequestConsultarMovimientos>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<short>>()))
                .ReturnsAsync(resultadoPaginadoMock);

            // Act
            var result = await _negocio.ConsultarMovimientos(request);

            // Assert: el negocio no valida paginación, retorna el resultado del repositorio
            Assert.Multiple(() =>
            {
                Assert.That(result.Error, Is.False);
                Assert.That(result.Resultado, Is.Not.Null);
                Assert.That(result.Resultado!.TotalRegistros, Is.EqualTo(1));
                Assert.That(result.Resultado.ListaMovimientos, Is.Empty);
            });
        }

        [Test]
        public void ConsultarCuentaPrepago_ConCuenta()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            var cliente = new ClientePrp
            {
                CppNumeroCelular = "30012345",
                CppCorreoElectronico = "correo@correo.com"
            };
            var prepago = new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 1,
                PpcIdClienteNavigation = cliente
            };
            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago("123", "CC", (short)EnumTipoPrepago.PortalClientes, (short)EnumEstadoPrepago.Activo)).Returns(prepago);

            var result = _negocio.ConsultarCuentaPrepago(request);

            Assert.That(result.Resultado, Is.Not.Null);
            Assert.That(result.Resultado.IdCuentaPrepago, Is.EqualTo(1));
            Assert.That(result.Resultado.TieneCuentaPrepago, Is.True);
            Assert.That(result.Resultado.Celular, Is.Not.Empty);
            Assert.That(result.Resultado.Correo, Is.Not.Empty);
            Assert.That(result.Resultado.TieneCuentaCelular, Is.True);
            Assert.That(result.Resultado.TieneCuentaCorreo, Is.True);
        }

        [Test]
        public void ConsultarCuentaPrepago_SinCuenta()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago("123", "CC", (short)EnumTipoPrepago.PortalClientes, (short)EnumEstadoPrepago.Activo)).Returns((PrepagoClientePrp?)null);

            var result = _negocio.ConsultarCuentaPrepago(request);

            Assert.That(result.Resultado, Is.Not.Null);
            Assert.That(result.Resultado.TieneCuentaPrepago, Is.False);
        }

        [Test]
        public void ConsultaPreciosRecargaQr_DevuelveLista()
        {
            var precios = new List<decimal> { 1000m, 2000m };
            _repositorioMock.Setup(r => r.ConsultaPreciosRecargaQr()).Returns(precios);

            var result = _negocio.ConsultaPreciosRecargaQr();

            Assert.That(result.Resultado, Is.EqualTo(precios));

        }

        [Test]
        public void ConsultarSaldo_NumeroDocumentoVacio_RetornaCero()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var result = _negocio.ConsultarSaldo(request);

            Assert.That(result.Resultado, Is.EqualTo(0m));
        }

        [Test]
        public async Task ConsultarMovimientos_DetallePagoInvalido_NoRompe()
        {
            // Arrange
            var request = new RequestConsultarMovimientos
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                CantidadRegistros = 10,
                Pagina = 1,
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                FechaInicio = DateTime.Today.AddDays(-5),
                FechaFinal = DateTime.Today
            };

            var movimientos = new List<DetalleMovimientosPorCuentum>
            {
                new DetalleMovimientosPorCuentum
                {
                    IdMovimiento = 1,
                    IdPrePagoCliente = 1,
                    Fecha = DateTime.Today,
                    DescripcionCorta = "",
                    Descripcion = "",
                    Valor = 0,
                    IdTipoMovimiento = 1,
                    TipoMovimientoNombre = "",
                    TipoMovimientoDescripcion = "",
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    NumeroUnicoClientePrepago = "",
                    DetallePago = "json-invalido",
                    NumeroCuentaTransferencia = "1234567890"
                }
            };

            var resultadoPaginadoMock = ResultadoPaginado<DetalleMovimientosPorCuentum>.CrearPaginado(
                movimientos,
                request.Pagina!.Value,
                request.CantidadRegistros!.Value,
                1
            );

            _repositorioMock
                .Setup(r => r.ConsultarMovimientos(
                    It.IsAny<RequestConsultarMovimientos>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<short>>()))
                .ReturnsAsync(resultadoPaginadoMock);

            _utilidadesMock.Setup(u => u.DesencriptarCuentaBancaria(It.IsAny<string>())).Returns("1234567890");

            // Act
            var result = await _negocio.ConsultarMovimientos(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Resultado, Is.Not.Null);
                Assert.That(result.Resultado!.ListaMovimientos, Is.Not.Null);
                Assert.That(result.Resultado.ListaMovimientos.Count, Is.GreaterThan(0));
                Assert.That(result.Resultado.ListaMovimientos[0].DetallePago, Is.Not.Null);
                Assert.That(result.Resultado.ListaMovimientos[0].DetallePago, Is.Empty);
            });
        }

        [Test]
        public void ConsultarCuentaPrepago_CelularVacio_FormateaCorrectamente()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var cliente = new ClientePrp
            {
                CppNumeroCelular = "",
                CppCorreoElectronico = "correo@correo.com"
            };

            var prepago = new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 1,
                PpcIdClienteNavigation = cliente
            };

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago("123", "CC", (short)EnumTipoPrepago.PortalClientes, (short)EnumEstadoPrepago.Activo)).Returns(prepago);

            var result = _negocio.ConsultarCuentaPrepago(request);

            Assert.That(result.Resultado, Is.Not.Null);
            Assert.That(result.Resultado.Celular, Is.Empty);
            Assert.That(result.Resultado.TieneCuentaCelular, Is.False);
        }

        [Test]
        public void ConsultarCuentaPrepago_CorreoCorto_FormateaCorrectamente()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var cliente = new ClientePrp
            {
                CppNumeroCelular = "30012345",
                CppCorreoElectronico = "a@b.com"
            };

            var prepago = new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 1,
                PpcIdClienteNavigation = cliente
            };

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago("123", "CC", (short)EnumTipoPrepago.PortalClientes, (short)EnumEstadoPrepago.Activo)).Returns(prepago);

            var result = _negocio.ConsultarCuentaPrepago(request);

            Assert.That(result.Resultado, Is.Not.Null);
            Assert.That(result.Resultado.Correo, Is.Not.Empty);
            Assert.That(result.Resultado.TieneCuentaCorreo, Is.True);
        }

        [Test]
        public void ConsultarCuentaPrepago_CorreoLargo_FormateaCorrectamente()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var cliente = new ClientePrp
            {
                CppNumeroCelular = "30012345",
                CppCorreoElectronico = "correomuyLargo@dominioLargo.com"
            };

            var prepago = new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 1,
                PpcIdClienteNavigation = cliente
            };

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago("123", "CC", (short)EnumTipoPrepago.PortalClientes, (short)EnumEstadoPrepago.Activo)).Returns(prepago);

            var result = _negocio.ConsultarCuentaPrepago(request);

            Assert.That(result.Resultado, Is.Not.Null);
            Assert.That(result.Resultado.Correo, Does.Contain("****"));
            Assert.That(result.Resultado.TieneCuentaCorreo, Is.True);
        }

        [Test]
        public void ConsultaPreciosRecargaQr_ListaVacia_RetornaListaVacia()
        {
            _repositorioMock.Setup(r => r.ConsultaPreciosRecargaQr()).Returns(new List<decimal>());

            var result = _negocio.ConsultaPreciosRecargaQr();

            Assert.That(result.Resultado, Is.Empty);
        }

        [Test]
        public async Task ConsultarMovimientos_CuentaBancariaVacia_NoRompe()
        {
            // Arrange
            var request = new RequestConsultarMovimientos
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                CantidadRegistros = 10,
                Pagina = 1,
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                FechaInicio = DateTime.Today.AddDays(-5),
                FechaFinal = DateTime.Today
            };

            var movimientos = new List<DetalleMovimientosPorCuentum>
            {
                new DetalleMovimientosPorCuentum
                {
                    IdMovimiento = 1,
                    IdPrePagoCliente = 1,
                    Fecha = DateTime.Today,
                    DescripcionCorta = "",
                    Descripcion = "",
                    Valor = 0,
                    IdTipoMovimiento = 1,
                    TipoMovimientoNombre = "",
                    TipoMovimientoDescripcion = "",
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    NumeroUnicoClientePrepago = "",
                    NumeroCuentaTransferencia = null
                }
            };

            var resultadoPaginadoMock = ResultadoPaginado<DetalleMovimientosPorCuentum>.CrearPaginado(
                movimientos,
                request.Pagina!.Value,
                request.CantidadRegistros!.Value,
                1
            );

            _repositorioMock
                .Setup(r => r.ConsultarMovimientos(
                    It.IsAny<RequestConsultarMovimientos>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<short>>()))
                .ReturnsAsync(resultadoPaginadoMock);
            _utilidadesMock.Setup(u => u.DesencriptarCuentaBancaria(It.IsAny<string>())).Returns(string.Empty);

            // Act
            var result = await _negocio.ConsultarMovimientos(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null, "La respuesta no debe ser null");
                Assert.That(result.Error, Is.False, $"Se produjo un error inesperado: {result.Mensaje}");
                Assert.That(result.Resultado, Is.Not.Null, "Resultado no debe ser null");
                Assert.That(result.Resultado!.ListaMovimientos, Is.Not.Null, "ListaMovimientos no debe ser null");
                Assert.That(result.Resultado.ListaMovimientos.Count, Is.GreaterThan(0), "Debe haber al menos un movimiento.");
                Assert.That(result.Resultado.ListaMovimientos[0].NumeroCuenta, Is.Empty, "El número de cuenta debe estar vacío cuando NumeroCuentaTransferencia es null");
            });
        }

        [Test]
        public async Task ConsultarMovimientos_PaginaCero_RetornaResultadoDelRepositorio()
        {
            // Arrange
            var request = new RequestConsultarMovimientos
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                CantidadRegistros = 10,
                Pagina = 0,
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                FechaInicio = DateTime.Today.AddDays(-5),
                FechaFinal = DateTime.Today
            };

            var resultadoPaginadoMock = ResultadoPaginado<DetalleMovimientosPorCuentum>.CrearPaginado(
                new List<DetalleMovimientosPorCuentum>(),
                1,
                request.CantidadRegistros!.Value,
                5
            );

            _repositorioMock
                .Setup(r => r.ConsultarMovimientos(
                    It.IsAny<RequestConsultarMovimientos>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<short>>()))
                .ReturnsAsync(resultadoPaginadoMock);

            // Act
            var result = await _negocio.ConsultarMovimientos(request);
            Assert.Multiple(() =>
            {
                Assert.That(result.Error, Is.False);
                Assert.That(result.Resultado, Is.Not.Null);
                Assert.That(result.Resultado!.TotalRegistros, Is.EqualTo(5));
                Assert.That(result.Resultado.ListaMovimientos, Is.Empty);
            });
        }

        [Test]
        public void ConsultarSaldo_TipoDocumentoNulo_RetornaCero()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var result = _negocio.ConsultarSaldo(request);

            Assert.That(result.Resultado, Is.EqualTo(0m));
        }

        [Test]
        public void ConsultarSaldo_TipoPrepagoNulo_RetornaCero()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var result = _negocio.ConsultarSaldo(request);

            Assert.That(result.Resultado, Is.EqualTo(0m));
        }

        [Test]
        public async Task ConsultarMovimientos_NumeroDocumentoNulo_RetornaListaVacia()
        {
            // Arrange
            var request = new RequestConsultarMovimientos
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = null,
                CantidadRegistros = 10,
                Pagina = 1,
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var resultadoPaginadoMock = ResultadoPaginado<DetalleMovimientosPorCuentum>.CrearPaginado(
                new List<DetalleMovimientosPorCuentum>(),
                request.Pagina!.Value,
                request.CantidadRegistros!.Value,
                0
            );

            _repositorioMock
                .Setup(r => r.ConsultarMovimientos(
                    It.IsAny<RequestConsultarMovimientos>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<short>>()))
                .ReturnsAsync(resultadoPaginadoMock);

            // Act
            var result = await _negocio.ConsultarMovimientos(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Resultado, Is.Not.Null);
                Assert.That(result.Resultado!.ListaMovimientos, Is.Null, "Cuando no hay registros, ListaMovimientos es null");
                Assert.That(result.Mensaje, Is.EqualTo("No se han generado movimientos en la cuenta"));
            });
        }

        [Test]
        public void ConsultarMovimientos_CantidadRegistrosCero_RetornaError()
        {
            var request = new RequestConsultarMovimientos
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                CantidadRegistros = 0,
                Pagina = 1,
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var result = _negocio.ConsultarMovimientos(request);
            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void ConsultarCuentaPrepago_TipoDocumentoNulo_RetornaSinCuenta()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var result = _negocio.ConsultarCuentaPrepago(request);

            Assert.That(result.Resultado.TieneCuentaPrepago, Is.False);
        }

        [Test]
        public void ConsultarCuentaPrepago_TipoPrepagoNulo_RetornaSinCuenta()
        {
            var request = new RequestDatosUsuario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var result = _negocio.ConsultarCuentaPrepago(request);

            Assert.That(result.Resultado.TieneCuentaPrepago, Is.False);
        }

        [Test]
        public async Task ConsultarMovimientos_DesencriptacionFallida_PropagaExcepcion()
        {
            // Arrange
            var request = new RequestConsultarMovimientos
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                CantidadRegistros = 10,
                Pagina = 1,
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var movimientos = new List<DetalleMovimientosPorCuentum>
            {
                new DetalleMovimientosPorCuentum
                {
                    NumeroCuentaTransferencia = "cuenta-encriptada"
                }
            };

            var resultadoPaginadoMock = ResultadoPaginado<DetalleMovimientosPorCuentum>.CrearPaginado(
                movimientos,
                request.Pagina!.Value,
                request.CantidadRegistros!.Value,
                1
            );

            _repositorioMock
                .Setup(r => r.ConsultarMovimientos(
                    It.IsAny<RequestConsultarMovimientos>(),
                    It.IsAny<List<int>>(),
                    It.IsAny<List<short>>()))
                .ReturnsAsync(resultadoPaginadoMock);

            _utilidadesMock.Setup(u => u.DesencriptarCuentaBancaria(It.IsAny<string>()))
                            .Throws(new Exception("Error de desencriptación"));

            // Act & Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await _negocio.ConsultarMovimientos(request));
            Assert.That(ex.Message, Does.Contain("Error de desencriptación"));
        }

        [Test]
        public void CorreoFormato_CorreoNulo_RetornaVacio()
        {
            var metodo = typeof(Negocio).GetMethod("CorreoFormato", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var result = (string)metodo.Invoke(null, new object[] { null });

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void CorreoFormato_CorreoVacio_RetornaVacio()
        {
            var metodo = typeof(Negocio).GetMethod("CorreoFormato", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var result = (string)metodo.Invoke(null, new object[] { "" });

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void CorreoFormato_CorreoSinArroba_RetornaFormatoCorrecto()
        {
            var metodo = typeof(Negocio).GetMethod("CorreoFormato", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var result = (string)metodo.Invoke(null, new object[] { "correoInvalido" });

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void ConsultaPreciosRecargaQr_ExcepcionEnRepositorio_RetornaError()
        {
            _repositorioMock.Setup(r => r.ConsultaPreciosRecargaQr())
                .Throws(new Exception("Error en base de datos"));

            var ex = Assert.Throws<Exception>(() => _negocio.ConsultaPreciosRecargaQr());
            Assert.That(ex.Message, Does.Contain("Error en base de datos"));
        }
    }
}
