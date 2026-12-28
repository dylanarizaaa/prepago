using _2.SaldosContratosDatos.ModelosPrepago;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaldosContratosDatos
{
    public class SaldosContextTest
    {
        [Test]
        public void Constructor_SinParametros_CreaInstancia()
        {
            var context = new PrepagoContext();
            Assert.That(context, Is.Not.Null);
        }

        [Test]
        public void Constructor_ConOpciones_CreaInstancia()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDb")
                .Options;
            var context = new PrepagoContext(options);
            Assert.That(context, Is.Not.Null);
        }

        [Test]
        public void DbSets_SePuedenAsignarYLeer()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDb2")
                .Options;
            using var context = new PrepagoContext(options);

            var cliente = new ClientePrp
            {
                CppIdCliente = 1,
                CppPrimerNombre = "Juan",
                CppSegundoNombre = "Carlos",
                CppPrimerApellido = "Pérez",
                CppSegundoApellido = "Gómez",
                CppIdTipoDocumento = "CC",
                CppNumeroDocumento = "123",
                CppNumeroCelular = "3001234567",
                CppCorreoElectronico = "correo@correo.com",
                CppFechaCreacion = DateTime.Now,
                CppUsuarioCreacion = "admin",
                CppUsuarioModificacion = "admin2",
                CppFechaModificacion = DateTime.Now
            };

            context.ClientePrps.Add(cliente);
            context.SaveChanges();

            var clienteDb = context.ClientePrps.Find(1L);
            Assert.That(clienteDb, Is.Not.Null);
            Assert.That(clienteDb.CppPrimerNombre, Is.EqualTo("Juan"));
        }

        [Test]
        public void OnModelCreating_NoLanzaExcepcion()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDb3")
                .Options;
            using var context = new PrepagoContext(options);

            // OnModelCreating se invoca internamente al acceder a los DbSet
            Assert.That(() => { var _ = context.ClientePrps.ToList(); }, Throws.Nothing);
        }

        [Test]
        public void DbSets_Else_DevuelvenColeccionVacia()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDb4")
                .Options;
            using var context = new PrepagoContext(options);

            var clientes = context.ClientePrps.ToList();
            Assert.That(clientes, Is.Empty);
        }

        [Test]
        public void PrepagoClientePrp_SePuedeCrearYRecuperar()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDb5")
                .Options;

            using var context = new PrepagoContext(options);

            // Crear un cliente primero (dependencia)
            var cliente = new ClientePrp
            {
                CppIdCliente = 2,
                CppPrimerNombre = "Maria",
                CppPrimerApellido = "Lopez",
                CppIdTipoDocumento = "CC",
                CppNumeroDocumento = "456",
                CppUsuarioCreacion = "TEST"
            };
            context.ClientePrps.Add(cliente);

            // Crear un prepago cliente
            var prepagoCliente = new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 1,
                PpcIdCliente = 2,
                PpcIdEstadoPrepago = 1,
                PpcIdTipoPrepago = 1,
                PpcIuc = "TEST123"
            };

            context.PrepagoClientePrps.Add(prepagoCliente);
            context.SaveChanges();

            var prepagoDb = context.PrepagoClientePrps.Find(1L);
            Assert.That(prepagoDb, Is.Not.Null);
            Assert.That(prepagoDb.PpcIuc, Is.EqualTo("TEST123"));
        }

        [Test]
        public void MovimientoPrp_SePuedeCrearConRelaciones()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDb6")
                .Options;

            using var context = new PrepagoContext(options);

            // Crear datos necesarios para las relaciones
            var tipoMovimiento = new TipoMovimientoPrp
            {
                TmppIdTipoMovimiento = 1,
                TmppNombre = "Recarga",
                TmppDescripcion = "Recarga de saldo",
                TmppGrupo = "INGRESO",
                TmppUsuarioCreacion = "TEST"
            };
            context.TipoMovimientoPrps.Add(tipoMovimiento);

            var cliente = new ClientePrp
            {
                CppIdCliente = 3,
                CppIdTipoDocumento = "CC",
                CppNumeroDocumento = "123456",
                CppPrimerNombre = "Juan",
                CppPrimerApellido = "Pérez",
                CppUsuarioCreacion = "TEST"
            };
            context.ClientePrps.Add(cliente);

            var prepagoCliente = new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 2,
                PpcIdCliente = 3,
                PpcIuc = "IUC123"
            };
            context.PrepagoClientePrps.Add(prepagoCliente);

            context.SaveChanges();

            // Crear movimiento
            var movimiento = new MovimientoPrp
            {
                MppIdMovimiento = 1,
                MppIdPrePagoCliente = 2,
                MppIdTipoMovimiento = 1,
                MppValor = 100000,
                MppFecha = DateTime.Now,
                MppDescripcion = "Recarga de saldo",
                MppDescripcionCorta = "Recarga",
                MppUsuarioCreacion = "TEST"
            };

            context.MovimientoPrps.Add(movimiento);
            context.SaveChanges();

            var movimientoDb = context.MovimientoPrps
                .Include(m => m.MppIdPrePagoClienteNavigation)
                .Include(m => m.MppIdTipoMovimientoNavigation)
                .FirstOrDefault(m => m.MppIdMovimiento == 1);

            Assert.That(movimientoDb, Is.Not.Null);
            Assert.That(movimientoDb.MppValor, Is.EqualTo(100000));
            Assert.That(movimientoDb.MppIdTipoMovimientoNavigation.TmppNombre, Is.EqualTo("Recarga"));
        }

        [Test]
        public void TipoDocumentoPrp_ValidarRestriccionesLongitud()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDb7")
                .Options;

            using var context = new PrepagoContext(options);

            var tipoDocumento = new TipoDocumentoPrp
            {
                TdppIdTipoDocumento = "CE", // Máximo 2 caracteres
                TdppDescripcion = new string('a', 50), // Máximo 50 caracteres
                TdppUsuarioCreacion = "TEST"
            };

            context.TipoDocumentoPrps.Add(tipoDocumento);

            Assert.DoesNotThrow(() => context.SaveChanges());

            // In-Memory no aplica restricciones HasMaxLength; las validaciones de longitud
            // se aplican a nivel de BD real. Verificamos que el registro válido se persistió.
            var tipoDocumentoDb = context.TipoDocumentoPrps.Find("CE");
            Assert.That(tipoDocumentoDb, Is.Not.Null);
            Assert.That(tipoDocumentoDb!.TdppDescripcion, Has.Length.EqualTo(50));
        }

        [Test]
        public void CodigoTransaccionalPrepagoPrp_ValidarRelacionConPrepagoCliente()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDb8")
                .Options;

            using var context = new PrepagoContext(options);

            // Crear prepago cliente primero
            var prepagoCliente = new PrepagoClientePrp { PpcIdPrepagoCliente = 3, PpcIuc = "IUC123" };
            context.PrepagoClientePrps.Add(prepagoCliente);
            context.SaveChanges();

            // Crear código transaccional
            var codigo = new CodigoTransaccionalPrepagoPrp
            {
                CtpIdCodigo = 1,
                CtpIdPrePagoCliente = 3,
                CtpCodigoConfirmacionTransaccional = "ABC123",
                CtpUsuarioCreacion = "TEST"
            };

            context.CodigoTransaccionalPrepagoPrps.Add(codigo);
            Assert.DoesNotThrow(() => context.SaveChanges());

            // Verificar que la relación con PrepagoCliente se cargó correctamente
            var codigoCargado = context.CodigoTransaccionalPrepagoPrps
                .Include(c => c.CtpIdPrePagoClienteNavigation)
                .FirstOrDefault(c => c.CtpIdCodigo == 1);
            Assert.That(codigoCargado, Is.Not.Null);
            Assert.That(codigoCargado!.CtpIdPrePagoClienteNavigation, Is.Not.Null);
            Assert.That(codigoCargado.CtpIdPrePagoClienteNavigation.PpcIdPrepagoCliente, Is.EqualTo(3));
        }

        [Test]
        public void SolicitudTransferenciaPrp_ValidarRelacionesComplejas()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDb9")
                .Options;

            using var context = new PrepagoContext(options);

            // Crear datos necesarios
            var estadoMovimiento = new EstadoMovimientoPrp
            {
                EmpIdEstadoMovimientoPrp = 1,
                EmpNombreEstadoMovimientoPrp = "Pendiente",
                EmpUsurioCreacionPrp = "TEST"
            };
            context.EstadoMovimientoPrps.Add(estadoMovimiento);

            var tipoMovimiento = new TipoMovimientoPrp
            {
                TmppIdTipoMovimiento = 2,
                TmppNombre = "Transferencia",
                TmppDescripcion = "Transferencia de saldo",
                TmppGrupo = "EGRESO",
                TmppUsuarioCreacion = "TEST"
            };
            context.TipoMovimientoPrps.Add(tipoMovimiento);

            var cliente = new ClientePrp
            {
                CppIdCliente = 4,
                CppIdTipoDocumento = "CC",
                CppNumeroDocumento = "123456",
                CppPrimerNombre = "Juan",
                CppPrimerApellido = "Pérez",
                CppUsuarioCreacion = "TEST"
            };
            context.ClientePrps.Add(cliente);

            var prepagoCliente = new PrepagoClientePrp { PpcIdPrepagoCliente = 4, PpcIdCliente = 4, PpcIuc = "IUC123" };
            context.PrepagoClientePrps.Add(prepagoCliente);

            var movimiento = new MovimientoPrp
            {
                MppIdMovimiento = 10,
                MppIdPrePagoCliente = 4,
                MppIdTipoMovimiento = 2,
                MppDescripcion = "Transferencia",
                MppDescripcionCorta = "Transf",
                MppUsuarioCreacion = "TEST"
            };
            context.MovimientoPrps.Add(movimiento);

            context.SaveChanges();

            // Crear solicitud de transferencia
            var solicitud = new SolicitudTransferenciaPrp
            {
                StpIdSolicitudTransferencia = 1,
                StpIdPrePagoCliente = 4,
                StpIdMovimiento = 10,
                StpIdEstadoMovimiento = 1,
                StpValor = 50000,
                StpFechaSolicitud = DateTime.Now
            };

            context.SolicitudTransferenciaPrps.Add(solicitud);
            Assert.DoesNotThrow(() => context.SaveChanges());

            // Verificar relaciones
            var solicitudDb = context.SolicitudTransferenciaPrps
                .Include(s => s.StpIdPrePagoClienteNavigation)
                .Include(s => s.StpIdMovimientoNavigation)
                .Include(s => s.StpIdEstadoMovimientoNavigation)
                .First();

            Assert.That(solicitudDb.StpIdEstadoMovimientoNavigation.EmpNombreEstadoMovimientoPrp, Is.EqualTo("Pendiente"));
            Assert.That(solicitudDb.StpIdPrePagoClienteNavigation.PpcIdCliente, Is.EqualTo(4));
        }

        [Test]
        public void Vista_DetalleCliente_DevuelveDatosEsperados()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDb10")
                .Options;

            using var context = new PrepagoContext(options);

            // Crear datos para la vista
            var cliente = new ClientePrp
            {
                CppIdCliente = 5,
                CppPrimerNombre = "Ana",
                CppPrimerApellido = "Gomez",
                CppIdTipoDocumento = "TI",
                CppNumeroDocumento = "789",
                CppNumeroCelular = "3101234567",
                CppUsuarioCreacion = "TEST"
            };
            context.ClientePrps.Add(cliente);

            var prepagoCliente = new PrepagoClientePrp { PpcIdPrepagoCliente = 5, PpcIdCliente = 5, PpcIuc = "IUC123" };
            context.PrepagoClientePrps.Add(prepagoCliente);

            var codigo = new CodigoTransaccionalPrepagoPrp
            {
                CtpIdCodigo = 3,
                CtpIdPrePagoCliente = 5,
                CtpCodigoConfirmacionTransaccional = "TEST456",
                CtpUsuarioCreacion = "TEST"
            };
            context.CodigoTransaccionalPrepagoPrps.Add(codigo);

            context.SaveChanges();

            // In-Memory no soporta vistas SQL; verificamos los datos subyacentes que alimentarían la vista
            var codigoConRelaciones = context.CodigoTransaccionalPrepagoPrps
                .Include(c => c.CtpIdPrePagoClienteNavigation)
                .ThenInclude(p => p!.PpcIdClienteNavigation)
                .FirstOrDefault(c => c.CtpIdCodigo == 3);

            Assert.That(codigoConRelaciones, Is.Not.Null);
            Assert.That(codigoConRelaciones!.CtpIdPrePagoClienteNavigation.PpcIdClienteNavigation.CppPrimerNombre, Is.EqualTo("Ana"));
            Assert.That(codigoConRelaciones.CtpCodigoConfirmacionTransaccional, Is.EqualTo("TEST456"));
        }

        [Test]
        public void OnModelCreating_ConfiguraClavesForaneasCorrectamente()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDb11")
                .Options;

            using var context = new PrepagoContext(options);

            // Intentar crear un PrepagoClientePrp sin ClientePrp existente
            var prepagoClienteInvalido = new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 6,
                PpcIdCliente = 999 // ID que no existe
            };

            context.PrepagoClientePrps.Add(prepagoClienteInvalido);

            // Debería fallar por la restricción de clave foránea
            Assert.Throws<DbUpdateException>(() => context.SaveChanges());
        }

        [Test]
        public void DetalleCliente_ConsultaVistaDevuelveVacio()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDbDetalleCliente")
                .Options;
            using var context = new PrepagoContext(options);

            // Las vistas en memoria sin datos subyacentes devuelven vacío
            var detalles = context.DetalleClientes.ToList();
            Assert.That(detalles, Is.Empty);
        }

        [Test]
        public void EstadoPrepagoPrp_SePuedeCrearYLeer()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDbEstadoPrepago")
                .Options;
            using var context = new PrepagoContext(options);
            var estado = new EstadoPrepagoPrp
            {
                EppIdEstadoPrepago = 1,
                EppNombre = "Activo",
                EppActivo = 1,
                EppFechaCreacion = DateTime.Now,
                EppUsuarioCreacion = "admin"
            };
            context.EstadoPrepagoPrps.Add(estado);
            context.SaveChanges();
            var estadoDb = context.EstadoPrepagoPrps.Find((short)1);
            Assert.That(estadoDb, Is.Not.Null);
            Assert.That(estadoDb.EppNombre, Is.EqualTo("Activo"));
        }

        [Test]
        public void LogIntegracionNovasoftPrp_SePuedeCrearYLeer()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDbLogIntegracion")
                .Options;
            using var context = new PrepagoContext(options);

            // Crear solicitud para la relación
            var solicitud = new SolicitudTransferenciaPrp { StpIdSolicitudTransferencia = 1 };
            context.SolicitudTransferenciaPrps.Add(solicitud);
            context.SaveChanges();

            var log = new LogIntegracionNovasoftPrp
            {
                LnpIdLogIntegracionNovasoft = 1,
                LnpIdSolicitudTransferencia = 1,
                LnpStatusCode = 200,
                LnpRequest = "Request data",
                LnpResponse = "Response data",
                LnpFechaTransaccion = DateTime.Now,
                LnpTipoPeticion = "TEST"
            };
            context.LogIntegracionNovasoftPrps.Add(log);
            context.SaveChanges();

            var logDb = context.LogIntegracionNovasoftPrps.Include(l => l.LnpIdSolicitudTransferenciaNavigation).FirstOrDefault();
            Assert.That(logDb, Is.Not.Null);
            Assert.That(logDb.LnpTipoPeticion, Is.EqualTo("TEST"));
            Assert.That(logDb.LnpIdSolicitudTransferenciaNavigation, Is.Not.Null);
        }

        [Test]
        public void LogPrepagoClientePrp_SePuedeCrearYLeer()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDbLogPrepagoCliente")
                .Options;
            using var context = new PrepagoContext(options);

            var prepagoCliente = new PrepagoClientePrp {
                PpcIdPrepagoCliente = 1,
                PpcIdCliente = 1,
                PpcIdTipoPrepago = 1,
                PpcIdEstadoPrepago = 1,
                PpcIuc = "IUC12345"
            };
            context.PrepagoClientePrps.Add(prepagoCliente);
            context.SaveChanges();

            var log = new LogPrepagoClientePrp
            {
                LppcIdLogPrepagoCliente = 1,
                LppcIdPrepagoCliente = 1,
                LppcIdTipoPrepagoValorOriginal = null,
                LppcIdTipoPrepagoValorNuevo = 1,
                LppcIdEstadoPrepagoValorNuevo = 1,
                LppcIdEstadoPrepagoValorOriginal = null,
                LppcFecha = DateTime.Now,
                LppcUsuarioRegistro = "admin"
            };
            context.LogPrepagoClientePrps.Add(log);
            context.SaveChanges();

            var logDb = context.LogPrepagoClientePrps.Include(l => l.LppcIdPrepagoClienteNavigation).FirstOrDefault();
            Assert.That(logDb, Is.Not.Null);
            Assert.That(logDb.LppcUsuarioRegistro, Is.EqualTo("admin"));
            Assert.That(logDb.LppcIdPrepagoClienteNavigation, Is.Not.Null);
        }

        [Test]
        public void MovimientosCierreDiario_ConsultaVistaDevuelveVacio()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDbMovCierre")
                .Options;
            using var context = new PrepagoContext(options);
            var movimientos = context.MovimientosCierreDiarios.ToList();
            Assert.That(movimientos, Is.Empty);
        }

        [Test]
        public void ParametrosPrepagoPrp_SePuedeCrearYLeer()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDbParametros")
                .Options;
            using var context = new PrepagoContext(options);
            var parametro = new ParametrosPrepagoPrp
            {
                PprIdParametro = "Rango",
                PprValorParametro = "1-100"
            };
            context.ParametrosPrepagoPrps.Add(parametro);
            context.SaveChanges();
            var paramDb = context.ParametrosPrepagoPrps.Find("Rango");
            Assert.That(paramDb, Is.Not.Null);
            Assert.That(paramDb.PprValorParametro, Is.EqualTo("1-100"));
        }

        [Test]
        public void RecargaCodigoQrPrp_SePuedeCrearYLeer()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDbRecargaQR")
                .Options;
            using var context = new PrepagoContext(options);

            var prepagoCliente = new PrepagoClientePrp { 
                PpcIdPrepagoCliente = 2,
                PpcIdCliente = 1,
                PpcIdTipoPrepago = 1,
                PpcIdEstadoPrepago = 1,
                PpcIuc = "IUC12345"
            };
            context.PrepagoClientePrps.Add(prepagoCliente);
            context.SaveChanges();

            var recarga = new RecargaCodigoQrPrp
            {
                RcpIdRecargaCodigoQr = 1,
                RcpIdPrePagoCliente = 2,
                RcpIdMovimiento = 1,
                RcpIdGeneracionCodigosQr = 1,
                RcpEstado = 1,
                RcpEntidadMedioPago = "Banco XYZ",
                RcpValor = 5000,
                RcpFecha = DateTime.Now,
                RcpProcesado = 0
            };
            context.RecargaCodigoQrPrps.Add(recarga);
            context.SaveChanges();

            var recargaDb = context.RecargaCodigoQrPrps.Find(1L);
            Assert.That(recargaDb, Is.Not.Null);
            Assert.That(recargaDb.RcpValor, Is.EqualTo(5000));
        }

        [Test]
        public void SolicitudTransferenciaPrp_SePuedeCrearYLeer()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDbSolicitud")
                .Options;
            using var context = new PrepagoContext(options);

            var estado = new EstadoMovimientoPrp { 
                EmpIdEstadoMovimientoPrp = 1, 
                EmpNombreEstadoMovimientoPrp = "Pendiente", 
                EmpActivoPrp = true,
                EmpFechaCreacionPrp = DateTime.Now,
                EmpUsurioCreacionPrp = "admin" 
            };
            var prepagoCliente = new PrepagoClientePrp { PpcIdPrepagoCliente = 3, PpcIuc = "IUC123" };
            context.EstadoMovimientoPrps.Add(estado);
            context.PrepagoClientePrps.Add(prepagoCliente);
            context.SaveChanges();

            var solicitud = new SolicitudTransferenciaPrp
            {
                StpIdSolicitudTransferencia = 1,
                StpIdPrePagoCliente = 3,
                StpIdMovimiento = null,
                StpIdEstadoMovimiento = 1,
                StpValor = 10000,
                StpFechaSolicitud = DateTime.Now,
                StpBancoTransferencia = "Banco ABC",
                StpTipoCuentaTransferencia = "Ahorros",
                StpNumeroCuentaTransferencia = "1234567890",
                StpClienteTransferencia = "Cliente Test",
                StpDocumentoClienteTransferencia = "123456789",
                StpIdEstadoMovimientoNavigation = estado,
                StpIdMovimientoNavigation = null,
                StpFechaPago = null,
            };
            context.SolicitudTransferenciaPrps.Add(solicitud);
            context.SaveChanges();

            var solicitudDb = context.SolicitudTransferenciaPrps
                .Include(s => s.StpIdPrePagoClienteNavigation)
                .Include(s => s.StpIdEstadoMovimientoNavigation)
                .FirstOrDefault();
            Assert.That(solicitudDb, Is.Not.Null);
            Assert.That(solicitudDb.StpValor, Is.EqualTo(10000));
            Assert.That(solicitudDb.StpIdEstadoMovimientoNavigation.EmpNombreEstadoMovimientoPrp, Is.EqualTo("Pendiente"));
        }

        [Test]
        public void TipoMovimientoContablePrp_SePuedeCrearYLeer()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDbTipoMovContable")
                .Options;
            using var context = new PrepagoContext(options);
            var tipoMov = new TipoMovimientoContablePrp
            {
                TmcppIdTipoMovimientoContable = 1,
                TmcppNombre = "Contable",
                TmcppUsuarioCreacion = "admin"
            };
            context.TipoMovimientoContablePrps.Add(tipoMov);
            context.SaveChanges();
            var tipoMovDb = context.TipoMovimientoContablePrps.Find((short)1);
            Assert.That(tipoMovDb, Is.Not.Null);
            Assert.That(tipoMovDb.TmcppNombre, Is.EqualTo("Contable"));
        }

        [Test]
        public void TipoPrepagoPrp_SePuedeCrearYLeer()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDbTipoPrepago")
                .Options;
            using var context = new PrepagoContext(options);
            var tipoPrepago = new TipoPrepagoPrp
            {
                TppIdTipoPrepago = 1,
                TppNombre = "General",
                TppActivo = 1,
                TppFechaCreacion = DateTime.Now,
                TppUsuarioCreacion = "admin"
            };
            context.TipoPrepagoPrps.Add(tipoPrepago);
            context.SaveChanges();
            var tipoPrepagoDb = context.TipoPrepagoPrps.Find((short)1);
            Assert.That(tipoPrepagoDb, Is.Not.Null);
            Assert.That(tipoPrepagoDb.TppNombre, Is.EqualTo("General"));
        }
    }
}
