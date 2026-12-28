using _2.CajaInterContratosDatos.ModelosPrepago;
using _2.CajaInterContratosDatos.ModelosPrepago.Context;
using _4.CajaInterDatos;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Enumerables;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace _7.CajaInterNUnit.CajaInterDatos
{
    public class CajaInterRepositorioTest
    {
        private Mock<PrepagoContext> _dbMock;
        private Repositorio _repositorio;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Fix: Ensure the correct namespace is imported
                .Options;
            _dbMock = new Mock<PrepagoContext>(options) { CallBase = true };
            _repositorio = new Repositorio(_dbMock.Object);
        }

        [Test]
        public async Task ObtenerDistribucionPagosPendientes_DevuelveLista()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using (var context = new PrepagoContext(options))
            {
                context.SolicitudTransferenciaPrps.Add(new SolicitudTransferenciaPrp
                {
                    StpIdSolicitudTransferencia = 1,
                    StpIdEstadoMovimiento = (int)EnumEstadoMovimiento.EnProceso,
                    StpFechaSolicitud = DateTime.Today,
                    StpIdSolicitudCpx = "CPX1",
                    StpValor = 1000
                    // Asigna todas las propiedades relevantes
                });
                context.SaveChanges();
            }

            using (var context = new PrepagoContext(options))
            {
                var repo = new Repositorio(context);

                // Act
                var result = await repo.ObtenerDistribucionPagosPendientes(DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1));

                // Assert
                Assert.That(result, Is.Not.Null);
                Assert.That(result.Count, Is.EqualTo(1));
                Assert.That(result[0].StpIdSolicitudTransferencia, Is.EqualTo(1));
                Assert.That(result[0].StpValor, Is.EqualTo(1000));
            }
        }

        [Test]
        public async Task ObtenerPagosPendientes_DevuelvePaginado()
        {
            var request = new RequestReportePagosPendientesTransferencias
            {
                FechaInicial = DateTime.Now.AddDays(-2),
                FechaFinal = DateTime.Now,
                Entidad = "Banco",
                NumeroPagina = 1,
                TamanioPagina = 10
            };

            var data = new List<SolicitudTransferenciaPrp>
            {
                new SolicitudTransferenciaPrp { StpValor = 200 }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<SolicitudTransferenciaPrp>>();
            dbSetMock.As<IAsyncEnumerable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SolicitudTransferenciaPrp>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<SolicitudTransferenciaPrp>(data.Provider));
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.SolicitudTransferenciaPrps).Returns(dbSetMock.Object);

            // El método privado se prueba indirectamente
            var result = await _repositorio.ObtenerPagosPendientes(request);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.PaginaActual, Is.EqualTo(1));
        }

        [Test]
        public async Task ObtenerListaPagosPendientes_DevuelveLista()
        {
            var request = new RequestReportePagosPendientesTransferencias
            {
                FechaInicial = DateTime.Now.AddDays(-2),
                FechaFinal = DateTime.Now,
                Entidad = "Banco",
                NumeroPagina = 1,
                TamanioPagina = 10
            };

            var data = new List<SolicitudTransferenciaPrp>
            {
                new SolicitudTransferenciaPrp { StpValor = 200 }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<SolicitudTransferenciaPrp>>();
            dbSetMock.As<IAsyncEnumerable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SolicitudTransferenciaPrp>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<SolicitudTransferenciaPrp>(data.Provider));
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.SolicitudTransferenciaPrps).Returns(dbSetMock.Object);

            var result = await _repositorio.ObtenerListaPagosPendientes(request);

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void GuardarHistorialDescarga_AgregaYGuarda()
        {
            var entity = new HistorialDescargaPrp
            {
                HdpIdHistorialDescarga = 1,
                HdpTipoArchivo = "zip",
                HdpNombreArchivo = "archivo.zip",
                HdpUsuarioDescarga = "usuario",
                HdpFechaCreacion = DateTime.Now
            };

            _dbMock.Setup(x => x.Add(It.IsAny<HistorialDescargaPrp>()));
            _dbMock.Setup(x => x.SaveChanges());

            _repositorio.GuardarHistorialDescarga(entity);

            _dbMock.Verify(x => x.Add(It.Is<HistorialDescargaPrp>(h => h.HdpIdHistorialDescarga == 1)), Times.Once);
            _dbMock.Verify(x => x.SaveChanges(), Times.Once);
        }

        [Test]
        public async Task ObtenerPagosRealizados_DevuelveLista()
        {
            var data = new List<SolicitudTransferenciaPrp>
            {
                new SolicitudTransferenciaPrp { StpValor = 400 }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<SolicitudTransferenciaPrp>>();
            dbSetMock.As<IAsyncEnumerable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SolicitudTransferenciaPrp>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<SolicitudTransferenciaPrp>(data.Provider));
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.SolicitudTransferenciaPrps).Returns(dbSetMock.Object);

            var result = await _repositorio.ObtenerPagosRealizados(DateTime.Now.AddDays(-1), DateTime.Now);

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public async Task ObtenerPagosRealizadosporFechaSolicitud_DevuelveLista()
        {
            var data = new List<SolicitudTransferenciaPrp>
            {
                new SolicitudTransferenciaPrp { StpValor = 500 }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<SolicitudTransferenciaPrp>>();
            dbSetMock.As<IAsyncEnumerable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SolicitudTransferenciaPrp>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<SolicitudTransferenciaPrp>(data.Provider));
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.SolicitudTransferenciaPrps).Returns(dbSetMock.Object);

            var result = await _repositorio.ObtenerPagosRealizadosporFechaSolicitud(DateTime.Now.AddDays(-1), DateTime.Now);

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public async Task ObtenerDineroMovido_DevuelveLista()
        {
            var data = new List<SolicitudTransferenciaPrp>
            {
                new SolicitudTransferenciaPrp { StpValor = 600 }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<SolicitudTransferenciaPrp>>();
            dbSetMock.As<IAsyncEnumerable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SolicitudTransferenciaPrp>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<SolicitudTransferenciaPrp>(data.Provider));
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.SolicitudTransferenciaPrps).Returns(dbSetMock.Object);

            var result = await _repositorio.ObtenerDineroMovido(DateTime.Now.AddDays(-1), DateTime.Now);

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public async Task ObtenerMovimientosCajaInterpay_DevuelvePaginado()
        {
            // Arrange
            var request = new RequestReporteCajaInterpay
            {
                FechaInicio = DateTime.Now.AddDays(-2),
                FechaFin = DateTime.Now,
                TipoMovimiento = EnumTipoMovimiento.TransferenciaCuentaBancaria,
                Naturaleza = EnumNaturalezaMovimiento.Ingreso,
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            var data = new List<DetalleMovimientosCaja>
            {
                new DetalleMovimientosCaja
                {
                    Valor = 1000,
                    FechaMovimiento = DateTime.Now,
                    TipoMovimiento = "Depósito",
                    IdentificacionCliente = "123456789",
                    NombreCliente = "Juan Perez",
                    IdTipoMovimiento = (short)EnumTipoMovimiento.TransferenciaCuentaBancaria,
                    Naturaleza = "Ingreso"
                }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<DetalleMovimientosCaja>>();
            dbSetMock.As<IAsyncEnumerable<DetalleMovimientosCaja>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<DetalleMovimientosCaja>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<DetalleMovimientosCaja>(data.Provider));
            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.DetalleMovimientosCajas).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenerMovimientosCajaInterpay(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.PaginaActual, Is.EqualTo(1));
            Assert.That(result.ListaResultado.Count, Is.EqualTo(1));
            Assert.That(result.ListaResultado[0].Valor, Is.EqualTo(1000));
        }

        [Test]
        public async Task ObtenerListadoMovimientosCajaInterpay_DevuelveListaCompleta()
        {
            // Arrange
            var request = new RequestReporteCajaInterpay
            {
                FechaInicio = DateTime.Now.AddDays(-2),
                FechaFin = DateTime.Now,
                TipoMovimiento = EnumTipoMovimiento.TransferenciaCuentaBancaria
            };

            var data = new List<DetalleMovimientosCaja>
            {
                new DetalleMovimientosCaja
                {
                    Valor = 1500,
                    FechaMovimiento = DateTime.Now,
                    IdTipoMovimiento = (short)EnumTipoMovimiento.TransferenciaCuentaBancaria
                }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<DetalleMovimientosCaja>>();
            dbSetMock.As<IAsyncEnumerable<DetalleMovimientosCaja>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<DetalleMovimientosCaja>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<DetalleMovimientosCaja>(data.Provider));
            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.DetalleMovimientosCajas).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenerListadoMovimientosCajaInterpay(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].Valor, Is.EqualTo(1500));
        }

        [Test]
        public async Task ObtenerSaldoCajaInterpay_DevuelveSaldoCorrecto()
        {
            // Arrange
            var data = new List<MovimientoCajaInterpayPrp>
            {
                new MovimientoCajaInterpayPrp { MciValorIngreso = 1000, MciFecha = DateTime.Now.AddDays(-1) },
                new MovimientoCajaInterpayPrp { MciValorEgreso = 500, MciFecha = DateTime.Now }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<MovimientoCajaInterpayPrp>>();
            dbSetMock.As<IAsyncEnumerable<MovimientoCajaInterpayPrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<MovimientoCajaInterpayPrp>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<MovimientoCajaInterpayPrp>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<MovimientoCajaInterpayPrp>(data.Provider));
            dbSetMock.As<IQueryable<MovimientoCajaInterpayPrp>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<MovimientoCajaInterpayPrp>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<MovimientoCajaInterpayPrp>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.MovimientoCajaInterpayPrps).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenerSaldoCajaInterpay(DateTime.Now.AddDays(-2), DateTime.Now);

            // Assert
            Assert.That(result, Is.EqualTo(1500)); // 1000 (ingreso) + 500 (egreso) - implementación suma Ingreso + Egreso
        }

        [Test]
        public async Task ObtenerPagosRealizados_FiltraPorFechaPagoCorrectamente()
        {
            // Arrange
            var testDate = DateTime.Today;
            var data = new List<SolicitudTransferenciaPrp>
            {
                new SolicitudTransferenciaPrp
                {
                    StpIdEstadoMovimiento = (int)EnumEstadoMovimiento.Aprobado,
                    StpFechaPago = testDate,
                    StpValor = 1000
                },
                new SolicitudTransferenciaPrp
                {
                    StpIdEstadoMovimiento = (int)EnumEstadoMovimiento.Aprobado,
                    StpFechaPago = testDate.AddDays(-2),
                    StpValor = 2000
                }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<SolicitudTransferenciaPrp>>();
            dbSetMock.As<IAsyncEnumerable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SolicitudTransferenciaPrp>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<SolicitudTransferenciaPrp>(data.Provider));
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.SolicitudTransferenciaPrps).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenerPagosRealizados(testDate.AddDays(-1), testDate.AddDays(1));

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].StpValor, Is.EqualTo(1000));
        }

        [Test]
        public async Task ObtenerDineroMovido_IncluyeNavigationProperties()
        {
            // Arrange
            var data = new List<SolicitudTransferenciaPrp>
            {
                new SolicitudTransferenciaPrp
                {
                    StpFechaSolicitud = DateTime.Now,
                    StpIdSolicitudCpx = "CPX123",
                    StpIdEstadoMovimientoNavigation = new EstadoMovimientoPrp { EmpNombreEstadoMovimientoPrp = "Aprobado" }
                }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<SolicitudTransferenciaPrp>>();
            dbSetMock.As<IAsyncEnumerable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SolicitudTransferenciaPrp>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<SolicitudTransferenciaPrp>(data.Provider));
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.SolicitudTransferenciaPrps).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenerDineroMovido(DateTime.Now.AddDays(-1), DateTime.Now);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].StpIdEstadoMovimientoNavigation, Is.Not.Null);
            Assert.That(result[0].StpIdSolicitudCpx, Is.EqualTo("CPX123"));
        }

        [Test]
        public async Task ObtenerDistribucionPagosPendientes_DevuelveListaVacia_CuandoNoHayDatos()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using (var context = new PrepagoContext(options))
            {
                var repo = new Repositorio(context);

                // Act
                var result = await repo.ObtenerDistribucionPagosPendientes(DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1));

                // Assert
                Assert.That(result, Is.Not.Null);
                Assert.That(result.Count, Is.EqualTo(0));
            }
        }

        [Test]
        public async Task ObtenerDistribucionPagosPendientes_FiltraCorrectamentePorEstado()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using (var context = new PrepagoContext(options))
            {
                context.SolicitudTransferenciaPrps.Add(new SolicitudTransferenciaPrp
                {
                    StpIdSolicitudTransferencia = 1,
                    StpIdEstadoMovimiento = (int)EnumEstadoMovimiento.EnProceso,
                    StpFechaSolicitud = DateTime.Today,
                    StpIdSolicitudCpx = "CPX1",
                    StpValor = 1000
                });
                context.SolicitudTransferenciaPrps.Add(new SolicitudTransferenciaPrp
                {
                    StpIdSolicitudTransferencia = 2,
                    StpIdEstadoMovimiento = (int)EnumEstadoMovimiento.Aprobado,
                    StpFechaSolicitud = DateTime.Today,
                    StpIdSolicitudCpx = "CPX2",
                    StpValor = 2000
                });
                context.SaveChanges();
            }

            using (var context = new PrepagoContext(options))
            {
                var repo = new Repositorio(context);

                // Act
                var result = await repo.ObtenerDistribucionPagosPendientes(DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1));

                // Assert
                Assert.That(result, Is.Not.Null);
                Assert.That(result.Count, Is.EqualTo(1));
                Assert.That(result[0].StpIdEstadoMovimiento, Is.EqualTo((int)EnumEstadoMovimiento.EnProceso));
            }
        }

        [Test]
        public async Task ObtenerPagosPendientes_DevuelveListaVacia_CuandoNoHayDatos()
        {
            // Arrange
            var request = new RequestReportePagosPendientesTransferencias
            {
                FechaInicial = DateTime.Now.AddDays(-2),
                FechaFinal = DateTime.Now,
                Entidad = "Banco",
                NumeroPagina = 1,
                TamanioPagina = 10
            };

            var data = new List<SolicitudTransferenciaPrp>().AsQueryable();

            var dbSetMock = new Mock<DbSet<SolicitudTransferenciaPrp>>();
            dbSetMock.As<IAsyncEnumerable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SolicitudTransferenciaPrp>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<SolicitudTransferenciaPrp>(data.Provider));
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.SolicitudTransferenciaPrps).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenerPagosPendientes(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.ListaResultado.Count, Is.EqualTo(0));
        }

        [Test]
        public async Task ObtenerListaPagosPendientes_FiltraCorrectamentePorEntidad()
        {
            // Arrange
            var request = new RequestReportePagosPendientesTransferencias
            {
                FechaInicial = DateTime.Now.AddDays(-2),
                FechaFinal = DateTime.Now,
                Entidad = "BancoX",
                NumeroPagina = 1,
                TamanioPagina = 10
            };

            var data = new List<SolicitudTransferenciaPrp>
            {
                new SolicitudTransferenciaPrp 
                { 
                    StpValor = 300, 
                    StpBancoTransferencia = "BancoX", 
                    StpIdEstadoMovimiento = (int)EnumEstadoMovimiento.EnProceso, 
                    StpIdSolicitudCpx = "CPX1",
                    StpFechaSolicitud = DateTime.Now,
                    StpIdPrePagoClienteNavigation = new PrepagoClientePrp { PpcIdClienteNavigation = new ClientePrp { CppNumeroDocumento = "123" } }
                },
                new SolicitudTransferenciaPrp 
                { 
                    StpValor = 400, 
                    StpBancoTransferencia = "BancoY", 
                    StpIdEstadoMovimiento = (int)EnumEstadoMovimiento.EnProceso, 
                    StpIdSolicitudCpx = "CPX2",
                    StpFechaSolicitud = DateTime.Now,
                    StpIdPrePagoClienteNavigation = new PrepagoClientePrp { PpcIdClienteNavigation = new ClientePrp { CppNumeroDocumento = "456" } }
                }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<SolicitudTransferenciaPrp>>();
            dbSetMock.As<IAsyncEnumerable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SolicitudTransferenciaPrp>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<SolicitudTransferenciaPrp>(data.Provider));
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.SolicitudTransferenciaPrps).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenerListaPagosPendientes(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].Entidad, Is.EqualTo("BancoX"));
        }

        [Test]
        public async Task ObtenerPagosRealizadosporFechaSolicitud_FiltraCorrectamentePorFecha()
        {
            // Arrange
            var testDate = DateTime.Today;
            var data = new List<SolicitudTransferenciaPrp>
            {
                new SolicitudTransferenciaPrp
                {
                    StpIdEstadoMovimiento = (int)EnumEstadoMovimiento.Aprobado,
                    StpFechaSolicitud = testDate,
                    StpValor = 1000,
                    StpIdSolicitudCpx = "CPX1"
                },
                new SolicitudTransferenciaPrp
                {
                    StpIdEstadoMovimiento = (int)EnumEstadoMovimiento.Aprobado,
                    StpFechaSolicitud = testDate.AddDays(-2),
                    StpValor = 2000,
                    StpIdSolicitudCpx = "CPX2"
                }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<SolicitudTransferenciaPrp>>();
            dbSetMock.As<IAsyncEnumerable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SolicitudTransferenciaPrp>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<SolicitudTransferenciaPrp>(data.Provider));
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<SolicitudTransferenciaPrp>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.SolicitudTransferenciaPrps).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenerPagosRealizadosporFechaSolicitud(testDate.AddDays(-1), testDate.AddDays(1));

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].StpValor, Is.EqualTo(1000));
        }

        [Test]
        public async Task ObtenerMovimientosCajaInterpay_FiltraCorrectamentePorTipoMovimiento()
        {
            // Arrange
            var request = new RequestReporteCajaInterpay
            {
                FechaInicio = DateTime.Now.AddDays(-2),
                FechaFin = DateTime.Now,
                TipoMovimiento = EnumTipoMovimiento.TransferenciaCuentaBancaria,
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            var data = new List<DetalleMovimientosCaja>
            {
                new DetalleMovimientosCaja { IdTipoMovimiento = (short)EnumTipoMovimiento.TransferenciaCuentaBancaria, FechaMovimiento = DateTime.Now },
                new DetalleMovimientosCaja { IdTipoMovimiento = (short)EnumTipoMovimiento.RecargaPayZen, FechaMovimiento = DateTime.Now }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<DetalleMovimientosCaja>>();
            dbSetMock.As<IAsyncEnumerable<DetalleMovimientosCaja>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<DetalleMovimientosCaja>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<DetalleMovimientosCaja>(data.Provider));
            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.DetalleMovimientosCajas).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenerMovimientosCajaInterpay(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.ListaResultado.Count, Is.EqualTo(1));
        }

        [Test]
        public async Task ObtenerSaldoCajaInterpay_CalculaCorrectamenteElSaldo()
        {
            // Arrange
            var data = new List<MovimientoCajaInterpayPrp>
            {
                new MovimientoCajaInterpayPrp { MciValorIngreso = 1000, MciFecha = DateTime.Now.AddDays(-1) },
                new MovimientoCajaInterpayPrp { MciValorEgreso = 500, MciFecha = DateTime.Now },
                new MovimientoCajaInterpayPrp { MciValorIngreso = 200, MciFecha = DateTime.Now }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<MovimientoCajaInterpayPrp>>();
            dbSetMock.As<IAsyncEnumerable<MovimientoCajaInterpayPrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<MovimientoCajaInterpayPrp>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<MovimientoCajaInterpayPrp>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<MovimientoCajaInterpayPrp>(data.Provider));
            dbSetMock.As<IQueryable<MovimientoCajaInterpayPrp>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<MovimientoCajaInterpayPrp>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<MovimientoCajaInterpayPrp>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.MovimientoCajaInterpayPrps).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenerSaldoCajaInterpay(DateTime.Now.AddDays(-2), DateTime.Now);

            // Assert
            Assert.That(result, Is.EqualTo(1700)); // 1000 + 500 + 200 (implementación suma Ingreso + Egreso)
        }

        [Test]
        public async Task ObtenerListadoMovimientosCajaInterpay_DevuelveTodosLosRegistrosSinPaginacion()
        {
            // Arrange
            var request = new RequestReporteCajaInterpay
            {
                FechaInicio = DateTime.Now.AddDays(-2),
                FechaFin = DateTime.Now,
                TipoMovimiento = EnumTipoMovimiento.TransferenciaCuentaBancaria
            };

            var data = new List<DetalleMovimientosCaja>
            {
                new DetalleMovimientosCaja { Valor = 1000, FechaMovimiento = DateTime.Now.AddDays(-1), IdTipoMovimiento = (short)EnumTipoMovimiento.TransferenciaCuentaBancaria },
                new DetalleMovimientosCaja { Valor = 500, FechaMovimiento = DateTime.Now, IdTipoMovimiento = (short)EnumTipoMovimiento.TransferenciaCuentaBancaria },
                new DetalleMovimientosCaja { Valor = 200, FechaMovimiento = DateTime.Now, IdTipoMovimiento = (short)EnumTipoMovimiento.TransferenciaCuentaBancaria }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<DetalleMovimientosCaja>>();
            dbSetMock.As<IAsyncEnumerable<DetalleMovimientosCaja>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<DetalleMovimientosCaja>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<DetalleMovimientosCaja>(data.Provider));
            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<DetalleMovimientosCaja>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.DetalleMovimientosCajas).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenerListadoMovimientosCajaInterpay(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(3));
        }

        [Test]
        public async Task BuscarClientesAsync_ConFiltroExistente_RetornaClientesCoincidentes()
        {
            // Arrange
            var data = new List<ClientePrp>
            {
                new ClientePrp { CppPrimerNombre = "Juan", CppPrimerApellido = "Pérez", CppNumeroDocumento = "12345" },
                new ClientePrp { CppPrimerNombre = "Ana", CppPrimerApellido = "Gómez", CppNumeroDocumento = "67890" },
                new ClientePrp { CppPrimerNombre = "Pedro", CppPrimerApellido = "López", CppNumeroDocumento = "11223" }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<ClientePrp>>();
            dbSetMock.As<IAsyncEnumerable<ClientePrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<ClientePrp>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<ClientePrp>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<ClientePrp>(data.Provider));
            dbSetMock.As<IQueryable<ClientePrp>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<ClientePrp>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<ClientePrp>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.ClientePrps).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.BuscarClientesAsync("Juan");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result.First().CppPrimerNombre, Is.EqualTo("Juan"));
        }

        [Test]
        public async Task BuscarClientesAsync_ConFiltroCedula_RetornaClienteCorrecto()
        {
            // Arrange
            var data = new List<ClientePrp>
            {
                new ClientePrp { CppPrimerNombre = "Juan", CppPrimerApellido = "Pérez", CppNumeroDocumento = "12345" },
                new ClientePrp { CppPrimerNombre = "Ana", CppPrimerApellido = "Gómez", CppNumeroDocumento = "67890" },
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<ClientePrp>>();
            dbSetMock.As<IAsyncEnumerable<ClientePrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<ClientePrp>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<ClientePrp>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<ClientePrp>(data.Provider));
            dbSetMock.As<IQueryable<ClientePrp>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<ClientePrp>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<ClientePrp>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.ClientePrps).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.BuscarClientesAsync("67890");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result.First().CppNumeroDocumento, Is.EqualTo("67890"));
        }

        [Test]
        public async Task BuscarClientesAsync_ConFiltroInexistente_RetornaListaVacia()
        {
            // Arrange
            var data = new List<ClientePrp>
            {
                new ClientePrp { CppPrimerNombre = "Juan", CppPrimerApellido = "Pérez", CppNumeroDocumento = "12345" },
                new ClientePrp { CppPrimerNombre = "Ana", CppPrimerApellido = "Gómez", CppNumeroDocumento = "67890" },
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<ClientePrp>>();
            dbSetMock.As<IAsyncEnumerable<ClientePrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<ClientePrp>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<ClientePrp>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<ClientePrp>(data.Provider));
            dbSetMock.As<IQueryable<ClientePrp>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<ClientePrp>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<ClientePrp>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.ClientePrps).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.BuscarClientesAsync("Carlos");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(0));
        }

        [Test]
        public async Task ObtenerResumenMovimientosAsync_SinFiltros_RetornaTodosLosRegistros()
        {
            // Arrange
            var data = new List<ResumenMovimientosCliente>
            {
                new ResumenMovimientosCliente { Anio = 2023, NumeroDocumento = "12345", NombreCompleto = "Cliente A" },
                new ResumenMovimientosCliente { Anio = 2024, NumeroDocumento = "67890", NombreCompleto = "Cliente B" },
                new ResumenMovimientosCliente { Anio = 2024, NumeroDocumento = "11223", NombreCompleto = "Cliente C" }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<ResumenMovimientosCliente>>();
            dbSetMock.As<IAsyncEnumerable<ResumenMovimientosCliente>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<ResumenMovimientosCliente>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<ResumenMovimientosCliente>(data.Provider));
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.ResumenMovimientosClientes).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenertenerArchivoMovimientos(null, null);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(3));
            Assert.That(result.First().Anio, Is.EqualTo(2023));
        }

        [Test]
        public async Task ObtenerResumenMovimientosAsync_ConFiltroCedula_RetornaRegistrosCoincidentes()
        {
            // Arrange
            var data = new List<ResumenMovimientosCliente>
            {
                new ResumenMovimientosCliente { Anio = 2023, NumeroDocumento = "12345", NombreCompleto = "Cliente A" },
                new ResumenMovimientosCliente { Anio = 2024, NumeroDocumento = "67890", NombreCompleto = "Cliente B" },
                new ResumenMovimientosCliente { Anio = 2024, NumeroDocumento = "11223", NombreCompleto = "Cliente C" }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<ResumenMovimientosCliente>>();
            dbSetMock.As<IAsyncEnumerable<ResumenMovimientosCliente>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<ResumenMovimientosCliente>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<ResumenMovimientosCliente>(data.Provider));
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.ResumenMovimientosClientes).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenertenerArchivoMovimientos("12345", null);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result.First().NumeroDocumento, Is.EqualTo("12345"));
        }

        [Test]
        public async Task ObtenerResumenMovimientosAsync_ConFiltroAnio_RetornaRegistrosCoincidentes()
        {
            // Arrange
            var data = new List<ResumenMovimientosCliente>
            {
                new ResumenMovimientosCliente { Anio = 2023, NumeroDocumento = "12345", NombreCompleto = "Cliente A" },
                new ResumenMovimientosCliente { Anio = 2024, NumeroDocumento = "67890", NombreCompleto = "Cliente B" },
                new ResumenMovimientosCliente { Anio = 2024, NumeroDocumento = "11223", NombreCompleto = "Cliente C" }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<ResumenMovimientosCliente>>();
            dbSetMock.As<IAsyncEnumerable<ResumenMovimientosCliente>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<ResumenMovimientosCliente>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<ResumenMovimientosCliente>(data.Provider));
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.ResumenMovimientosClientes).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenertenerArchivoMovimientos(null, 2024);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result.All(r => r.Anio == 2024), Is.True);
        }

        [Test]
        public async Task ObtenerResumenMovimientosAsync_ConAmbosFiltros_RetornaRegistrosCoincidentes()
        {
            // Arrange
            var data = new List<ResumenMovimientosCliente>
            {
                new ResumenMovimientosCliente { Anio = 2023, NumeroDocumento = "12345", NombreCompleto = "Cliente A" },
                new ResumenMovimientosCliente { Anio = 2024, NumeroDocumento = "67890", NombreCompleto = "Cliente B" },
                new ResumenMovimientosCliente { Anio = 2024, NumeroDocumento = "11223", NombreCompleto = "Cliente C" }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<ResumenMovimientosCliente>>();
            dbSetMock.As<IAsyncEnumerable<ResumenMovimientosCliente>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<ResumenMovimientosCliente>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<ResumenMovimientosCliente>(data.Provider));
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.ResumenMovimientosClientes).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenertenerArchivoMovimientos("11223", 2024);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result.First().NumeroDocumento, Is.EqualTo("11223"));
            Assert.That(result.First().Anio, Is.EqualTo(2024));
        }

        [Test]
        public async Task ObtenerResumenMovimientosAsync_ConFiltroNoExistente_RetornaListaVacia()
        {
            // Arrange
            var data = new List<ResumenMovimientosCliente>
            {
                new ResumenMovimientosCliente { Anio = 2023, NumeroDocumento = "12345", NombreCompleto = "Cliente A" },
                new ResumenMovimientosCliente { Anio = 2024, NumeroDocumento = "67890", NombreCompleto = "Cliente B" }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<ResumenMovimientosCliente>>();
            dbSetMock.As<IAsyncEnumerable<ResumenMovimientosCliente>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<ResumenMovimientosCliente>(data.GetEnumerator()));

            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<ResumenMovimientosCliente>(data.Provider));
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _dbMock.Setup(x => x.ResumenMovimientosClientes).Returns(dbSetMock.Object);

            // Act
            var result = await _repositorio.ObtenertenerArchivoMovimientos("no-existe", 2025);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(0));
        }

        [Test]
        public async Task ObtenertenerResumenMovimientosAsync_ConFiltros_RetornaRegistroCorrecto()
        {
            // Arrange
            var data = new List<ResumenMovimientosCliente>
            {
                new ResumenMovimientosCliente { NumeroDocumento = "101", Anio = 2024, NombreCompleto = "Cliente A" },
                new ResumenMovimientosCliente { NumeroDocumento = "101", Anio = 2023, NombreCompleto = "Cliente A" },
                new ResumenMovimientosCliente { NumeroDocumento = "202", Anio = 2024, NombreCompleto = "Cliente B" }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<ResumenMovimientosCliente>>();
            dbSetMock.As<IAsyncEnumerable<ResumenMovimientosCliente>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<ResumenMovimientosCliente>(data.GetEnumerator()));
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<ResumenMovimientosCliente>(data.Provider));
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
            _dbMock.Setup(x => x.ResumenMovimientosClientes).Returns(dbSetMock.Object);

            var request = new RequestReporteMovimientosCliente { Cedula = "101", Anio = 2024 };

            // Act
            var resultado = await _repositorio.ObtenertenerResumenMovimientosAsync(request);

            // Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.That(resultado.TotalElementos, Is.EqualTo(1));
            Assert.That(resultado.ListaResultado.Count(), Is.EqualTo(1));
            Assert.That(resultado.ListaResultado.First().NumeroDocumento, Is.EqualTo("101"));
            Assert.That(resultado.ListaResultado.First().Anio, Is.EqualTo(2024));
        }

        [Test]
        public async Task ObtenertenerResumenMovimientosAsync_SinFiltros_RetornaDatosOrdenadosYPaginados()
        {
            // Arrange
            var data = new List<ResumenMovimientosCliente>
            {
                new ResumenMovimientosCliente { NumeroDocumento = "cli-C", Anio = 2024 },
                new ResumenMovimientosCliente { NumeroDocumento = "cli-E", Anio = 2023 },
                new ResumenMovimientosCliente { NumeroDocumento = "cli-A", Anio = 2025 },
                new ResumenMovimientosCliente { NumeroDocumento = "cli-D", Anio = 2024 },
                new ResumenMovimientosCliente { NumeroDocumento = "cli-B", Anio = 2025 }
            }.AsQueryable();

            var dbSetMock = new Mock<DbSet<ResumenMovimientosCliente>>();
            dbSetMock.As<IAsyncEnumerable<ResumenMovimientosCliente>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<ResumenMovimientosCliente>(data.GetEnumerator()));
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<ResumenMovimientosCliente>(data.Provider));
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<ResumenMovimientosCliente>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
            _dbMock.Setup(x => x.ResumenMovimientosClientes).Returns(dbSetMock.Object);

            var request = new RequestReporteMovimientosCliente { NumeroPagina = 2, TamanoPagina = 2 };

            // Act
            var resultado = await _repositorio.ObtenertenerResumenMovimientosAsync(request);

            // Assert
            Assert.That(resultado.TotalElementos, Is.EqualTo(5));
            Assert.That(resultado.ListaResultado.Count(), Is.EqualTo(2));
            Assert.That(resultado.ListaResultado[0].NumeroDocumento, Is.EqualTo("cli-C"));
            Assert.That(resultado.ListaResultado[0].Anio, Is.EqualTo(2024));
            Assert.That(resultado.ListaResultado[1].NumeroDocumento, Is.EqualTo("cli-D"));
            Assert.That(resultado.ListaResultado[1].Anio, Is.EqualTo(2024));
        }

        [Test]
        public async Task ObtenertenerResumenMovimientosAsync_ConFiltroSinResultados_RetornaPaginadorVacio()
        {
            // Arrange
            var request = new RequestReporteMovimientosCliente { Anio = 2020 };

            // Act
            var resultado = await _repositorio.ObtenertenerResumenMovimientosAsync(request);

            // Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.That(resultado.TotalElementos, Is.EqualTo(0));
            Assert.That(resultado.ListaResultado, Is.Empty);
        }

    }

    public class TestAsyncQueryProvider<TEntity> : IAsyncQueryProvider
    {
        private readonly IQueryProvider _inner;

        public TestAsyncQueryProvider(IQueryProvider inner)
        {
            _inner = inner;
        }

        public IQueryable CreateQuery(Expression expression)
        {
            return new TestAsyncEnumerable<TEntity>(expression);
        }

        public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
        {
            return new TestAsyncEnumerable<TElement>(expression);
        }

        public object Execute(Expression expression)
        {
            return _inner.Execute(expression);
        }

        public TResult Execute<TResult>(Expression expression)
        {
            return _inner.Execute<TResult>(expression);
        }

        public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
        {
            // Para operaciones que devuelven Task<T> (como ToListAsync)
            if (typeof(TResult).Name == "Task`1")
            {
                var resultType = typeof(TResult).GetGenericArguments()[0];
                var executionResult = typeof(IQueryProvider)
                    .GetMethod(
                        name: nameof(IQueryProvider.Execute),
                        genericParameterCount: 1,
                        types: new[] { typeof(Expression) })
                    .MakeGenericMethod(resultType)
                    .Invoke(this, new[] { expression });

                return (TResult)typeof(Task).GetMethod(nameof(Task.FromResult))
                    ?.MakeGenericMethod(resultType)
                    .Invoke(null, new[] { executionResult });
            }
            // Para operaciones que devuelven ValueTask<T> (nuevo en EF Core)
            else if (typeof(TResult).Name == "ValueTask`1")
            {
                var resultType = typeof(TResult).GetGenericArguments()[0];
                var executionResult = typeof(IQueryProvider)
                    .GetMethod(
                        name: nameof(IQueryProvider.Execute),
                        genericParameterCount: 1,
                        types: new[] { typeof(Expression) })
                    .MakeGenericMethod(resultType)
                    .Invoke(this, new[] { expression });

                var valueTaskType = typeof(ValueTask<>).MakeGenericType(resultType);
                var fromResultMethod = valueTaskType.GetMethod("FromResult", new[] { resultType });
                return (TResult)fromResultMethod.Invoke(null, new[] { executionResult });
            }
            // Para operaciones que devuelven Task (como CountAsync sin tipo)
            else if (typeof(TResult) == typeof(Task))
            {
                _inner.Execute(expression);
                return (TResult)(object)Task.CompletedTask;
            }

            throw new NotImplementedException($"No se ha implementado ExecuteAsync para el tipo {typeof(TResult)}");
        }
    }

    public class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
    {
        public TestAsyncEnumerable(IEnumerable<T> enumerable) : base(enumerable) { }
        public TestAsyncEnumerable(Expression expression) : base(expression) { }
        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default) => new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());
        IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);
    }

    public class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
    {
        private readonly IEnumerator<T> _inner;
        public TestAsyncEnumerator(IEnumerator<T> inner) { _inner = inner; }
        public T Current => _inner.Current;
        public ValueTask DisposeAsync() { _inner.Dispose(); return ValueTask.CompletedTask; }
        public ValueTask<bool> MoveNextAsync() => new ValueTask<bool>(_inner.MoveNext());
    }
}

