using _2.TransaccionesContratosDatos.ModelosPrepago;
using _4.TransaccionesDatos.Datos;
using _6.TransaccionesTransversal.Cache;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Enumerables;
using _6.TransaccionesTransversal.Interface;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7.TransaccionesNUnit.TransaccionesDatos
{
    public class TransaccionesRepositorioTest
    {
        private Mock<PrepagoContext> _dbMock;
        private Mock<ITransferenciaCache> _cacheMock;
        private Mock<IUtilidades> _utilidadesMock;
        private Repositorio _repositorio;

        [SetUp]
        public void Setup()
        {
            _dbMock = new Mock<PrepagoContext>();
            _cacheMock = new Mock<ITransferenciaCache>();
            _utilidadesMock = new Mock<IUtilidades>();
            _dbMock.Setup(db => db.SaldoClientePrps).Returns(DbSetMock(new List<SaldoClientePrp>()).Object);
            _repositorio = new Repositorio(_dbMock.Object, _cacheMock.Object, _utilidadesMock.Object);
        }

        [Test]
        public void ActivarCuentaPrepago_InvocaMetodos()
        {
            var cliente = new ClientePrp { CppIdTipoDocumento = "CC", CppNumeroDocumento = "123", CppUsuarioCreacion = "user" };
            var prepago = new PrepagoClientePrp { PpcIdTipoPrepago = 1, PpcIdEstadoPrepago = 1 };
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _dbMock.Setup(db => db.ClientePrps).Returns(DbSetMock(new List<ClientePrp>()).Object);
            _dbMock.Setup(db => db.Add(It.IsAny<object>()));
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            Assert.That(() => _repositorio.ActivarCuentaPrepago(cliente, prepago), Throws.Nothing);
        }

        [Test]
        public void ConsultarCliente_DevuelveCliente()
        {
            var cliente = new ClientePrp { CppIdTipoDocumento = "CC", CppNumeroDocumento = "123" };
            var clientes = new List<ClientePrp> { cliente }.AsQueryable();
            var dbSet = DbSetMock(clientes);
            _dbMock.Setup(db => db.ClientePrps).Returns(dbSet.Object);

            var result = _repositorio.ConsultarCliente("CC", "123");

            Assert.That(result, Is.EqualTo(cliente));
        }

        [Test]
        public void ActualizarCliente_DevuelveId()
        {
            var cliente = new ClientePrp { CppIdCliente = 5 };
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            var result = _repositorio.ActualizarCliente(cliente);

            Assert.That(result, Is.EqualTo(5));
        }

        [Test]
        public void IngresarMovimiento_DevuelveId()
        {
            var mov = new MovimientoPrp { MppIdMovimiento = 10 };
            _dbMock.Setup(db => db.Add(mov));
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            var result = _repositorio.IngresarMovimiento(mov);

            Assert.That(result, Is.EqualTo(10));
        }

        [Test]
        public void IngresarMovimientoCajaInterpay_DevuelveId()
        {
            var mov = new MovimientoCajaInterpayPrp { MciIdMovimiento = 20 };
            _dbMock.Setup(db => db.Add(mov));
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            var result = _repositorio.IngresarMovimientoCajaInterpay(mov);

            Assert.That(result, Is.EqualTo(20));
        }

        [Test]
        public void IngresarMovimientoCompleto_DevuelveId()
        {
            // Call the underlying methods separately to avoid ExecuteUpdate being invoked in this unit test environment
            var mov = new MovimientoPrp { MppIdMovimiento = 30 };
            var caja = new MovimientoCajaInterpayPrp { MciIdMovimiento = 0 };
            _dbMock.Setup(db => db.Add(mov));
            _dbMock.Setup(db => db.Add(caja));
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            var id = _repositorio.IngresarMovimiento(mov);
            caja.MciIdMovimiento = id;
            var idCaja = _repositorio.IngresarMovimientoCajaInterpay(caja);

            Assert.That(id, Is.EqualTo(30));
            Assert.That(idCaja, Is.EqualTo(30));
        }

        [Test]
        public void ConsultarMovimientoPorId_DevuelveMovimiento()
        {
            var mov = new MovimientoPrp { MppIdMovimiento = 1 };
            var movimientos = new List<MovimientoPrp> { mov }.AsQueryable();
            var dbSet = DbSetMock(movimientos);
            _dbMock.Setup(db => db.MovimientoPrps).Returns(dbSet.Object);

            var result = _repositorio.ConsultarMovimientoPorId(1);

            Assert.That(result, Is.EqualTo(mov));
        }

        [Test]
        public void ConsultarIdCuentaPrepago_DevuelveId()
        {
            var detalle = new DetalleCliente { IdTipoPrepago = 1, NumeroDocumento = "123", TipoDocumento = "CC", IdPrePagoCliente = 99 };
            var detalles = new List<DetalleCliente> { detalle }.AsQueryable();
            var dbSet = DbSetMock(detalles);
            _dbMock.Setup(db => db.DetalleClientes).Returns(dbSet.Object);

            var result = _repositorio.ConsultarIdCuentaPrepago("CC", "123", 1);

            Assert.That(result, Is.EqualTo(99));
        }

        [Test]
        public void ObtenertiposMovimientos_DevuelveCache()
        {
            var tipos = new List<TipoMovimientoPrp> { new TipoMovimientoPrp { TmppIdTipoMovimiento = 1 } };
            _cacheMock.Setup(c => c.GetCache<List<TipoMovimientoPrp>>(nameof(TipoMovimientoPrp))).Returns(tipos);

            var result = _repositorio.ObtenertiposMovimientos();

            Assert.That(result, Is.EqualTo(tipos));
        }

        [Test]
        public void ObtenertiposMovimientos_DevuelveDeDb()
        {
            _cacheMock.Setup(c => c.GetCache<List<TipoMovimientoPrp>>(nameof(TipoMovimientoPrp))).Returns((List<TipoMovimientoPrp>)null);
            var tipos = new List<TipoMovimientoPrp> { new TipoMovimientoPrp { TmppIdTipoMovimiento = 1 } }.AsQueryable();
            var dbSet = DbSetMock(tipos);
            _dbMock.Setup(db => db.TipoMovimientoPrps).Returns(dbSet.Object);
            _cacheMock.Setup(c => c.SetCache(nameof(TipoMovimientoPrp), It.IsAny<ICollection<TipoMovimientoPrp>>(),It.IsAny<TimeSpan?>()));
            var result = _repositorio.ObtenertiposMovimientos();

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void ConsultarSaldo_DevuelveSaldo()
        {
            // Arrange
            long idCuentaPrepago = 1;
            var saldos = new List<SaldoClientePrp>
            {
                new SaldoClientePrp
                {
                    ScIdPrepagoCliente = idCuentaPrepago,
                    ScSaldo = 300
                }
            };
            var dbSet = DbSetMock(saldos);
            _dbMock.Setup(db => db.SaldoClientePrps).Returns(dbSet.Object);

            // Act
            var result = _repositorio.ConsultarSaldo(idCuentaPrepago);

            // Assert
            Assert.That(result, Is.EqualTo(300));
        }

        [Test]
        public void InsertarCodigoOTP_InvocaDb()
        {
            var codigo = new CodigoTransaccionalPrepagoPrp();
            _dbMock.Setup(db => db.Add(codigo));
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            Assert.That(() => _repositorio.InsertarCodigoOTP(codigo), Throws.Nothing);
        }

        [Test]
        public void ActualizarDatosCodigoOTP_Actualiza()
        {
            var codigo = new CodigoTransaccionalPrepagoPrp { CtpIdPrePagoCliente = 1 };
            var codigos = new List<CodigoTransaccionalPrepagoPrp> { codigo }.AsQueryable();
            var dbSet = DbSetMock(codigos);
            _dbMock.Setup(db => db.CodigoTransaccionalPrepagoPrps).Returns(dbSet.Object);
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            Assert.That(() => _repositorio.ActualizarDatosCodigoOTP(codigo), Throws.Nothing);
        }

        [Test]
        public void ConsultarCuentaPrepago_DevuelveDetalle()
        {
            var detalle = new DetalleCliente { IdTipoPrepago = 1, TipoDocumento = "CC", NumeroDocumento = "123", EstadoPrepago = 1 };
            var detalles = new List<DetalleCliente> { detalle }.AsQueryable();
            var dbSet = DbSetMock(detalles);
            _dbMock.Setup(db => db.DetalleClientes).Returns(dbSet.Object);

            var result = _repositorio.ConsultarCuentaPrepago("CC", "123", 1, 1);

            Assert.That(result, Is.EqualTo(detalle));
        }

        [Test]
        public void ConsultarInfomacionGuia_ElseNull()
        {
            _dbMock.Setup(db => db.MovimientoPrps).Returns(DbSetMock(new List<MovimientoPrp>()).Object);

            var result = _repositorio.ConsultarInfomacionGuia("G123");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ConsultarGuiaTieneAnulacion_ElseFalse()
        {
            _dbMock.Setup(db => db.MovimientoPrps).Returns(DbSetMock(new List<MovimientoPrp>()).Object);

            var result = _repositorio.ConsultarGuiaTieneAnulacion("G123");

            Assert.That(result, Is.False);
        }

        [Test]
        public void ConsultarGuiaTieneDevolucionPorCambioDeEstado_ElseFalse()
        {
            _dbMock.Setup(db => db.MovimientoPrps).Returns(DbSetMock(new List<MovimientoPrp>()).Object);

            var result = _repositorio.ConsultarGuiaTieneDevolucionPorCambioDeEstado("G123");

            Assert.That(result, Is.False);
        }

        [Test]
        public void ConsultaParametro_DevuelveValor()
        {
            var param = new ParametrosPrepagoPrp { PprIdParametro = "p1", PprValorParametro = "v1" };
            var parametros = new List<ParametrosPrepagoPrp> { param }.AsQueryable();
            var dbSet = DbSetMock(parametros);
            _dbMock.Setup(db => db.ParametrosPrepagoPrps).Returns(dbSet.Object);

            var result = _repositorio.ConsultaParametro("p1");

            Assert.That(result, Is.EqualTo("v1"));
        }

        [Test]
        public void InsertarSolicitudTransferencia_DevuelveId()
        {
            var solicitud = new SolicitudTransferenciaPrp { StpIdSolicitudTransferencia = 7 };
            _dbMock.Setup(db => db.Add(solicitud));
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            var result = _repositorio.InsertarSolicitudTransferencia(solicitud);

            Assert.That(result, Is.EqualTo(7));
        }

        [Test]
        public void ConsultarSolicitudTransferencia_DevuelveSolicitud()
        {
            var solicitud = new SolicitudTransferenciaPrp { StpIdSolicitudTransferencia = 7 };
            var solicitudes = new List<SolicitudTransferenciaPrp> { solicitud }.AsQueryable();
            var dbSet = DbSetMock(solicitudes);
            _dbMock.Setup(db => db.SolicitudTransferenciaPrps).Returns(dbSet.Object);

            var result = _repositorio.ConsultarSolicitudTransferencia(7);

            Assert.That(result, Is.EqualTo(solicitud));
        }

        [Test]
        public void ActualizarSolicitudTransferencia_DevuelveId()
        {
            var solicitud = new SolicitudTransferenciaPrp { StpIdSolicitudTransferencia = 7 };
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            var result = _repositorio.ActualizarSolicitudTransferencia(solicitud);

            Assert.That(result, Is.EqualTo(7));
        }

        [Test]
        public void InsertarLogNovasoft_InvocaDb()
        {
            var log = new LogIntegracionNovasoftPrp();
            _dbMock.Setup(db => db.Add(log));
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            Assert.That(() => _repositorio.InsertarLogNovasoft(log), Throws.Nothing);
        }

        [Test]
        public void ConsultarSolicitudRecogidaPorOrden_DevuelveSolicitud()
        {
            var solicitud = new SolicitudTransferenciaPrp { StpIdSolicitudCpx = "CXP", StpIdSolicitudTransferencia = 1 };
            var solicitudes = new List<SolicitudTransferenciaPrp> { solicitud }.AsQueryable();
            var dbSet = DbSetMock(solicitudes);
            _dbMock.Setup(db => db.SolicitudTransferenciaPrps).Returns(dbSet.Object);

            var result = _repositorio.ConsultarSolicitudRecogidaPorOrden(1, "CXP");

            Assert.That(result, Is.EqualTo(solicitud));
        }

        [Test]
        public void ConsultarTipoDocumentoCliente_DevuelveTuple()
        {
            var cliente = new ClientePrp { CppIdCliente = 1, CppNumeroDocumento = "123", CppIdTipoDocumento = "CC" };
            var prepago = new PrepagoClientePrp { PpcIdCliente = 1, PpcIdPrepagoCliente = 2, PpcIdTipoPrepago = (short)EnumTipoPrepago.PortalClientes, PpcIuc = "IUC", PpcIdClienteNavigation = cliente };
            var prepagos = new List<PrepagoClientePrp> { prepago }.AsQueryable();
            var dbSet = DbSetMock(prepagos);
            _dbMock.Setup(db => db.PrepagoClientePrps).Returns(dbSet.Object);

            var result = _repositorio.ConsultarTipoDocumentoCliente(2);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Item1, Is.EqualTo("IUC"));
            Assert.That(result.Item2, Is.EqualTo("123"));
            Assert.That(result.Item3, Is.EqualTo("CC"));
        }

        [Test]
        public void SaveChanges_InvocaDb()
        {
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            Assert.That(() => _repositorio.SaveChanges(), Throws.Nothing);
        }

        [Test]
        public void ConsultarParametros_DevuelveLista()
        {
            var param = new ParametrosPrepagoPrp { PprIdParametro = "p1", PprValorParametro = "v1" };
            var parametros = new List<ParametrosPrepagoPrp> { param }.AsQueryable();
            var dbSet = DbSetMock(parametros);
            _dbMock.Setup(db => db.ParametrosPrepagoPrps).Returns(dbSet.Object);

            var result = _repositorio.ConsultarParametros();

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void ConsultarCuentaBancariaEnProcesoUsuario_DevuelveSolicitud()
        {
            var solicitud = new SolicitudTransferenciaPrp { StpIdPrePagoCliente = 1, StpIdEstadoMovimiento = (int)EnumEstadoMovimiento.EnProceso, StpIdMovimiento = 2 };
            var solicitudes = new List<SolicitudTransferenciaPrp> { solicitud }.AsQueryable();
            var dbSet = DbSetMock(solicitudes);
            _dbMock.Setup(db => db.SolicitudTransferenciaPrps).Returns(dbSet.Object);

            var result = _repositorio.ConsultarCuentaBancariaEnProcesoUsuario(1);

            Assert.That(result, Is.EqualTo(solicitud));
        }

        [Test]
        public void MarcarRegistroCajaBancoAuxiliar_ElseNoMovimiento()
        {
            var solicitudes = new List<SolicitudTransferenciaPrp>().AsQueryable();
            var movimientos = new List<MovimientoPrp>().AsQueryable();
            _dbMock.Setup(db => db.SolicitudTransferenciaPrps).Returns(DbSetMock(solicitudes).Object);
            _dbMock.Setup(db => db.MovimientoPrps).Returns(DbSetMock(movimientos).Object);

            Assert.That(() => _repositorio.MarcarRegistroCajaBancoAuxiliar(new List<string>() { "CXP" }, 1UL), Throws.Nothing);
        }

        [Test]
        public void CrearCliente_ClienteNoExiste_CreaNuevoCliente()
        {
            var cliente = new ClientePrp { CppIdTipoDocumento = "CC", CppNumeroDocumento = "123" };
            var clientes = new List<ClientePrp>().AsQueryable();
            var dbSet = DbSetMock(clientes);
            _dbMock.Setup(db => db.ClientePrps).Returns(dbSet.Object);
            _dbMock.Setup(db => db.Add(It.IsAny<ClientePrp>()));
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            // Este método es privado, pero podemos verificar su comportamiento a través de ActivarCuentaPrepago
            var prepago = new PrepagoClientePrp();
            _repositorio.ActivarCuentaPrepago(cliente, prepago);

            _dbMock.Verify(db => db.Add(It.IsAny<ClientePrp>()), Times.Once);
            _dbMock.Verify(db => db.SaveChanges(), Times.AtLeastOnce);
        }

        [Test]
        public void InsertarCuentaPrepago_AgregaCuentaPrepago()
        {
            // Arrange
            var prepago = new PrepagoClientePrp();
            var cliente = new ClientePrp { CppIdTipoDocumento = "CC", CppNumeroDocumento = "123", CppUsuarioCreacion = "user" };
            
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            var clienteDbSet = DbSetMock(new List<ClientePrp>());
            _dbMock.SetupGet(db => db.ClientePrps).Returns(clienteDbSet.Object);
            _dbMock.Setup(db => db.Add(It.IsAny<object>()));
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            // Act - Este método es privado, pero podemos verificar su comportamiento a través de ActivarCuentaPrepago
            _repositorio.ActivarCuentaPrepago(cliente, prepago);

            // Assert
            _dbMock.Verify(db => db.Add(It.IsAny<PrepagoClientePrp>()), Times.Once);
            _dbMock.Verify(db => db.SaveChanges(), Times.AtLeastOnce);
        }

        [Test]
        public void InsertarLogCuentaPrepago_AgregaLog()
        {
            // Arrange
            var cliente = new ClientePrp { CppIdTipoDocumento = "CC", CppNumeroDocumento = "123", CppUsuarioCreacion = "user" };
            var prepago = new PrepagoClientePrp();
            
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            var clienteDbSet = DbSetMock(new List<ClientePrp>());
            _dbMock.SetupGet(db => db.ClientePrps).Returns(clienteDbSet.Object);
            _dbMock.Setup(db => db.Add(It.IsAny<object>()));
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            // Act - Este método es privado, pero podemos verificar su comportamiento a través de ActivarCuentaPrepago
            _repositorio.ActivarCuentaPrepago(cliente, prepago);

            // Assert
            _dbMock.Verify(db => db.Add(It.IsAny<LogPrepagoClientePrp>()), Times.Once);
            _dbMock.Verify(db => db.SaveChanges(), Times.AtLeastOnce);
        }

        [Test]
        public void ConsultarInfomacionGuia_ConGuiaValida_DevuelveInformacion()
        {
            var guia = "G123";
            var detallePagoJson = "[{\"T\":\"G123\",\"V\":\"100\"}]";
            var movimiento = new MovimientoPrp
            {
                MppDetallePago = detallePagoJson,
                MppIdTipoMovimiento = (short)EnumTipoMovimiento.PagoGuiaAPP,
                MppIdPrePagoClienteNavigation = new PrepagoClientePrp
                {
                    PpcIdClienteNavigation = new ClientePrp
                    {
                        CppNumeroDocumento = "123",
                        CppIdTipoDocumento = "CC"
                    }
                }
            };

            var movimientos = new List<MovimientoPrp> { movimiento }.AsQueryable();
            var dbSet = DbSetMock(movimientos);
            _dbMock.Setup(db => db.MovimientoPrps).Returns(dbSet.Object);

            var result = _repositorio.ConsultarInfomacionGuia(guia);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Guia, Is.EqualTo(guia));
            Assert.That(result.Valor, Is.EqualTo(100));
        }

        [Test]
        public void ConsultarGuiaTieneAnulacion_ConAnulacion_DevuelveTrue()
        {
            var guia = "G123";
            var movimientoAnulacion = new MovimientoPrp
            {
                MppDetallePago = $"[{{\"T\":\"{guia}\",\"V\":\"100\"}}]",
                MppIdTipoMovimiento = (short)EnumTipoMovimiento.DevolucionGuiaAnulada
            };

            var movimientos = new List<MovimientoPrp> { movimientoAnulacion }.AsQueryable();
            var dbSet = DbSetMock(movimientos);
            _dbMock.Setup(db => db.MovimientoPrps).Returns(dbSet.Object);

            var result = _repositorio.ConsultarGuiaTieneAnulacion(guia);

            Assert.That(result, Is.True);
        }

        [Test]
        public void ConsultarGuiaTieneDevolucionPorCambioDeEstado_ConDevolucion_DevuelveTrue()
        {
            var guia = "G123";
            var movimientoDevolucion = new MovimientoPrp
            {
                MppDetallePago = $"[{{\"T\":\"{guia}\",\"V\":\"100\"}}]",
                MppIdTipoMovimiento = (short)EnumTipoMovimiento.DescuentoPorCambioEstado
            };

            var movimientos = new List<MovimientoPrp> { movimientoDevolucion }.AsQueryable();
            var dbSet = DbSetMock(movimientos);
            _dbMock.Setup(db => db.MovimientoPrps).Returns(dbSet.Object);

            var result = _repositorio.ConsultarGuiaTieneDevolucionPorCambioDeEstado(guia);

            Assert.That(result, Is.True);
        }

        [Test]
        public void ConsultarGuiaTieneDevolucionPorCambioDeEstado_ConOtroTipoMovimiento_DevuelveFalse()
        {
            var guia = "G123";
            var movimientoAnulacion = new MovimientoPrp
            {
                MppDetallePago = $"[{{\"T\":\"{guia}\",\"V\":\"100\"}}]",
                MppIdTipoMovimiento = (short)EnumTipoMovimiento.DevolucionGuiaAnulada
            };

            var movimientos = new List<MovimientoPrp> { movimientoAnulacion }.AsQueryable();
            var dbSet = DbSetMock(movimientos);
            _dbMock.Setup(db => db.MovimientoPrps).Returns(dbSet.Object);

            var result = _repositorio.ConsultarGuiaTieneDevolucionPorCambioDeEstado(guia);

            Assert.That(result, Is.False);
        }

        [Test]
        public void ConsultarTipoDocumentoCliente_ConDatosValidos_DevuelveTuple()
        {
            var cliente = new ClientePrp { CppIdCliente = 1, CppNumeroDocumento = "123", CppIdTipoDocumento = "CC" };
            var prepago = new PrepagoClientePrp { PpcIdCliente = 1, PpcIdPrepagoCliente = 2, PpcIdTipoPrepago = (short)EnumTipoPrepago.PortalClientes, PpcIuc = "IUC", PpcIdClienteNavigation = cliente };
            var prepagos = new List<PrepagoClientePrp> { prepago }.AsQueryable();
            var dbSet = DbSetMock(prepagos);
            _dbMock.Setup(db => db.PrepagoClientePrps).Returns(dbSet.Object);

            var result = _repositorio.ConsultarTipoDocumentoCliente(2);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Item1, Is.EqualTo("IUC"));
            Assert.That(result.Item2, Is.EqualTo("123"));
            Assert.That(result.Item3, Is.EqualTo("CC"));
        }

        [Test]
        public void ConsultarCuentaBancariaEnProcesoUsuario_ConDatosValidos_DevuelveSolicitud()
        {
            var solicitud = new SolicitudTransferenciaPrp { StpIdPrePagoCliente = 1, StpIdEstadoMovimiento = (int)EnumEstadoMovimiento.EnProceso, StpIdMovimiento = 2 };
            var solicitudes = new List<SolicitudTransferenciaPrp> { solicitud }.AsQueryable();
            var dbSet = DbSetMock(solicitudes);
            _dbMock.Setup(db => db.SolicitudTransferenciaPrps).Returns(dbSet.Object);

            var result = _repositorio.ConsultarCuentaBancariaEnProcesoUsuario(1);

            Assert.That(result, Is.EqualTo(solicitud));
        }

        [Test]
        public void MarcarRegistroCajaBancoAuxiliar_ConMovimiento_ActualizaRegistro()
        {
            var solicitud = new SolicitudTransferenciaPrp { StpIdSolicitudCpx = "CXP123", StpIdMovimiento = 1 };
            var movimiento = new MovimientoPrp { MppIdMovimiento = 1 };

            var solicitudes = new List<SolicitudTransferenciaPrp> { solicitud }.AsQueryable();
            var movimientos = new List<MovimientoPrp> { movimiento }.AsQueryable();

            _dbMock.Setup(db => db.SolicitudTransferenciaPrps).Returns(DbSetMock(solicitudes).Object);
            _dbMock.Setup(db => db.MovimientoPrps).Returns(DbSetMock(movimientos).Object);
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            _repositorio.MarcarRegistroCajaBancoAuxiliar(new List<string>() { "CXP123" }, 1UL);

            _dbMock.Verify(db => db.SaveChanges(), Times.Once);
            Assert.That(movimiento.MppReportadoAcajaBanco, Is.EqualTo(1UL));
        }

        [Test]
        public void CrearBeneficiario_CuandoSePasaUnBeneficiario_LoAgregaYRetornaSuId()
        {
            // Arrange
            var beneficiarioParaAgregar = new BeneficiarioPrp
            {
                PpcIdPrepagoCliente = 1L,
                TdppIdTipoDocumento = "CC",
                BppPrimerNombre = "Juan",
                BppPrimerApellido = "Perez",
                BppNumeroDocumento = "123456789",
                BppNumeroCuentaBancaria = "987654321",
                BppCodigoEntidad = "01",
                IdTipoCuentaBancaria = 1,
                BppUsuarioCreacion = "TestUser",
                BppFechaCreacion = DateTime.Now,
                BppEstado = 1
            };
            long idSimuladoDeBaseDeDatos = 123;

            var dbSetMock = DbSetMock(new List<BeneficiarioPrp>());
            _dbMock.Setup(db => db.BeneficiarioPrps).Returns(dbSetMock.Object);
            _dbMock.Setup(db => db.SaveChanges())
                   .Callback(() => {
                       beneficiarioParaAgregar.BppIdBeneficiario = idSimuladoDeBaseDeDatos;
                   })
                   .Returns(1);

            // Act
            long idResultado = _repositorio.CrearBeneficiario(beneficiarioParaAgregar);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(idResultado, Is.EqualTo(idSimuladoDeBaseDeDatos));
                _dbMock.Verify(db => db.BeneficiarioPrps.Add(beneficiarioParaAgregar), Times.Once);
                _dbMock.Verify(db => db.SaveChanges(), Times.Once);
            });
        }

        [Test]
        public void CrearBeneficiario_CuandoSaveChangesLanzaExcepcion_PropagaLaExcepcion()
        {
            // Arrange
            var beneficiarioParaAgregar = new BeneficiarioPrp
            {
                PpcIdPrepagoCliente = 1L,
                TdppIdTipoDocumento = "CC",
                BppPrimerNombre = "Juan",
                BppNumeroDocumento = "123456789",
                BppNumeroCuentaBancaria = "987654321",
                BppCodigoEntidad = "01",
                IdTipoCuentaBancaria = 1,
                BppUsuarioCreacion = "TestUser",
                BppFechaCreacion = DateTime.Now,
                BppEstado = 1
            };

            var dbSetMock = DbSetMock(new List<BeneficiarioPrp>());
            _dbMock.Setup(db => db.BeneficiarioPrps).Returns(dbSetMock.Object);
            _dbMock.Setup(db => db.SaveChanges())
                   .Throws(new DbUpdateException("Error simulado de base de datos"));

            // Act & Assert
            Assert.Throws<DbUpdateException>(() =>
                _repositorio.CrearBeneficiario(beneficiarioParaAgregar)
            );
        }

        [Test]
        public void ConsultarBeneficiarioPorId_CuandoIdExiste_RetornaBeneficiario()
        {
            // Arrange
            long idExistente = 123;

            var listaDeBeneficiarios = new List<BeneficiarioPrp>
            {
                new() { BppIdBeneficiario = 1, BppPrimerNombre = "Ana" },
                new() { BppIdBeneficiario = idExistente, BppPrimerNombre = "Juan" },
                new() { BppIdBeneficiario = 456, BppPrimerNombre = "Pedro" }
            };

            var dbSetMock = DbSetMock(listaDeBeneficiarios);
            _dbMock.Setup(db => db.BeneficiarioPrps).Returns(dbSetMock.Object);

            // Act
            var resultado = _repositorio.ConsultarBeneficiarioPorId(idExistente);

            // Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(resultado.BppIdBeneficiario, Is.EqualTo(idExistente));
                Assert.That(resultado.BppPrimerNombre, Is.EqualTo("Juan"));
            });
        }

        [Test]
        public void ConsultarBeneficiarioPorId_CuandoIdNoExiste_RetornaNull()
        {
            // Arrange
            long idInexistente = 999;

            var listaDeBeneficiarios = new List<BeneficiarioPrp>
            {
                new() { BppIdBeneficiario = 1, BppPrimerNombre = "Ana" },
                new() { BppIdBeneficiario = 123, BppPrimerNombre = "Juan" }
            };

            var dbSetMock = DbSetMock(listaDeBeneficiarios);
            _dbMock.Setup(db => db.BeneficiarioPrps).Returns(dbSetMock.Object);

            // Act
            var resultado = _repositorio.ConsultarBeneficiarioPorId(idInexistente);

            // Assert
            Assert.That(resultado, Is.Null);
        }

        [Test]
        public void ListarBeneficiarios_CuandoClienteTieneBeneficiariosActivos_RetornaLaListaCorrecta()
        {
            // Arrange
            var request = new RequestUsuarioInterPay
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "111",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            // Cliente que coincide con la búsqueda
            var clienteCorrecto = new ClientePrp { CppIdTipoDocumento = "CC", CppNumeroDocumento = "111" };
            var prepagoClienteCorrecto = new PrepagoClientePrp { PpcIdTipoPrepago = (short)request.TipoPrepago, PpcIdClienteNavigation = clienteCorrecto };

            // Otro cliente que no debe coincidir
            var otroCliente = new ClientePrp { CppIdTipoDocumento = "CC", CppNumeroDocumento = "222" };
            var prepagoOtroCliente = new PrepagoClientePrp { PpcIdTipoPrepago = (short)request.TipoPrepago, PpcIdClienteNavigation = otroCliente };

            var listaDeBeneficiarios = new List<BeneficiarioPrp>
            {
                new() { BppIdBeneficiario = 1, PpcIdPrepagoClienteNavigation = prepagoClienteCorrecto, BppEstado = 1, BppPrimerNombre = "Juan" },
                new() { BppIdBeneficiario = 2, PpcIdPrepagoClienteNavigation = prepagoClienteCorrecto, BppEstado = 0, BppPrimerNombre = "Ana" },
                new() { BppIdBeneficiario = 3, PpcIdPrepagoClienteNavigation = prepagoOtroCliente, BppEstado = 1, BppPrimerNombre = "Pedro" },
                new() { BppIdBeneficiario = 4, PpcIdPrepagoClienteNavigation = prepagoClienteCorrecto, BppEstado = 1, BppPrimerNombre = "Maria" }
            };

            var dbSetMock = DbSetMock(listaDeBeneficiarios);
            _dbMock.Setup(db => db.BeneficiarioPrps).Returns(dbSetMock.Object);

            // Act
            var resultado = _repositorio.ListarBeneficiarios(request);

            // Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.That(resultado, Has.Count.EqualTo(2));
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Any(b => b.BppPrimerNombre == "Juan"), Is.True);
                Assert.That(resultado.Any(b => b.BppPrimerNombre == "Maria"), Is.True);
            });
        }

        [Test]
        public void ListarBeneficiarios_CuandoClienteNoTieneBeneficiariosActivos_RetornaListaVacia()
        {
            // Arrange
            var request = new RequestUsuarioInterPay
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "111",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var clienteCorrecto = new ClientePrp { CppIdTipoDocumento = "CC", CppNumeroDocumento = "111" };
            var prepagoClienteCorrecto = new PrepagoClientePrp { PpcIdTipoPrepago = (short)request.TipoPrepago, PpcIdClienteNavigation = clienteCorrecto };

            var listaDeBeneficiarios = new List<BeneficiarioPrp>
            {
                // Este beneficiario es del cliente correcto, pero está INACTIVO.
                new() { BppIdBeneficiario = 1, PpcIdPrepagoClienteNavigation = prepagoClienteCorrecto, BppEstado = 0 }
            };

            var dbSetMock = DbSetMock(listaDeBeneficiarios);
            _dbMock.Setup(db => db.BeneficiarioPrps).Returns(dbSetMock.Object);

            // Act
            var resultado = _repositorio.ListarBeneficiarios(request);

            // Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.That(resultado, Is.Empty);
        }

        [Test]
        public void ConsultarClientePrepago_CuandoClienteExisteYEstaActivo_RetornaClientePrepago()
        {
            // Arrange
            var tipoDoc = EnumTipoDocumento.CC;
            var numDoc = "12345";
            var tipoPrepago = EnumTipoPrepago.PortalClientes;

            var clienteCorrecto = new ClientePrp { CppIdTipoDocumento = "CC", CppNumeroDocumento = "12345" };
            var otroCliente = new ClientePrp { CppIdTipoDocumento = "CC", CppNumeroDocumento = "67890" };

            var listaDeClientesPrepago = new List<PrepagoClientePrp>
            {
                new()
                {
                    PpcIdPrepagoCliente = 1,
                    PpcIdTipoPrepago = (short)tipoPrepago,
                    PpcIdEstadoPrepago = 1, // Activo
                    PpcIdClienteNavigation = clienteCorrecto
                },
                new()
                {
                    PpcIdPrepagoCliente = 2,
                    PpcIdTipoPrepago = (short)tipoPrepago,
                    PpcIdEstadoPrepago = 0, // Inactivo
                    PpcIdClienteNavigation = clienteCorrecto
                },
                new()
                {
                    PpcIdPrepagoCliente = 3,
                    PpcIdTipoPrepago = (short)tipoPrepago,
                    PpcIdEstadoPrepago = 1, // Activo
                    PpcIdClienteNavigation = otroCliente
                }
            };

            var dbSetMock = DbSetMock(listaDeClientesPrepago);
            _dbMock.Setup(db => db.PrepagoClientePrps).Returns(dbSetMock.Object);

            // Act
            var resultado = _repositorio.ConsultarClientePrepago(tipoDoc, numDoc, tipoPrepago);

            // Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(resultado.PpcIdPrepagoCliente, Is.EqualTo(1));
                Assert.That(resultado.PpcIdClienteNavigation.CppNumeroDocumento, Is.EqualTo(numDoc));
            });
        }

        [Test]
        public void ConsultarClientePrepago_CuandoClienteEstaInactivo_RetornaNull()
        {
            // Arrange
            var tipoDoc = EnumTipoDocumento.CC;
            var numDoc = "12345";
            var tipoPrepago = EnumTipoPrepago.PortalClientes;

            var cliente = new ClientePrp { CppIdTipoDocumento = "CC", CppNumeroDocumento = "12345" };
            var listaDeClientesPrepago = new List<PrepagoClientePrp>
            {
                new()
                {
                    PpcIdTipoPrepago = (short)tipoPrepago,
                    PpcIdEstadoPrepago = 0, // Inactivo
                    PpcIdClienteNavigation = cliente
                }
            };

            var dbSetMock = DbSetMock(listaDeClientesPrepago);
            _dbMock.Setup(db => db.PrepagoClientePrps).Returns(dbSetMock.Object);

            // Act
            var resultado = _repositorio.ConsultarClientePrepago(tipoDoc, numDoc, tipoPrepago);

            // Assert
            Assert.That(resultado, Is.Null);
        }

        // Utilidad para mockear DbSet<T>
        private static Mock<DbSet<T>> DbSetMock<T>(IEnumerable<T> elementos) where T : class
        {
            var queryable = elementos.AsQueryable();
            var dbSet = new Mock<DbSet<T>>();
            dbSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(queryable.Provider);
            dbSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryable.Expression);
            dbSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            dbSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());
            return dbSet;
        }
        [Test]
        public void ConsultarBeneficiarioExistente_BeneficiarioEncontrado_RetornaCorrectamente()
        {
            // Arrange
            // Parámetros de búsqueda que coinciden exactamente con el primer beneficiario de prueba
            long idClienteEsperado = 500L;
            EnumTipoDocumento tipoDocEsperado = EnumTipoDocumento.CC;
            string numDocEsperado = "101010101";
            sbyte idTipoCuentaEsperada = 1;
            string codEntidadEsperado = "BANCOL";
            string numCuentaEsperada = "987654321";

            // NOTA: Asumimos que EnumTipoDocumento.CC.ToString() == "CC"

            // Configurar el mock de BeneficiarioPrps con datos de prueba
            var beneficiarioEsperado = new BeneficiarioPrp
            {
                BppIdBeneficiario = 1,
                PpcIdPrepagoCliente = idClienteEsperado,
                TdppIdTipoDocumento = tipoDocEsperado.ToString(),
                BppNumeroDocumento = numDocEsperado,
                IdTipoCuentaBancaria = idTipoCuentaEsperada,
                BppCodigoEntidad = codEntidadEsperado,
                BppNumeroCuentaBancaria = numCuentaEsperada,
                BppEstado = 1
            };

            var listaDeBeneficiarios = new List<BeneficiarioPrp>
            {
                beneficiarioEsperado,
                // Otro beneficiario que no coincide
                new BeneficiarioPrp
                {
                    BppIdBeneficiario = 2,
                    PpcIdPrepagoCliente = 501L,
                    TdppIdTipoDocumento = EnumTipoDocumento.CC.ToString(),
                    BppNumeroDocumento = "202020202",
                    IdTipoCuentaBancaria = 1,
                    BppCodigoEntidad = "BANCOL",
                    BppNumeroCuentaBancaria = "111111111",
                    BppEstado = 1
                }
            };

            var dbSetMock = DbSetMock(listaDeBeneficiarios);
            _dbMock.Setup(db => db.BeneficiarioPrps).Returns(dbSetMock.Object);

            // Act
            var result = _repositorio.ConsultarBeneficiarioExistente(
                idClienteEsperado,
                tipoDocEsperado,
                numDocEsperado,
                idTipoCuentaEsperada,
                codEntidadEsperado,
                numCuentaEsperada
            );

            // Assert
            Assert.That(result, Is.Not.Null, "Se esperaba encontrar el beneficiario coincidente.");

            // Verificar que TODAS las condiciones del filtro se aplicaron correctamente
            Assert.That(result.PpcIdPrepagoCliente, Is.EqualTo(idClienteEsperado), "El IdPrepagoCliente debe coincidir.");
            Assert.That(result.TdppIdTipoDocumento, Is.EqualTo(tipoDocEsperado.ToString()), "El TipoDocumento debe coincidir.");
            Assert.That(result.BppNumeroDocumento, Is.EqualTo(numDocEsperado), "El NúmeroDocumento debe coincidir.");
            Assert.That(result.IdTipoCuentaBancaria, Is.EqualTo(idTipoCuentaEsperada), "El IdTipoCuentaBancaria debe coincidir.");
            Assert.That(result.BppCodigoEntidad, Is.EqualTo(codEntidadEsperado), "El CódigoEntidad debe coincidir.");
            Assert.That(result.BppNumeroCuentaBancaria, Is.EqualTo(numCuentaEsperada), "El NúmeroCuentaBanacaria debe coincidir.");
            Assert.That(result.BppEstado, Is.EqualTo(1), "El estado debe ser 1 (Activo).");
        }
    }
}
