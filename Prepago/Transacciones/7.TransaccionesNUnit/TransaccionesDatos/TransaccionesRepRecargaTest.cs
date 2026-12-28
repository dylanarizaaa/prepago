using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using _2.TransaccionesContratosDatos.ModelosPrepago;
using _4.TransaccionesDatos;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Enumerables;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Moq;
using NUnit.Framework;

namespace _7.TransaccionesNUnit.TransaccionesDatos
{
    public class TransaccionesRepRecargaTest
    {
        private Mock<PrepagoContext> _dbMock;
        private RepositorioRecarga _repositorioRecarga;

        [SetUp]
        public void Setup()
        {
            _dbMock = new Mock<PrepagoContext>();
            _repositorioRecarga = new RepositorioRecarga(_dbMock.Object);
        }

        [Test]
        public void InsertarRegistroCodigoQR_InvocaDbAddYSaveChanges()
        {
            var recarga = new RecargaCodigoQrPrp { RcpIdRecargaCodigoQr = 1 };

            _dbMock.Setup(db => db.Add(It.IsAny<RecargaCodigoQrPrp>()));
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            _repositorioRecarga.InsertarRegistroCodigoQR(recarga);

            _dbMock.Verify(db => db.Add(It.Is<RecargaCodigoQrPrp>(r => r == recarga)), Times.Once);
            _dbMock.Verify(db => db.SaveChanges(), Times.Once);
        }

        [Test]
        public void ActualizarRegistroCodigoQR_CuandoExiste_ActualizaEstadoYGuarda()
        {
            var recarga = new RecargaCodigoQrPrp { RcpIdRecargaCodigoQr = 1, RcpEstado = 2 };
            var recargaDb = new RecargaCodigoQrPrp { RcpIdRecargaCodigoQr = 1, RcpEstado = 1 };

            var dbSet = MockDbSet.Create(new List<RecargaCodigoQrPrp> { recargaDb }.AsQueryable());
            _dbMock.Setup(db => db.RecargaCodigoQrPrps).Returns(dbSet.Object);
            _dbMock.Setup(db => db.SaveChanges()).Returns(1);

            _repositorioRecarga.ActualizarRegistroCodigoQR(recarga);

            Assert.That(recargaDb.RcpEstado, Is.EqualTo(2));
            _dbMock.Verify(db => db.SaveChanges(), Times.Once);
        }

        [Test]
        public void ConsultaRegistroCodigoQR_CuandoExiste_DevuelveEntidad()
        {
            var request = new RequestConsultaCodigoQR { IdGeneracionCodigoQR = 1, NumeroDocumento = "123", TipoDocumento = EnumTipoDocumento.CC };
            var cliente = new ClientePrp { CppNumeroDocumento = "123", CppIdTipoDocumento = "CC" };
            var prepago = new PrepagoClientePrp { PpcIdClienteNavigation = cliente };
            var recarga = new RecargaCodigoQrPrp { RcpIdGeneracionCodigosQr = 1, RcpIdPrePagoClienteNavigation = prepago };

            var dbSet = MockDbSet.Create(new List<RecargaCodigoQrPrp> { recarga }.AsQueryable());
            _dbMock.Setup(db => db.RecargaCodigoQrPrps).Returns(dbSet.Object);

            var result = _repositorioRecarga.ConsultaRegistroCodigoQR(request);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.RcpIdGeneracionCodigosQr, Is.EqualTo(1));
        }

        [Test]
        public async Task ConsultarIdRecargaAsync_CuandoExiste_RetornaEntidad()
        {
            var recarga = new RecargaInterPayPrp { RipIdRecargaMedioDePago = 999, RipIdRecargaInterPay = 5 };
            var dbSet = MockDbSet.Create(new List<RecargaInterPayPrp> { recarga }.AsQueryable());
            _dbMock.Setup(db => db.RecargaInterPayPrps).Returns(dbSet.Object);

            var result = await _repositorioRecarga.ConsultarIdRecargaAsync(999);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.RipIdRecargaInterPay, Is.EqualTo(5));
        }

        [Test]
        public async Task ActualizarDatosRecargaInter_CuandoExiste_ActualizaEstadoYPuedeGuardar()
        {
            var recargaDb = new RecargaInterPayPrp { RipIdRecargaInterPay = 7, RipIdEstado = (short)EnumEstadoMovimiento.EnProceso };
            var dbSet = MockDbSet.Create(new List<RecargaInterPayPrp> { recargaDb }.AsQueryable());
            dbSet.Setup(x => x.FindAsync(It.IsAny<object[]>())).ReturnsAsync(recargaDb);
            _dbMock.Setup(db => db.RecargaInterPayPrps).Returns(dbSet.Object);
            _dbMock.Setup(db => db.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            await _repositorioRecarga.ActualizarDatosRecargaInter(7, (short)EnumEstadoMovimiento.Aprobado, null, esRechazado: true);

            Assert.That(recargaDb.RipIdEstado, Is.EqualTo((short)EnumEstadoMovimiento.Aprobado));
            _dbMock.Verify(db => db.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task ConsultaEstadoRecarga_CuandoExiste_RetornaRespuesta()
        {
            var cliente = new ClientePrp { CppIdTipoDocumento = "CC", CppNumeroDocumento = "123" };
            var prepago = new PrepagoClientePrp { PpcIdClienteNavigation = cliente, PpcIdTipoPrepago = 1 };
            var recarga = new RecargaInterPayPrp { RipIdMovimiento = 55, RipIdPrePagoClienteNavigation = prepago, RipIdEstado = (short)EnumEstadoMovimiento.Aprobado };

            var dbSet = MockDbSet.Create(new List<RecargaInterPayPrp> { recarga }.AsQueryable());
            _dbMock.Setup(db => db.RecargaInterPayPrps).Returns(dbSet.Object);

            var request = new RequestConsultaEstadoRecarga { IdMovimiento = 55, NumeroDocumento = "123", TipoDocumento = EnumTipoDocumento.CC, TipoPrepago = EnumTipoPrepago.PortalClientes };

            var result = await _repositorioRecarga.ConsultaEstadoRecarga(request);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.IdMovimiento, Is.EqualTo(55));
            Assert.That(result.EstadoRecarga, Is.EqualTo(EnumEstadoMovimiento.Aprobado));
        }

        [Test]
        public async Task InsertarLogMediosDePago_InvocaAddAsyncYSaveChangesAsync()
        {
            var log = new LogMediosDePagoPrp { LmpIdLogMedioDePago = 1 };
            _dbMock.Setup(db => db.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            await _repositorioRecarga.InsertarLogMediosDePago(log);

            _dbMock.Verify(db => db.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public void ConsultarIuc_CuandoExiste_RetornaIuc()
        {
            var cliente = new ClientePrp { CppIdTipoDocumento = "CC", CppNumeroDocumento = "123" };
            var prepago = new PrepagoClientePrp { PpcIdClienteNavigation = cliente, PpcIdTipoPrepago = 1, PpcIuc = "IUC123" };
            var dbSet = MockDbSet.Create(new List<PrepagoClientePrp> { prepago }.AsQueryable());
            _dbMock.Setup(db => db.PrepagoClientePrps).Returns(dbSet.Object);

            var result = _repositorioRecarga.ConsultarIuc("CC", "123", 1);

            Assert.That(result, Is.EqualTo("IUC123"));
        }

        [Test]
        public async Task ProcesarActualizacionCompleta_CuandoSeInvoca_ActualizaTodasLasEntidadesYGuardaCambios()
        {
            // Arrange
            var fechaDePrueba = DateTime.Now;
            var recargaInicial = new RecargaInterPayPrp { RipIdRecargaInterPay = 1, RipIdMovimiento = 10, RipValor = 5000, RipIdPrePagoCliente = 1 };
            var notificacion = new RequestNotificacionTransaccionMediosDePago { FechaTransaccion = fechaDePrueba, NumeroAprobacion = "Nequi-ABC" };
            short nuevoEstado = (short)EnumEstadoMovimiento.Aprobado;
            decimal valorIngreso = 0;
            decimal valorEgreso = -5000;

            var recargaDb = new RecargaInterPayPrp { RipIdRecargaInterPay = 1, RipIdMovimiento = 10, RipIdEstado = (short)EnumEstadoMovimiento.EnProceso };
            var movimientoDb = new MovimientoPrp { MppIdMovimiento = 10, MppNumeroAprobacion = null };
            var movimientoCajaDb = new MovimientoCajaInterpayPrp { MciIdMovimiento = 10, MciValorIngreso = 0 };

            var dbSetRecargaMock = MockDbSet.Create(new List<RecargaInterPayPrp> { recargaDb }.AsQueryable());
            dbSetRecargaMock.Setup(x => x.FindAsync(recargaInicial.RipIdRecargaInterPay)).ReturnsAsync(recargaDb);
            _dbMock.Setup(db => db.RecargaInterPayPrps).Returns(dbSetRecargaMock.Object);

            var dbSetMovimientoMock = MockDbSet.Create(new List<MovimientoPrp> { movimientoDb }.AsQueryable());
            _dbMock.Setup(db => db.MovimientoPrps).Returns(dbSetMovimientoMock.Object);

            var dbSetMovCajaMock = MockDbSet.Create(new List<MovimientoCajaInterpayPrp> { movimientoCajaDb }.AsQueryable());
            _dbMock.Setup(db => db.MovimientoCajaInterpayPrps).Returns(dbSetMovCajaMock.Object);

            var saldoDb = new SaldoClientePrp { ScIdPrepagoCliente = recargaInicial.RipIdPrePagoCliente, ScSaldo = 0 };
            var dbSetSaldoMock = MockDbSet.Create(new List<SaldoClientePrp> { saldoDb }.AsQueryable());
            _dbMock.Setup(db => db.SaldoClientePrps).Returns(dbSetSaldoMock.Object);

            _dbMock.Setup(db => db.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            await _repositorioRecarga.ProcesarActualizacionCompleta(recargaInicial, nuevoEstado, notificacion, valorIngreso, valorEgreso, null, fechaDePrueba);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(recargaDb.RipIdEstado, Is.EqualTo(nuevoEstado));
                Assert.That(movimientoDb.MppFecha, Is.EqualTo(notificacion.FechaTransaccion));
                Assert.That(movimientoDb.MppNumeroAprobacion, Is.EqualTo(notificacion.NumeroAprobacion));
                Assert.That(movimientoDb.MppValor, Is.EqualTo(recargaInicial.RipValor));
                Assert.That(movimientoCajaDb.MciValorIngreso, Is.EqualTo(valorIngreso));
                Assert.That(movimientoCajaDb.MciValorEgreso, Is.EqualTo(valorEgreso));
            });

            _dbMock.Verify(db => db.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
        }

        // Minimal DbSet mock factory used by the test above
        private static class MockDbSet
        {
            public static Mock<DbSet<T>> Create<T>(IQueryable<T> data) where T : class
            {
                var dbSetMock = new Mock<DbSet<T>>();

                dbSetMock.As<IAsyncEnumerable<T>>()
                    .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                    .Returns(new TestAsyncEnumerator<T>(data.GetEnumerator()));

                dbSetMock.As<IQueryable<T>>()
                    .Setup(m => m.Provider)
                    .Returns(new TestAsyncQueryProvider<T>(data.Provider));

                dbSetMock.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
                dbSetMock.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
                dbSetMock.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(() => data.GetEnumerator());

                return dbSetMock;
            }
        }

        // Async query provider compatible with EF Core in-memory usage inside tests
        private class TestAsyncQueryProvider<TEntity> : IAsyncQueryProvider
        {
            private readonly IQueryProvider _inner;
            public TestAsyncQueryProvider(IQueryProvider inner) => _inner = inner;

            public IQueryable CreateQuery(Expression expression) => new TestAsyncEnumerable<TEntity>(expression);
            public IQueryable<TElement> CreateQuery<TElement>(Expression expression) => new TestAsyncEnumerable<TElement>(expression);

            public object Execute(Expression expression)
            {
                if (TryHandleExecuteUpdate(expression, out var handled)) return handled!;
                return _inner.Execute(expression);
            }

            public TResult Execute<TResult>(Expression expression)
            {
                if (TryHandleExecuteUpdate(expression, out var handled))
                {
                    if (typeof(TResult).IsGenericType && typeof(TResult).GetGenericTypeDefinition() == typeof(Task<>))
                    {
                        var resultType = typeof(TResult).GetGenericArguments()[0];
                        var taskFromResult = typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(resultType);
                        return (TResult)taskFromResult.Invoke(null, new[] { handled })!;
                    }
                    return (TResult)handled!;
                }

                return _inner.Execute<TResult>(expression);
            }

            public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
            {
                if (TryHandleExecuteUpdate(expression, out var handled))
                {
                    var expectedResultType = typeof(TResult).GetGenericArguments()[0];
                    return (TResult)typeof(Task).GetMethod(nameof(Task.FromResult))!
                        .MakeGenericMethod(expectedResultType)
                        .Invoke(null, new[] { handled })!;
                }

                var expectedResultType2 = typeof(TResult).GetGenericArguments()[0];
                var executionResult = ((IQueryProvider)this).Execute(expression);

                return (TResult)typeof(Task).GetMethod(nameof(Task.FromResult))
                    .MakeGenericMethod(expectedResultType2)
                    .Invoke(null, new[] { executionResult });
            }

            private bool TryHandleExecuteUpdate(Expression expression, out object? result)
            {
                result = null;
                if (expression is MethodCallExpression m && m.Method.Name.Contains("ExecuteUpdate"))
                {
                    // Attempt to enumerate source and apply a simple ScSaldo update if present
                    IQueryable sourceQueryable;
                    try
                    {
                        sourceQueryable = _inner.CreateQuery(m.Arguments[0]) as IQueryable ?? Enumerable.Empty<object>().AsQueryable();
                    }
                    catch
                    {
                        sourceQueryable = Enumerable.Empty<object>().AsQueryable();
                    }

                    var list = sourceQueryable.Cast<object>().ToList();

                    // Find numeric constant in expression tree
                    decimal amount = 0;
                    var stack = new Stack<Expression>();
                    stack.Push(m);
                    while (stack.Count > 0)
                    {
                        var node = stack.Pop();
                        if (node is ConstantExpression ce && ce.Value is not null && (ce.Value is decimal || ce.Value is double || ce.Value is int || ce.Value is long))
                        {
                            amount = Convert.ToDecimal(ce.Value);
                            break;
                        }

                        switch (node)
                        {
                            case MethodCallExpression mc:
                                if (mc.Object != null) stack.Push(mc.Object);
                                foreach (var a in mc.Arguments) if (a != null) stack.Push(a);
                                break;
                            case BinaryExpression be:
                                stack.Push(be.Left); stack.Push(be.Right); break;
                            case UnaryExpression ue:
                                stack.Push(ue.Operand); break;
                            case LambdaExpression le:
                                stack.Push(le.Body); break;
                            case MemberExpression me:
                                if (me.Expression != null) stack.Push(me.Expression);
                                break;
                        }
                    }

                    foreach (var item in list)
                    {
                        var prop = item.GetType().GetProperty("ScSaldo");
                        if (prop != null && prop.CanRead && prop.CanWrite)
                        {
                            var old = prop.GetValue(item);
                            decimal oldVal = old == null ? 0 : Convert.ToDecimal(old);
                            prop.SetValue(item, oldVal + amount);
                        }
                    }

                    result = 1; // simulate affected rows
                    return true;
                }

                return false;
            }
        }

        private class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
        {
            public TestAsyncEnumerable(IEnumerable<T> enumerable) : base(enumerable) { }
            public TestAsyncEnumerable(Expression expression) : base(expression) { }
            public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default) => new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());
            IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);
        }

        private class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
        {
            private readonly IEnumerator<T> _inner;
            public TestAsyncEnumerator(IEnumerator<T> inner) => _inner = inner;
            public T Current => _inner.Current;
            public ValueTask DisposeAsync() { _inner.Dispose(); return ValueTask.CompletedTask; }
            public ValueTask<bool> MoveNextAsync() => new(_inner.MoveNext());
        }
    }
}
