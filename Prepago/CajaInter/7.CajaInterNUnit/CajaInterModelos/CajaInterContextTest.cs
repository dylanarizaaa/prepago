using _2.CajaInterContratosDatos.ModelosPrepago;
using _2.CajaInterContratosDatos.ModelosPrepago.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7.CajaInterNUnit.CajaInterModelos
{
    public class CajaInterContextTest
    {
        private DbContextOptions<PrepagoContext> _options;

        [SetUp]
        public void Setup()
        {
            _options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: "PrepagoTestDb")
                .Options;
        }

        [Test]
        public void Constructor_SinParametros_CreaInstancia()
        {
            var context = new PrepagoContext();
            Assert.That(context, Is.Not.Null);
        }

        [Test]
        public void Constructor_ConOpciones_CreaInstancia()
        {
            var context = new PrepagoContext(_options);
            Assert.That(context, Is.Not.Null);
        }

        [Test]
        public void DbSets_EstanInicializados()
        {
            using var context = new PrepagoContext(_options);
            Assert.That(context.ClientePrps, Is.Not.Null);
            Assert.That(context.EstadoMovimientoPrps, Is.Not.Null);
            Assert.That(context.HistorialDescargaPrps, Is.Not.Null);
            Assert.That(context.MovimientoCajaInterpayPrps, Is.Not.Null);
            Assert.That(context.PrepagoClientePrps, Is.Not.Null);
            Assert.That(context.SolicitudTransferenciaPrps, Is.Not.Null);
            Assert.That(context.TipoMovimientoPrps, Is.Not.Null);
        }

        [Test]
        public void OnModelCreating_ConfiguraModeloSinErrores()
        {
            using var context = new PrepagoContext(_options);
            var modelBuilder = new ModelBuilder();
            Assert.That(() =>
            {
                var method = typeof(PrepagoContext).GetMethod("OnModelCreating", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                method.Invoke(context, new object[] { modelBuilder });
            }, Throws.Nothing);
        }

        [Test]
        public void AgregarYLeerClientePrp()
        {
            using (var context = new PrepagoContext(_options))
            {
                var cliente = new ClientePrp
                {
                    CppIdCliente = 1,
                    CppPrimerNombre = "Juan",
                    CppSegundoNombre = "Carlos",
                    CppPrimerApellido = "Perez",
                    CppSegundoApellido = "Gomez",
                    CppIdTipoDocumento = "CC",
                    CppNumeroDocumento = "123456789",
                    CppNumeroCelular = "3001234567",
                    CppCorreoElectronico = "correo@gmail.com",
                    CppUsuarioCreacion = "testuser",
                    CppUsuarioModificacion = "testuser",
                    CppFechaModificacion = DateTime.Now,
                };
                context.ClientePrps.Add(cliente);
                context.SaveChanges();
            }
            using (var context = new PrepagoContext(_options))
            {
                var clienteLeido = context.ClientePrps.FirstOrDefault();
                Assert.That(clienteLeido, Is.Not.Null);
            }
        }

        [Test]
        public void AgregarYLeerTipoMovimientoPrp()
        {
            using (var context = new PrepagoContext(_options))
            {
                var tipoMovimiento = new TipoMovimientoPrp
                {
                    TmppIdTipoMovimiento = 1,
                    TmppNombre = "Deposito",
                    TmppDescripcion = "Deposito de dinero",
                    TmppGrupo = "Depositos",
                    TmppActivo = 1,
                    TmppIdTipoMovimientoContable = 1,
                    TmppIdTipoMovimientoCajaInterPay = 1,
                    TmppFechaCreacion = DateTime.Now,
                    TmppUsuarioCreacion = "testuser"
                };
                context.TipoMovimientoPrps.Add(tipoMovimiento);
                context.SaveChanges();
            }
            using (var context = new PrepagoContext(_options))
            {
                var tipoMovimientoLeido = context.TipoMovimientoPrps.FirstOrDefault();
                Assert.That(tipoMovimientoLeido, Is.Not.Null);
                Assert.That(tipoMovimientoLeido.TmppIdTipoMovimientoCajaInterPay, Is.EqualTo(1));
            }
        }

        [Test]
        public void AgregarYLeerEstadoMovimientoPrp()
        {
            using (var context = new PrepagoContext(_options))
            {
                var estado = new EstadoMovimientoPrp
                {
                    EmpIdEstadoMovimientoPrp = 1,
                    EmpNombreEstadoMovimientoPrp = "Aprobado",
                    EmpActivoPrp = true,
                    EmpFechaCreacionPrp = DateTime.Now,
                    EmpUsurioCreacionPrp = "testuser",
                };
                context.EstadoMovimientoPrps.Add(estado);
                context.SaveChanges();
            }
            using (var context = new PrepagoContext(_options))
            {
                var estadoLeido = context.EstadoMovimientoPrps.FirstOrDefault();
                Assert.That(estadoLeido, Is.Not.Null);
                Assert.That(estadoLeido.EmpNombreEstadoMovimientoPrp, Is.EqualTo("Aprobado"));
            }
        }

        [Test]
        public void AgregarYLeerPrepagoClientePrp()
        {
            using (var context = new PrepagoContext(_options))
            {
                var cliente = new ClientePrp
                {
                    CppIdCliente = 2,
                    CppPrimerNombre = "Ana",
                    CppPrimerApellido = "López",
                    CppIdTipoDocumento = "CC",
                    CppNumeroDocumento = "987654321",
                    CppUsuarioCreacion = "testuser"
                };
                context.ClientePrps.Add(cliente);
                context.SaveChanges();

                var prepago = new PrepagoClientePrp
                {
                    PpcIdPrepagoCliente = 1,
                    PpcIdCliente = 2,
                    PpcIdTipoPrepago = 1,
                    PpcIdEstadoPrepago = 1,
                    PpcIuc = "testuser"
                };
                context.PrepagoClientePrps.Add(prepago);
                context.SaveChanges();
            }
            using (var context = new PrepagoContext(_options))
            {
                var prepagoLeido = context.PrepagoClientePrps.FirstOrDefault();
                Assert.That(prepagoLeido, Is.Not.Null);
                Assert.That(prepagoLeido.PpcIdCliente, Is.EqualTo(2));
            }
        }

        [Test]
        public void Relacion_PrepagoClientePrp_ClientePrp()
        {
            using (var context = new PrepagoContext(_options))
            {
                var cliente = new ClientePrp
                {
                    CppIdCliente = 3,
                    CppPrimerNombre = "Luis",
                    CppPrimerApellido = "Martínez",
                    CppIdTipoDocumento = "CC",
                    CppNumeroDocumento = "555555555",
                    CppUsuarioCreacion = "testuser"
                };
                context.ClientePrps.Add(cliente);
                context.SaveChanges();

                var prepago = new PrepagoClientePrp
                {
                    PpcIdPrepagoCliente = 2,
                    PpcIdCliente = 3,
                    PpcIdTipoPrepago = 1,
                    PpcIdEstadoPrepago = 1,
                    PpcIuc = "testuser"
                };
                context.PrepagoClientePrps.Add(prepago);
                context.SaveChanges();
            }
            using (var context = new PrepagoContext(_options))
            {
                var prepagoLeido = context.PrepagoClientePrps.Include(p => p.PpcIdClienteNavigation).FirstOrDefault(p => p.PpcIdPrepagoCliente == 2);
                Assert.That(prepagoLeido, Is.Not.Null);
                Assert.That(prepagoLeido.PpcIdClienteNavigation, Is.Not.Null);
                Assert.That(prepagoLeido.PpcIdClienteNavigation.CppPrimerNombre, Is.EqualTo("Luis"));
            }
        }
    }
}

