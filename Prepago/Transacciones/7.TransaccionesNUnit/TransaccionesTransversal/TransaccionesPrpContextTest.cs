using _2.TransaccionesContratosDatos.ModelosPrepago;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7.TransaccionesNUnit.TransaccionesTransversal
{
    public class TransaccionesPrpContextTest
    {
        private PrepagoContext _context;
        private DbContextOptions<PrepagoContext> _options;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            _context = new PrepagoContext(options);
        }

        [Test]
        public void PuedeAgregarYLeer_ClientePrp()
        {
            var cliente = new ClientePrp
            {
                CppIdCliente = 1,
                CppPrimerNombre = "Juan",
                CppSegundoNombre = "Carlos",
                CppPrimerApellido = "Pérez",
                CppSegundoApellido = "Gómez",
                CppIdTipoDocumento = "CC",
                CppNumeroDocumento = "123456",
                CppNumeroCelular = "3001234567",
                CppCorreoElectronico = "correo@correo.com",
                CppFechaCreacion = DateTime.Now,
                CppUsuarioCreacion = "admin",
                CppUsuarioModificacion = "admin2",
                CppFechaModificacion = DateTime.Now
            };
            _context.ClientePrps.Add(cliente);
            _context.SaveChanges();

            var result = _context.ClientePrps.FirstOrDefault(x => x.CppIdCliente == 1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.CppPrimerNombre, Is.EqualTo("Juan"));
        }

      

        [Test]
        public void PuedeAgregarYLeer_PrepagoClientePrp()
        {
            var prepago = new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 1,
                PpcIdCliente = 1,
                PpcIdTipoPrepago = 2,
                PpcIdEstadoPrepago = 1,
                PpcIuc = "IUC123"
            };
            _context.PrepagoClientePrps.Add(prepago);
            _context.SaveChanges();

            var result = _context.PrepagoClientePrps.FirstOrDefault(x => x.PpcIdPrepagoCliente == 1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.PpcIuc, Is.EqualTo("IUC123"));
        }

        [Test]
        public void PuedeAgregarYLeer_MovimientoPrp()
        {
            var movimiento = new MovimientoPrp
            {
                MppIdMovimiento = 1,
                MppIdPrePagoCliente = 1,
                MppIdTipoMovimiento = 2,
                MppValor = 1000,
                MppDescripcion = "Pago",
                MppDescripcionCorta = "Pago",
                MppDetallePago = "Detalle",
                MppFecha = DateTime.Now,
                MppUsuarioCreacion = "admin"
            };
            _context.MovimientoPrps.Add(movimiento);
            _context.SaveChanges();

            var result = _context.MovimientoPrps.FirstOrDefault(x => x.MppIdMovimiento == 1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.MppValor, Is.EqualTo(1000));
        }

        [Test]
        public void PuedeAgregarYLeer_ParametrosPrepagoPrp()
        {
            var parametro = new ParametrosPrepagoPrp
            {
                PprIdParametro = "Rango",
                PprValorParametro = "1-100",
                PprDescripcion = "Rango de valores",
                PprFecha = DateTime.Now,
                PprUsuarioCreacion = "admin"
            };
            _context.ParametrosPrepagoPrps.Add(parametro);
            _context.SaveChanges();

            var result = _context.ParametrosPrepagoPrps.FirstOrDefault(x => x.PprIdParametro == "Rango");
            Assert.That(result, Is.Not.Null);
            Assert.That(result.PprValorParametro, Is.EqualTo("1-100"));
        }

        [Test]
        public void PuedeAgregarYLeer_MovimientoCajaInterpayPrp()
        {
            var caja = new MovimientoCajaInterpayPrp
            {
                MciIdMovimientoCaja = 1,
                MciIdMovimiento = 1,
                MciIdPrepagoCliente = 1,
                MciIdTipoMovimiento = 2,
                MciValorIngreso = 500,
                MciValorEgreso = 0,
                MciFecha = DateTime.Now,
                MciUsuarioCreacion = "admin"
            };
            _context.MovimientoCajaInterpayPrps.Add(caja);
            _context.SaveChanges();

            var result = _context.MovimientoCajaInterpayPrps.FirstOrDefault(x => x.MciIdMovimientoCaja == 1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.MciValorIngreso, Is.EqualTo(500));
        }

        [Test]
        public void PuedeAgregarYLeer_CargaArchivosPrp()
        {
            var archivo = new CargaArchivosPrp
            {
                CapId = 1,
                CapDescripcion = "Archivo",
                CapEstadoCarga = 1,
                CapFechaCreacion = DateTime.Now,
                CapHasArchivo = "hash",
                CapTipoArchivo = "txt",
                CapUsuarioCreacion = "admin"
            };
            _context.CargaArchivosPrps.Add(archivo);
            _context.SaveChanges();

            var result = _context.CargaArchivosPrps.FirstOrDefault(x => x.CapId == 1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.CapDescripcion, Is.EqualTo("Archivo"));
        }

        [Test]
        public void PuedeAgregarYLeer_LogPrepagoClientePrp()
        {
            var log = new LogPrepagoClientePrp
            {
                LppcIdLogPrepagoCliente = 1,
                LppcIdPrepagoCliente = 1,
                LppcIdTipoPrepagoValorOriginal = 1,
                LppcIdTipoPrepagoValorNuevo = 2,
                LppcIdEstadoPrepagoValorOriginal = 1,
                LppcIdEstadoPrepagoValorNuevo = 2,
                LppcFecha = DateTime.Now,
                LppcUsuarioRegistro = "admin"
            };
            _context.LogPrepagoClientePrps.Add(log);
            _context.SaveChanges();

            var result = _context.LogPrepagoClientePrps.FirstOrDefault(x => x.LppcIdLogPrepagoCliente == 1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.LppcIdTipoPrepagoValorNuevo, Is.EqualTo(2));
        }

        [Test]
        public void PuedeAgregarYLeer_RecargaCodigoQrPrp()
        {
            var recarga = new RecargaCodigoQrPrp
            {
                RcpIdRecargaCodigoQr = 1,
                RcpIdPrePagoCliente = 1,
                RcpEntidadMedioPago = "Banco",
                RcpEstado = 1,
                RcpFecha = DateTime.Now,
                RcpIdGeneracionCodigosQr = 1,
                RcpIdMovimiento = 1,
                RcpProcesado = 1,
                RcpValor = 1000
            };
            _context.RecargaCodigoQrPrps.Add(recarga);
            _context.SaveChanges();

            var result = _context.RecargaCodigoQrPrps.FirstOrDefault(x => x.RcpIdRecargaCodigoQr == 1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.RcpValor, Is.EqualTo(1000));
        }

        [Test]
        public void PuedeAgregarYLeer_SolicitudTransferenciaPrp()
        {
            var solicitud = new SolicitudTransferenciaPrp
            {
                StpIdSolicitudTransferencia = 1,
                StpBancoTransferencia = "Banco",
                StpClienteTransferencia = "Cliente",
                StpDocumentoClienteTransferencia = "123",
                StpFechaPago = DateTime.Now,
                StpFechaSolicitud = DateTime.Now,
                StpIdEstadoMovimiento = 1,
                StpIdMovimiento = 1,
                StpIdPrePagoCliente = 1,
                StpIdSolicitudCpx = "CPX1",
                StpNumeroCuentaTransferencia = "Cuenta",
                StpTipoCuentaTransferencia = "Ahorros",
                StpValor = 5000
            };
            _context.SolicitudTransferenciaPrps.Add(solicitud);
            _context.SaveChanges();

            var result = _context.SolicitudTransferenciaPrps.FirstOrDefault(x => x.StpIdSolicitudTransferencia == 1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StpValor, Is.EqualTo(5000));
        }

        [Test]
        public void PuedeAgregarYLeer_TipoDocumentoPrp()
        {
            var tipoDoc = new TipoDocumentoPrp
            {
                TdppIdTipoDocumento = "CC",
                TdppActivo = 1,
                TdppDescripcion = "Cédula",
                TdppFechaCreacion = DateTime.Now,
                TdppUsuarioCreacion = "admin"
            };
            _context.TipoDocumentoPrps.Add(tipoDoc);
            _context.SaveChanges();

            var result = _context.TipoDocumentoPrps.FirstOrDefault(x => x.TdppIdTipoDocumento == "CC");
            Assert.That(result, Is.Not.Null);
            Assert.That(result.TdppDescripcion, Is.EqualTo("Cédula"));
        }

        [Test]
        public void PuedeAgregarYLeer_TipoMovimientoPrp()
        {
            var tipoMov = new TipoMovimientoPrp
            {
                TmppIdTipoMovimiento = 1,
                TmppNombre = "Recarga",
                TmppDescripcion = "Recarga saldo",
                TmppActivo = 1,
                TmppFechaCreacion = DateTime.Now,
                TmppGrupo = "Grupo1",
                TmppIdTipoMovimientoCajaInterPay = 1,
                TmppIdTipoMovimientoContable = 1,
                TmppUsuarioCreacion = "admin"
            };
            _context.TipoMovimientoPrps.Add(tipoMov);
            _context.SaveChanges();

            var result = _context.TipoMovimientoPrps.FirstOrDefault(x => x.TmppIdTipoMovimiento == 1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.TmppNombre, Is.EqualTo("Recarga"));
        }

        [Test]
        public void PuedeAgregarYLeer_TipoPrepagoPrp()
        {
            var tipoPrepago = new TipoPrepagoPrp
            {
                TppIdTipoPrepago = 1,
                TppNombre = "Prepago",
                TppActivo = 1,
                TppFechaCreacion = DateTime.Now,
                TppUsuarioCreacion = "admin"
            };
            _context.TipoPrepagoPrps.Add(tipoPrepago);
            _context.SaveChanges();

            var result = _context.TipoPrepagoPrps.FirstOrDefault(x => x.TppIdTipoPrepago == 1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.TppNombre, Is.EqualTo("Prepago"));
        }

        [Test]
        public void PuedeAgregarYLeer_DetalleMovimientosPorCuentum()
        {
            // DetalleMovimientosPorCuentum es una vista (entidad sin clave): solo lectura, no se puede Add.
            // Verificamos que el DbSet está configurado y es consultable.
            var lista = _context.DetalleMovimientosPorCuenta.ToList();
            Assert.That(lista, Is.Not.Null);
            // En InMemory la vista no tiene datos; solo comprobamos que la consulta no falla.
        }

        [Test]
        public void PuedeAgregarYLeer_EstadoMovimientoPrp()
        {
            var estado = new EstadoMovimientoPrp
            {
                EmpIdEstadoMovimientoPrp = 1,
                EmpNombreEstadoMovimientoPrp = "Aprobado",
                EmpFechaCreacionPrp = DateTime.Now,
                EmpUsurioCreacionPrp = "test"
            };
            _context.EstadoMovimientoPrps.Add(estado);
            _context.SaveChanges();

            var result = _context.EstadoMovimientoPrps.FirstOrDefault(x => x.EmpIdEstadoMovimientoPrp == 1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.EmpNombreEstadoMovimientoPrp, Is.EqualTo("Aprobado"));
        }

        [Test]
        public void PuedeAgregarYLeer_EstadoPrepagoPrp()
        {
            var estado = new EstadoPrepagoPrp
            {
                EppIdEstadoPrepago = 1,
                EppNombre = "Activo",
                EppActivo = 1,
                EppFechaCreacion = DateTime.Now,
                EppUsuarioCreacion = "test"
            };
            _context.EstadoPrepagoPrps.Add(estado);
            _context.SaveChanges();

            var result = _context.EstadoPrepagoPrps.FirstOrDefault(x => x.EppIdEstadoPrepago == 1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.EppIdEstadoPrepago, Is.EqualTo(1));
        }

        [Test]
        public void PuedeAgregarYLeer_LogMovimientoPrp()
        {
            var log = new LogPrepagoClientePrp
            {
                LppcIdLogPrepagoCliente = 1,
                LppcIdPrepagoCliente = 1,
                LppcIdTipoPrepagoValorOriginal = 1,
                LppcIdTipoPrepagoValorNuevo = 2,
                LppcIdEstadoPrepagoValorOriginal = 1,
                LppcIdEstadoPrepagoValorNuevo = 2,
                LppcFecha = DateTime.Now,
                LppcUsuarioRegistro = "admin"
            };
            _context.LogPrepagoClientePrps.Add(log);
            _context.SaveChanges();

            var result = _context.LogPrepagoClientePrps.FirstOrDefault(x => x.LppcIdLogPrepagoCliente == 1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.LppcIdTipoPrepagoValorNuevo, Is.EqualTo(2));
        }

        //[Test]
        //public void PuedeAgregarYLeer_MovimientosCierreDiario()
        //{
        //    var cierre = new MovimientosCierreDiario
        //    {
        //        FechaMovimientos = DateTime.Today,
        //        MppFranquiciaAprobacion = "VISA",
        //        MppIdTipoMovimiento = 1,
        //        MppNumeroAprobacion = "APRO123",
        //        TmppNombre = "Recarga",
        //        ValorTotal = 10000
        //    };
        //    _context.MovimientosCierreDiarios.Add(cierre);
        //    _context.SaveChanges();

        //    var result = _context.MovimientosCierreDiarios.FirstOrDefault(x => x.MppNumeroAprobacion == "APRO123");
        //    Assert.That(result, Is.Not.Null);
        //    Assert.That(result.ValorTotal, Is.EqualTo(10000));
        //}

        [Test]
        public void PuedeAgregarYLeer_PreciosRecargaQrPrp()
        {
            var precio = new PreciosRecargaQrPrp
            {
                PrpIdPrecioRecargaQr = 1,
                PrpPrecioRecargaQr = 2500
            };
            _context.PreciosRecargaQrPrps.Add(precio);
            _context.SaveChanges();

            var result = _context.PreciosRecargaQrPrps.FirstOrDefault(x => x.PrpIdPrecioRecargaQr == 1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.PrpPrecioRecargaQr, Is.EqualTo(2500));
        }

        [Test]
        public void PuedeAgregarYLeer_CodigoTransaccionalPrepagoPrp()
        {
            // Primero necesitamos un PrepagoCliente relacionado
            var prepagoCliente = new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 100,
                PpcIdCliente = 100,
                PpcIdTipoPrepago = 1,
                PpcIdEstadoPrepago = 1,
                PpcIuc = "IUC100"
            };
            _context.PrepagoClientePrps.Add(prepagoCliente);
            _context.SaveChanges();

            var codigo = new CodigoTransaccionalPrepagoPrp
            {
                CtpIdCodigo = 1,
                CtpIdPrePagoCliente = 100,
                CtpCodigoConfirmacionTransaccional = "ABC123",
                CtpCodigoConfirmacionValidado = true,
                CtpFechaGeneracionCodigoTransaccional = DateTime.Now,
                CtpUsuarioCreacion = "admin"
            };
            _context.CodigoTransaccionalPrepagoPrps.Add(codigo);
            _context.SaveChanges();

            var result = _context.CodigoTransaccionalPrepagoPrps
                .Include(c => c.CtpIdPrePagoClienteNavigation)
                .FirstOrDefault(x => x.CtpIdCodigo == 1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.CtpCodigoConfirmacionTransaccional, Is.EqualTo("ABC123"));
            Assert.That(result.CtpIdPrePagoClienteNavigation.PpcIuc, Is.EqualTo("IUC100"));
        }

        [Test]
        public void PuedeAgregarYLeer_DetalleCliente()
        {
            // DetalleCliente es una vista, así que probamos que se puede consultar
            var result = _context.DetalleClientes.ToList();
            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void PuedeAgregarYLeer_LogIntegracionNovasoftPrp()
        {
            // Primero necesitamos una SolicitudTransferencia relacionada
            var solicitud = new SolicitudTransferenciaPrp
            {
                StpIdSolicitudTransferencia = 100,
                StpIdPrePagoCliente = 1,
                StpIdEstadoMovimiento = 1,
                StpValor = 5000
            };
            _context.SolicitudTransferenciaPrps.Add(solicitud);
            _context.SaveChanges();

            var log = new LogIntegracionNovasoftPrp
            {
                LnpIdLogIntegracionNovasoft = 1,
                LnpIdSolicitudTransferencia = 100,
                LnpTipoPeticion = "Consulta",
                LnpStatusCode = 200,
                LnpFechaTransaccion = DateTime.Now,
                LnpRequest = "{}",
                LnpResponse = "{}"
            };
            _context.LogIntegracionNovasoftPrps.Add(log);
            _context.SaveChanges();

            var result = _context.LogIntegracionNovasoftPrps
                .Include(l => l.LnpIdSolicitudTransferenciaNavigation)
                .FirstOrDefault(x => x.LnpIdLogIntegracionNovasoft == 1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.LnpTipoPeticion, Is.EqualTo("Consulta"));
            Assert.That(result.LnpIdSolicitudTransferenciaNavigation.StpValor, Is.EqualTo(5000));
        }

        [Test]
        public void PuedeAgregarYLeer_MovimientosPorCuentum()
        {
            // MovimientosPorCuentum es una vista, así que probamos que se puede consultar
            var result = _context.MovimientosPorCuenta.ToList();
            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void PuedeAgregarYLeer_TipoMovimientoContablePrp()
        {
            var tipoMovContable = new TipoMovimientoContablePrp
            {
                TmcppIdTipoMovimientoContable = 1,
                TmcppNombre = "Contable1",
                TmcppFechaCreacion = DateTime.Now,
                TmcppUsuarioCreacion = "admin"
            };
            _context.TipoMovimientoContablePrps.Add(tipoMovContable);
            _context.SaveChanges();

            var result = _context.TipoMovimientoContablePrps.FirstOrDefault(x => x.TmcppIdTipoMovimientoContable == 1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.TmcppNombre, Is.EqualTo("Contable1"));
        }

        [Test]
        public void ClientePrp_TieneRelacionCon_TipoDocumentoPrp()
        {
            // Primero agregamos el TipoDocumento
            var tipoDoc = new TipoDocumentoPrp
            {
                TdppIdTipoDocumento = "TI",
                TdppDescripcion = "Tarjeta Identidad",
                TdppActivo = 1,
                TdppFechaCreacion = DateTime.Now,
                TdppUsuarioCreacion = "test"
            };
            _context.TipoDocumentoPrps.Add(tipoDoc);

            // Luego el Cliente que referencia el TipoDocumento
            var cliente = new ClientePrp
            {
                CppIdCliente = 1000,
                CppIdTipoDocumento = "TI",
                CppNumeroDocumento = "123456789",
                CppPrimerNombre = "Relacion",
                CppPrimerApellido = "Test",
                CppFechaCreacion = DateTime.Now,
                CppUsuarioCreacion = "test"
            };
            _context.ClientePrps.Add(cliente);
            _context.SaveChanges();

            var result = _context.ClientePrps
                .Include(c => c.CppIdTipoDocumentoNavigation)
                .FirstOrDefault(x => x.CppIdCliente == 1000);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.CppIdTipoDocumentoNavigation.TdppDescripcion, Is.EqualTo("Tarjeta Identidad"));
        }

        [Test]
        public void MovimientoPrp_TieneRelacionCon_TipoMovimientoPrp()
        {
            // Primero el TipoMovimiento
            var tipoMov = new TipoMovimientoPrp
            {
                TmppIdTipoMovimiento = 100,
                TmppNombre = "Test Movimiento",
                TmppDescripcion = "Descripción test",
                TmppGrupo = "GrupoTest",
                TmppActivo = 1,
                TmppFechaCreacion = DateTime.Now,
                TmppUsuarioCreacion = "test"
            };
            _context.TipoMovimientoPrps.Add(tipoMov);

            // Luego el Movimiento que lo referencia
            var movimiento = new MovimientoPrp
            {
                MppIdMovimiento = 1000,
                MppIdTipoMovimiento = 100,
                MppIdPrePagoCliente = 1,
                MppValor = 1000,
                MppFecha = DateTime.Now,
                MppDescripcion = "Descripción test",
                MppDescripcionCorta = "Desc. test",
                MppUsuarioCreacion = "test",
                MppIdAplicacion = 1
            };
            _context.MovimientoPrps.Add(movimiento);
            _context.SaveChanges();

            var result = _context.MovimientoPrps
                .Include(m => m.MppIdTipoMovimientoNavigation)
                .FirstOrDefault(x => x.MppIdMovimiento == 1000);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.MppIdTipoMovimientoNavigation.TmppNombre, Is.EqualTo("Test Movimiento"));
        }

        [Test]
        public void PrepagoClientePrp_TieneRelacionesCon_ClientePrp_Y_TipoPrepagoPrp()
        {
            // Primero el TipoDocumento (requerido por ClientePrp)
            var tipoDoc = new TipoDocumentoPrp
            {
                TdppIdTipoDocumento = "CC",
                TdppDescripcion = "Cédula",
                TdppActivo = 1,
                TdppFechaCreacion = DateTime.Now,
                TdppUsuarioCreacion = "test"
            };
            _context.TipoDocumentoPrps.Add(tipoDoc);

            // Luego los datos relacionados
            var cliente = new ClientePrp
            {
                CppIdCliente = 2000,
                CppPrimerNombre = "Cliente",
                CppPrimerApellido = "Test",
                CppIdTipoDocumento = "CC",
                CppNumeroDocumento = "123456789",
                CppFechaCreacion = DateTime.Now,
                CppUsuarioCreacion = "test"
            };
            var tipoPrepago = new TipoPrepagoPrp
            {
                TppIdTipoPrepago = 200,
                TppNombre = "Test Tipo",
                TppActivo = 1,
                TppFechaCreacion = DateTime.Now,
                TppUsuarioCreacion = "test"
            };
            var estadoPrepago = new EstadoPrepagoPrp
            {
                EppIdEstadoPrepago = 200,
                EppNombre = "Test Estado",
                EppActivo = 1,
                EppFechaCreacion = DateTime.Now,
                EppUsuarioCreacion = "test"
            };

            _context.ClientePrps.Add(cliente);
            _context.TipoPrepagoPrps.Add(tipoPrepago);
            _context.EstadoPrepagoPrps.Add(estadoPrepago);

            // Luego el PrepagoCliente que los referencia (asignar navegaciones para evitar stubs sin propiedades requeridas)
            var prepagoCliente = new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 2000,
                PpcIdCliente = 2000,
                PpcIdTipoPrepago = 200,
                PpcIdEstadoPrepago = 200,
                PpcIuc = "IUC2000",
                PpcIdClienteNavigation = cliente,
                PpcIdTipoPrepagoNavigation = tipoPrepago,
                PpcIdEstadoPrepagoNavigation = estadoPrepago
            };
            _context.PrepagoClientePrps.Add(prepagoCliente);
            _context.SaveChanges();

            var result = _context.PrepagoClientePrps
                .Include(p => p.PpcIdClienteNavigation)
                .Include(p => p.PpcIdTipoPrepagoNavigation)
                .Include(p => p.PpcIdEstadoPrepagoNavigation)
                .FirstOrDefault(x => x.PpcIdPrepagoCliente == 2000);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.PpcIdClienteNavigation.CppPrimerNombre, Is.EqualTo("Cliente"));
            Assert.That(result.PpcIdTipoPrepagoNavigation.TppNombre, Is.EqualTo("Test Tipo"));
        }

        [Test]
        public void PuedeActualizar_ClientePrp()
        {
            // TipoDocumento requerido por ClientePrp
            _context.TipoDocumentoPrps.Add(new TipoDocumentoPrp
            {
                TdppIdTipoDocumento = "CC",
                TdppDescripcion = "Cédula",
                TdppActivo = 1,
                TdppFechaCreacion = DateTime.Now,
                TdppUsuarioCreacion = "test"
            });

            // Agregar cliente
            var cliente = new ClientePrp
            {
                CppIdCliente = 3000,
                CppPrimerNombre = "Original",
                CppPrimerApellido = "Apellido",
                CppIdTipoDocumento = "CC",
                CppNumeroDocumento = "123456789",
                CppFechaCreacion = DateTime.Now,
                CppUsuarioCreacion = "test"
            };
            _context.ClientePrps.Add(cliente);
            _context.SaveChanges();

            // Modificar
            cliente.CppPrimerNombre = "Modificado";
            _context.SaveChanges();

            // Verificar
            var result = _context.ClientePrps.FirstOrDefault(x => x.CppIdCliente == 3000);
            Assert.That(result.CppPrimerNombre, Is.EqualTo("Modificado"));
        }

        [Test]
        public void PuedeEliminar_PrepagoClientePrp()
        {
            // Entidades requeridas por PrepagoClientePrp (FKs 1)
            _context.TipoDocumentoPrps.Add(new TipoDocumentoPrp
            {
                TdppIdTipoDocumento = "CC",
                TdppDescripcion = "Cédula",
                TdppActivo = 1,
                TdppFechaCreacion = DateTime.Now,
                TdppUsuarioCreacion = "test"
            });
            var cliente = new ClientePrp
            {
                CppIdCliente = 1,
                CppPrimerNombre = "X",
                CppPrimerApellido = "Y",
                CppIdTipoDocumento = "CC",
                CppNumeroDocumento = "123",
                CppFechaCreacion = DateTime.Now,
                CppUsuarioCreacion = "test"
            };
            var tipoPrepago = new TipoPrepagoPrp
            {
                TppIdTipoPrepago = 1,
                TppNombre = "Tipo",
                TppActivo = 1,
                TppFechaCreacion = DateTime.Now,
                TppUsuarioCreacion = "test"
            };
            var estadoPrepago = new EstadoPrepagoPrp
            {
                EppIdEstadoPrepago = 1,
                EppNombre = "Estado",
                EppActivo = 1,
                EppFechaCreacion = DateTime.Now,
                EppUsuarioCreacion = "test"
            };
            _context.ClientePrps.Add(cliente);
            _context.TipoPrepagoPrps.Add(tipoPrepago);
            _context.EstadoPrepagoPrps.Add(estadoPrepago);

            // Agregar
            var prepago = new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 3000,
                PpcIdCliente = 1,
                PpcIdTipoPrepago = 1,
                PpcIdEstadoPrepago = 1,
                PpcIuc = "IUC3000",
                PpcIdClienteNavigation = cliente,
                PpcIdTipoPrepagoNavigation = tipoPrepago,
                PpcIdEstadoPrepagoNavigation = estadoPrepago
            };
            _context.PrepagoClientePrps.Add(prepago);
            _context.SaveChanges();

            // Eliminar
            _context.PrepagoClientePrps.Remove(prepago);
            _context.SaveChanges();

            // Verificar
            var result = _context.PrepagoClientePrps.FirstOrDefault(x => x.PpcIdPrepagoCliente == 3000);
            Assert.That(result, Is.Null);
        }

        [Test]
        public void PuedeAgregar_MovimientoCompletoConRelaciones()
        {
            // 0. TipoDocumento (requerido por ClientePrp)
            _context.TipoDocumentoPrps.Add(new TipoDocumentoPrp
            {
                TdppIdTipoDocumento = "CC",
                TdppDescripcion = "Cédula",
                TdppActivo = 1,
                TdppFechaCreacion = DateTime.Now,
                TdppUsuarioCreacion = "test"
            });

            // 1. Crear cliente
            var cliente = new ClientePrp
            {
                CppIdCliente = 4000,
                CppPrimerNombre = "Completo",
                CppPrimerApellido = "Test",
                CppIdTipoDocumento = "CC",
                CppNumeroDocumento = "123456789",
                CppFechaCreacion = DateTime.Now,
                CppUsuarioCreacion = "test"
            };

            // TipoMovimientoContable (requerido por TipoMovimientoPrp)
            var tipoMovContable = new TipoMovimientoContablePrp
            {
                TmcppIdTipoMovimientoContable = 400,
                TmcppNombre = "Contable Test",
                TmcppFechaCreacion = DateTime.Now,
                TmcppUsuarioCreacion = "test"
            };
            _context.TipoMovimientoContablePrps.Add(tipoMovContable);

            // 2. Crear tipo de movimiento
            var tipoMov = new TipoMovimientoPrp
            {
                TmppIdTipoMovimiento = 400,
                TmppNombre = "Movimiento Completo",
                TmppDescripcion = "Descripción",
                TmppGrupo = "Grupo",
                TmppActivo = 1,
                TmppIdTipoMovimientoContable = 400,
                TmppIdTipoMovimientoCajaInterPay = 400,
                TmppFechaCreacion = DateTime.Now,
                TmppUsuarioCreacion = "test",
                TmppIdTipoMovimientoContableNavigation = tipoMovContable,
                TmppIdTipoMovimientoCajaInterPayNavigation = tipoMovContable
            };

            // TipoPrepago y EstadoPrepago (requeridos por PrepagoClientePrp)
            var tipoPrepago = new TipoPrepagoPrp
            {
                TppIdTipoPrepago = 1,
                TppNombre = "Tipo 1",
                TppActivo = 1,
                TppFechaCreacion = DateTime.Now,
                TppUsuarioCreacion = "test"
            };
            var estadoPrepago = new EstadoPrepagoPrp
            {
                EppIdEstadoPrepago = 1,
                EppNombre = "Estado 1",
                EppActivo = 1,
                EppFechaCreacion = DateTime.Now,
                EppUsuarioCreacion = "test"
            };
            _context.TipoPrepagoPrps.Add(tipoPrepago);
            _context.EstadoPrepagoPrps.Add(estadoPrepago);

            // 3. Crear prepago cliente
            var prepago = new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 4000,
                PpcIdCliente = 4000,
                PpcIdTipoPrepago = 1,
                PpcIdEstadoPrepago = 1,
                PpcIuc = "IUC4000",
                PpcIdClienteNavigation = cliente,
                PpcIdTipoPrepagoNavigation = tipoPrepago,
                PpcIdEstadoPrepagoNavigation = estadoPrepago
            };

            // 4. Crear movimiento
            var movimiento = new MovimientoPrp
            {
                MppIdMovimiento = 4000,
                MppIdPrePagoCliente = 4000,
                MppIdTipoMovimiento = 400,
                MppValor = 5000,
                MppFecha = DateTime.Now,
                MppDescripcion = "Movimiento completo",
                MppDescripcionCorta = "Mov. completo",
                MppUsuarioCreacion = "test",
                MppIdAplicacion = 1,
                MppIdPrePagoClienteNavigation = prepago,
                MppIdTipoMovimientoNavigation = tipoMov
            };

            // 5. Crear movimiento caja
            var caja = new MovimientoCajaInterpayPrp
            {
                MciIdMovimientoCaja = 4000,
                MciIdMovimiento = 4000,
                MciIdPrepagoCliente = 4000,
                MciIdTipoMovimiento = 400,
                MciValorIngreso = 5000,
                MciFecha = DateTime.Now,
                MciUsuarioCreacion = "test",
                MciIdMovimientoNavigation = movimiento,
                MciIdPrepagoClienteNavigation = prepago,
                MciIdTipoMovimientoNavigation = tipoMov
            };

            _context.ClientePrps.Add(cliente);
            _context.TipoMovimientoPrps.Add(tipoMov);
            _context.PrepagoClientePrps.Add(prepago);
            _context.MovimientoPrps.Add(movimiento);
            _context.MovimientoCajaInterpayPrps.Add(caja);
            _context.SaveChanges();

            // Verificar la cadena completa
            var result = _context.MovimientoCajaInterpayPrps
                .Include(m => m.MciIdMovimientoNavigation)
                .ThenInclude(m => m.MppIdPrePagoClienteNavigation)
                .ThenInclude(p => p.PpcIdClienteNavigation)
                .Include(m => m.MciIdTipoMovimientoNavigation)
                .FirstOrDefault(x => x.MciIdMovimientoCaja == 4000);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.MciIdMovimientoNavigation.MppValor, Is.EqualTo(5000));
            Assert.That(result.MciIdMovimientoNavigation.MppIdPrePagoClienteNavigation.PpcIdClienteNavigation.CppPrimerNombre, Is.EqualTo("Completo"));
            Assert.That(result.MciIdTipoMovimientoNavigation.TmppNombre, Is.EqualTo("Movimiento Completo"));
        }
    }
}
