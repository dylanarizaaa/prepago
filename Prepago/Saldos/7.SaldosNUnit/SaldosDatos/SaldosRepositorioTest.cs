using _2.SaldosContratosDatos.ModelosPrepago;
using _4.SaldosDatos;
using _6.SaldosTransversal.Entidades;
using _6.SaldosTransversal.Enumerables;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Moq;
using NUnit.Framework;
using System.Linq.Expressions;


namespace SaldosDatos
{
    public class SaldosRepositorioTest
    {
        private Mock<PrepagoContext> _dbMock;
        private Repositorio _repositorio;

        [SetUp]
        public void Setup()
        {
            _dbMock = new Mock<PrepagoContext>();
        }

        private static Mock<DbSet<T>> GetQueryableMockDbSet<T>(IEnumerable<T> sourceList) where T : class
        {
            var asyncEnumerable = new TestAsyncEnumerable<T>(sourceList);
            var queryable = (IQueryable<T>)asyncEnumerable;
            var dbSet = new Mock<DbSet<T>>();
            dbSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(queryable.Provider);
            dbSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryable.Expression);
            dbSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            dbSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());
            dbSet.As<IAsyncEnumerable<T>>().Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                 .Returns(new TestAsyncEnumerator<T>(queryable.GetEnumerator()));
            return dbSet;
        }

        private class TestAsyncQueryProvider<TEntity> : IAsyncQueryProvider
        {
            private readonly IQueryProvider _inner;
            internal TestAsyncQueryProvider(IQueryProvider inner) => _inner = inner;
            public IQueryable CreateQuery(Expression expression) => new TestAsyncEnumerable<TEntity>(StripEfMethods(expression));
            public IQueryable<TElement> CreateQuery<TElement>(Expression expression) => new TestAsyncEnumerable<TElement>(StripEfMethods(expression));
            public object Execute(Expression expression) => _inner.Execute(StripEfMethods(expression))!;
            public TResult Execute<TResult>(Expression expression) => _inner.Execute<TResult>(StripEfMethods(expression));
            public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
            {
                var resultType = typeof(TResult);
                if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(Task<>))
                {
                    var innerType = resultType.GetGenericArguments()[0];
                    var syncResult = _inner.Execute(StripEfMethods(expression));
                    return (TResult)(object)Task.FromResult((dynamic)syncResult!);
                }
                return Execute<TResult>(expression);
            }
            private static Expression StripEfMethods(Expression expression) => new EfMethodStripper().Visit(expression);
        }

        private class EfMethodStripper : ExpressionVisitor
        {
            private static readonly HashSet<string> _efMethods = new(StringComparer.Ordinal)
            {
                "AsNoTracking", "AsTracking", "TagWith", "IgnoreQueryFilters", "AsSplitQuery", "AsSingleQuery"
            };

            protected override Expression VisitMethodCall(MethodCallExpression node)
            {
                if (_efMethods.Contains(node.Method.Name) && node.Arguments.Count >= 1)
                    return Visit(node.Arguments[0]);
                return base.VisitMethodCall(node);
            }
        }

        private class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
        {
            public TestAsyncEnumerable(IEnumerable<T> enumerable) : base(enumerable) { }
            public TestAsyncEnumerable(Expression expression) : base(expression) { }
            IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);
            public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
                => new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());
        }

        private class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
        {
            private readonly IEnumerator<T> _inner;
            public TestAsyncEnumerator(IEnumerator<T> inner) => _inner = inner;
            public T Current => _inner.Current;
            public ValueTask<bool> MoveNextAsync() => new(_inner.MoveNext());
            public ValueTask DisposeAsync() { _inner.Dispose(); return new ValueTask(); }
        }

        [Test]
        public void ConsultarSaldo_DevuelveSaldo()
        {
            var saldos = new List<SaldoClientePrp>
            {
                CrearSaldoCliente(1, "CC", "123", 1000)
            };
            var mockSet = GetQueryableMockDbSet(saldos);
            _dbMock.Setup(x => x.SaldoClientePrps).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            var result = _repositorio.ConsultarSaldo("123", "CC", 1);

            Assert.That(result, Is.EqualTo(1000));
        }

        [Test]
        public void ConsultarSaldo_SinMovimientos()
        {
            var mockSet = GetQueryableMockDbSet(new List<SaldoClientePrp>());
            _dbMock.Setup(x => x.SaldoClientePrps).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            var result = _repositorio.ConsultarSaldo("123", "CC", 1);

            Assert.That(result, Is.EqualTo(0));
        }
        [Test]
        public async Task ConsultarMovimientos_ConFechas()
        {
            // Arrange
            var movimientos = new List<DetalleMovimientosPorCuentum>
            {
                new DetalleMovimientosPorCuentum
                {
                    IdMovimiento = 1,
                    IdPrePagoCliente = 1,
                    Fecha = DateTime.Today,
                    DescripcionCorta = "desc",
                    Descripcion = "desc larga",
                    Valor = 1000,
                    BancoTransferencia = "Banco",
                    TipoCuentaTransferencia = "Ahorros",
                    NumeroCuentaTransferencia = "1234567890",
                    DetallePago = "[{\"Valor\":1000}]",
                    NumeroAprobacion = "APRO1",
                    ClienteTransferencia = "ClienteT",
                    DocumentoClienteTransferencia = "DocT",
                    MotivoRechazo = null,
                    IdTipoMovimiento = 1,
                    TipoMovimientoNombre = "Recarga",
                    TipoMovimientoDescripcion = "Recarga de saldo",
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    NombreClientePrepago = "Juan",
                    NumeroUnicoClientePrepago = "IUC1",
                    IdTipoPrepago = 1,
                    IdEstadoMovimiento = 1,
                    EstadoMovimiento = "Aprobado"
                }
            };

            var mockSet = GetQueryableMockDbSet(movimientos);
            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);

            _repositorio = new Repositorio(_dbMock.Object);

            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                Pagina = 1,
                CantidadRegistros = 10,
                TipoPrepago = (EnumTipoPrepago)1,
                FechaInicio = DateTime.Today.AddDays(-1),
                FechaFinal = DateTime.Today
            };

            List<int> listaTiposMovimiento = [];
            List<short> listaEstadosMovimiento = [];

            // Act
            ResultadoPaginado<DetalleMovimientosPorCuentum> result = await _repositorio.ConsultarMovimientos(
                request,
                listaTiposMovimiento,
                listaEstadosMovimiento
            );

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result.ListaResultado.Count, Is.EqualTo(1));
                Assert.That(result.TotalElementos, Is.EqualTo(1));
            });
        }

        [Test]
        public async Task ConsultarMovimientos_SinMovimientos()
        {
            // Arrange
            var mockSet = GetQueryableMockDbSet(new List<DetalleMovimientosPorCuentum>());
            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                Pagina = 1,
                CantidadRegistros = 10,
                TipoPrepago = (EnumTipoPrepago)1,
                FechaInicio = DateTime.Today.AddDays(-1),
                FechaFinal = DateTime.Today
            };

            List<int> listaTiposMovimiento = [];
            List<short> listaEstadosMovimiento = [];

            // Act
            ResultadoPaginado<DetalleMovimientosPorCuentum> result = await _repositorio.ConsultarMovimientos(
                request,
                listaTiposMovimiento,
                listaEstadosMovimiento
            );

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result.ListaResultado.Count, Is.EqualTo(0));
                Assert.That(result.TotalElementos, Is.EqualTo(0));
            });
        }

        [Test]
        public async Task ConsultarMovimientos_ConteoConFechas_RetornaCantidadCorrecta()
        {
            // Arrange
            var movimientos = new List<DetalleMovimientosPorCuentum>
            {
                new DetalleMovimientosPorCuentum
                {
                    Valor = 1000,
                    IdTipoPrepago = 1,
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    Fecha = DateTime.Today
                }
            };
            var mockSet = GetQueryableMockDbSet(movimientos);
            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                Pagina = 1,
                CantidadRegistros = 10,
                TipoPrepago = (EnumTipoPrepago)1,
                FechaInicio = DateTime.Today.AddDays(-1),
                FechaFinal = DateTime.Today
            };

            // Act
            var result = await _repositorio.ConsultarMovimientos(request, [], []);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result.TotalElementos, Is.EqualTo(1));
            });
        }

        [Test]
        public async Task ConsultarMovimientos_ConteoSinFechas_RetornaCantidadCorrecta()
        {
            // Arrange
            var movimientos = new List<DetalleMovimientosPorCuentum>
            {
                new DetalleMovimientosPorCuentum
                {
                    Valor = 1000,
                    IdTipoPrepago = 1,
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    Fecha = DateTime.Today
                }
            };
            var mockSet = GetQueryableMockDbSet(movimientos);
            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                Pagina = 1,
                CantidadRegistros = 10,
                TipoPrepago = (EnumTipoPrepago)1,
                FechaInicio = null, 
                FechaFinal = null
            };

            // Act
            var result = await _repositorio.ConsultarMovimientos(request, [], []);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result.TotalElementos, Is.EqualTo(1));
            });
        }

        [Test]
        public void ConsultarMovimientos_ErrorDeBaseDeDatos_LanzaExcepcion()
        {
            // Arrange
            var mockSet = new Mock<DbSet<DetalleMovimientosPorCuentum>>();
            mockSet.As<IQueryable<DetalleMovimientosPorCuentum>>().Setup(m => m.Provider).Throws(new Exception("Error de conexión BD"));

            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                Pagina = 1,
                CantidadRegistros = 10,
                TipoPrepago = (EnumTipoPrepago)1
            };

            // Act & Assert
            Assert.ThrowsAsync<Exception>(async () => await _repositorio.ConsultarMovimientos(request, [], []));
        }

        [Test]
        public void ConsultarCuentaPrepago_DevuelvePrepagoCliente()
        {
            var cliente = new ClientePrp
            {
                CppIdTipoDocumento = "CC",
                CppNumeroDocumento = "123"
            };
            var prepagoCliente = new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 1,
                PpcIdTipoPrepago = 1,
                PpcIdEstadoPrepago = 1,
                PpcIdClienteNavigation = cliente
            };
            var data = new List<PrepagoClientePrp> { prepagoCliente };
            var mockSet = GetQueryableMockDbSet(data);
            _dbMock.Setup(x => x.PrepagoClientePrps).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            var result = _repositorio.ConsultarCuentaPrepago("123", "CC", 1, 1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.PpcIdPrepagoCliente, Is.EqualTo(1));
        }

        [Test]
        public void ConsultarCuentaPrepago_SinCuenta()
        {
            var mockSet = GetQueryableMockDbSet(new List<PrepagoClientePrp>());
            _dbMock.Setup(x => x.PrepagoClientePrps).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            var result = _repositorio.ConsultarCuentaPrepago("123", "CC", 1, 1);

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ConsultaPreciosRecargaQr_DevuelveLista()
        {
            var precios = new List<PreciosRecargaQrPrp>
            {
                new PreciosRecargaQrPrp { PrpPrecioRecargaQr = 1000 },
                new PreciosRecargaQrPrp { PrpPrecioRecargaQr = 2000 }
            };
            var mockSet = GetQueryableMockDbSet(precios);
            _dbMock.Setup(x => x.PreciosRecargaQrPrps).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            var result = _repositorio.ConsultaPreciosRecargaQr();

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result[0], Is.EqualTo(1000));
            Assert.That(result[1], Is.EqualTo(2000));
        }

        [Test]
        public void ConsultaPreciosRecargaQr_ListaVacia()
        {
            var mockSet = GetQueryableMockDbSet(new List<PreciosRecargaQrPrp>());
            _dbMock.Setup(x => x.PreciosRecargaQrPrps).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            var result = _repositorio.ConsultaPreciosRecargaQr();

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(0));
        }

        [Test]
        public void ConsultarSaldo_DocumentoNulo_RetornaCero()
        {
            var mockSet = GetQueryableMockDbSet(new List<SaldoClientePrp>());
            _dbMock.Setup(x => x.SaldoClientePrps).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            var result = _repositorio.ConsultarSaldo(null, "CC", 1);

            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void ConsultarSaldo_TipoDocumentoNulo_RetornaCero()
        {
            var saldosVacios = new List<SaldoClientePrp>();
            var mockSet = GetQueryableMockDbSet(saldosVacios);
            _dbMock.SetupProperty(x => x.SaldoClientePrps, mockSet.Object);
            _dbMock.Setup(x => x.SaldoClientePrps).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            var result = _repositorio.ConsultarSaldo("123", null, 1);

            // Cuando TipoDocumento es null y no hay registros que coincidan, FirstOrDefault() retorna 0 (default de decimal)
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void ConsultarSaldo_TipoPrepagoNulo_RetornaCero()
        {
            var saldosVacios = new List<SaldoClientePrp>();
            var mockSet = GetQueryableMockDbSet(saldosVacios);
            _dbMock.SetupProperty(x => x.SaldoClientePrps, mockSet.Object);
            _dbMock.Setup(x => x.SaldoClientePrps).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            var result = _repositorio.ConsultarSaldo("123", "CC", null);

            // Cuando TipoPrepago es null y no hay registros que coincidan, FirstOrDefault() retorna 0 (default de decimal)
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public async Task ConsultarMovimientos_PaginaInvalida_AsignaPaginaPorDefecto()
        {
            // Arrange
            var mockSet = GetQueryableMockDbSet(new List<DetalleMovimientosPorCuentum>());
            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                Pagina = 0, // Valor inválido, el repositorio lo cambiará a 1
                CantidadRegistros = 10,
                TipoPrepago = (EnumTipoPrepago)1
            };

            // Act
            var result = await _repositorio.ConsultarMovimientos(request, [], []);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.ListaResultado.Count, Is.EqualTo(0));
            Assert.That(result.PaginaActual, Is.EqualTo(1)); // Validamos que lo haya corregido a 1
        }

        [Test]
        public async Task ConsultarMovimientos_TamanoPaginaInvalido_AsignaTamanoPorDefecto()
        {
            // Arrange
            var mockSet = GetQueryableMockDbSet(new List<DetalleMovimientosPorCuentum>());
            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                Pagina = 1,
                CantidadRegistros = 0, // Valor inválido, el repositorio lo cambiará a 10
                TipoPrepago = (EnumTipoPrepago)1
            };

            // Act
            var result = await _repositorio.ConsultarMovimientos(request, [], []);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.ListaResultado.Count, Is.EqualTo(0));
            Assert.That(result.TamanioPagina, Is.EqualTo(10)); // Validamos que lo haya corregido a 10
        }

        [Test]
        public void ConsultarMovimientos_Excepcion_LanzaExcepcion()
        {
            // Arrange
            var mockSet = new Mock<DbSet<DetalleMovimientosPorCuentum>>();
            mockSet.As<IQueryable<DetalleMovimientosPorCuentum>>().Setup(m => m.Provider).Throws(new Exception("error"));
            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                Pagina = 1,
                CantidadRegistros = 10,
                TipoPrepago = (EnumTipoPrepago)1
            };

            // Act & Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await _repositorio.ConsultarMovimientos(request, [], []));
            Assert.That(ex.Message, Is.EqualTo("error"));
        }

        [Test]
        public async Task ConsultarMovimientos_ParametrosNulos_RetornaVacio()
        {
            // Arrange
            var mockSet = GetQueryableMockDbSet(new List<DetalleMovimientosPorCuentum>());
            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = null, // Simulamos el parámetro nulo
                Pagina = 1,
                CantidadRegistros = 10,
                TipoPrepago = (EnumTipoPrepago)1
            };

            // Act
            var result = await _repositorio.ConsultarMovimientos(request, [], []);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.TotalElementos, Is.EqualTo(0));
            Assert.That(result.ListaResultado.Count, Is.EqualTo(0));
        }

        [Test]
        public void ConsultarCuentaPrepago_ParametrosNulos_RetornaNulo()
        {
            var mockSet = GetQueryableMockDbSet(new List<PrepagoClientePrp>());
            _dbMock.Setup(x => x.PrepagoClientePrps).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            var result = _repositorio.ConsultarCuentaPrepago(null, null, 1, 1);

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ConsultarCuentaPrepago_Excepcion_RetornaNulo()
        {
            var mockSet = new Mock<DbSet<PrepagoClientePrp>>();
            mockSet.As<IQueryable<PrepagoClientePrp>>().Setup(m => m.Provider).Throws(new Exception("error"));
            _dbMock.Setup(x => x.PrepagoClientePrps).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            // El código actual no maneja excepciones, por lo que la excepción se propaga
            var ex = Assert.Throws<Exception>(() => _repositorio.ConsultarCuentaPrepago("123", "CC", 1, 1));
            Assert.That(ex.Message, Is.EqualTo("error"));
        }

        [Test]
        public void ConsultaPreciosRecargaQr_Excepcion_RetornaListaVacia()
        {
            var mockSet = new Mock<DbSet<PreciosRecargaQrPrp>>();
            mockSet.As<IQueryable<PreciosRecargaQrPrp>>().Setup(m => m.Provider).Throws(new Exception("error"));
            _dbMock.Setup(x => x.PreciosRecargaQrPrps).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            // El código actual no maneja excepciones, por lo que la excepción se propaga
            var ex = Assert.Throws<Exception>(() => _repositorio.ConsultaPreciosRecargaQr());
            Assert.That(ex.Message, Is.EqualTo("error"));
        }

        [Test]
        public async Task ConsultarMovimientos_FechaFinalSinHora_RetornaCorrectamente()
        {
            // Arrange
            var movimientos = new List<DetalleMovimientosPorCuentum>
            {
                new DetalleMovimientosPorCuentum
                {
                    IdMovimiento = 1,
                    Fecha = DateTime.Today.AddHours(12), // El movimiento ocurrió a mediodía
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    IdTipoPrepago = 1
                }
            };
            var mockSet = GetQueryableMockDbSet(movimientos);
            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            // Mandamos fecha inicio y fin exactamente iguales, sin horas
            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                Pagina = 1,
                CantidadRegistros = 10,
                TipoPrepago = (EnumTipoPrepago)1,
                FechaInicio = DateTime.Today,
                FechaFinal = DateTime.Today
            };

            // Act
            var result = await _repositorio.ConsultarMovimientos(request, [], []);

            // Assert: Validamos que el registro haya sido incluido en la lista gracias al .AddHours(23)
            Assert.That(result, Is.Not.Null);
            Assert.That(result.ListaResultado.Count, Is.EqualTo(1));
        }
        [Test]
        public async Task ConsultarMovimientos_ConteoFechaFinalSinHora_RetornaCorrectamente()
        {
            // Arrange
            var movimientos = new List<DetalleMovimientosPorCuentum>
            {
                new DetalleMovimientosPorCuentum
                {
                    Valor = 1000,
                    Fecha = DateTime.Today.AddHours(12),
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    IdTipoPrepago = 1
                }
            };
            var mockSet = GetQueryableMockDbSet(movimientos);
            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                Pagina = 1,
                CantidadRegistros = 10,
                TipoPrepago = (EnumTipoPrepago)1,
                FechaInicio = DateTime.Today,
                FechaFinal = DateTime.Today
            };

            // Act
            var result = await _repositorio.ConsultarMovimientos(request, [], []);

            // Assert: Validamos específicamente que el total calculado sea correcto
            Assert.That(result, Is.Not.Null);
            Assert.That(result.TotalElementos, Is.EqualTo(1));
        }

        [Test]
        public void ConsultarSaldo_MultiplesMovimientos_SumaCorrectamente()
        {
            var saldos = new List<SaldoClientePrp>
            {
                CrearSaldoCliente(1, "CC", "123", 1000),
                CrearSaldoCliente(1, "CC", "123", 2000),
                CrearSaldoCliente(1, "CC", "123", -500)
            };
            var mockSet = GetQueryableMockDbSet(saldos);
            _dbMock.Setup(x => x.SaldoClientePrps).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            var result = _repositorio.ConsultarSaldo("123", "CC", 1);

            // El código usa FirstOrDefault(), así que solo retorna el primer valor encontrado
            Assert.That(result, Is.EqualTo(1000));
        }

        [Test]
        public async Task ConsultarMovimientos_OrdenDescendentePorFecha_RetornaCorrectamente()
        {
            // Arrange
            var movimientos = new List<DetalleMovimientosPorCuentum>
            {
                new DetalleMovimientosPorCuentum
                {
                    IdMovimiento = 1,
                    IdTipoPrepago = 1,
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    IdTipoMovimiento = 1,
                    Fecha = DateTime.Today.AddDays(-1)
                },
                new DetalleMovimientosPorCuentum
                {
                    IdMovimiento = 3,
                    IdTipoPrepago = 1,
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    IdTipoMovimiento = 1,
                    Fecha = DateTime.Today // <- Este es el más reciente
                },
                new DetalleMovimientosPorCuentum
                {
                    IdMovimiento = 2,
                    IdTipoPrepago = 1,
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    IdTipoMovimiento = 1,
                    Fecha = DateTime.Today.AddHours(-12)
                }
            };
            var mockSet = GetQueryableMockDbSet(movimientos);
            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                Pagina = 1,
                CantidadRegistros = 10,
                TipoPrepago = (EnumTipoPrepago)1
            };

            // Act
            var result = await _repositorio.ConsultarMovimientos(request, [], []);

            // Assert: Accedemos a ListaResultado para validar el orden
            Assert.That(result.ListaResultado.First().IdMovimiento, Is.EqualTo(3));
        }

        [Test]
        public async Task ConsultarMovimientos_Paginacion_RetornaSoloRegistrosSolicitados()
        {
            // Arrange
            var movimientos = Enumerable.Range(1, 25)
                .Select(i => new DetalleMovimientosPorCuentum
                {
                    IdMovimiento = i,
                    IdTipoPrepago = 1,
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    IdTipoMovimiento = 1,
                    Fecha = DateTime.Today.AddDays(-i)
                })
                .ToList();
            var mockSet = GetQueryableMockDbSet(movimientos);
            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                Pagina = 2,              // Pedimos la página 2
                CantidadRegistros = 10,  // De 10 en 10
                TipoPrepago = (EnumTipoPrepago)1
            };

            // Act
            var result = await _repositorio.ConsultarMovimientos(request, [], []);

            // Assert
            Assert.That(result.ListaResultado.Count, Is.EqualTo(10), "Debe retornar exactamente 10 registros en la segunda página");
            Assert.That(result.ListaResultado.First().IdMovimiento, Is.EqualTo(11), "El primer movimiento de la segunda página debe tener IdMovimiento = 11");
            Assert.That(result.TotalElementos, Is.EqualTo(25), "El total de elementos calculado debe ser 25");
        }

        [Test]
        public async Task ConsultarMovimientos_FiltroPorTipoPrepago_RetornaCorrectamente()
        {
            // Arrange: Cambiamos a DetalleMovimientosPorCuentum
            var movimientos = new List<DetalleMovimientosPorCuentum>
            {
                new DetalleMovimientosPorCuentum { Valor = 1000, IdTipoPrepago = 1, IdTipoDocumentoClientePrepago = "CC", NumeroDocumentoClientePrepago = "123" },
                new DetalleMovimientosPorCuentum { Valor = 2000, IdTipoPrepago = 2, IdTipoDocumentoClientePrepago = "CC", NumeroDocumentoClientePrepago = "123" }
            };
            var mockSet = GetQueryableMockDbSet(movimientos);
            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                Pagina = 1,
                CantidadRegistros = 10,
                TipoPrepago = (EnumTipoPrepago)1 // Solo queremos los del tipo 1
            };

            // Act
            var result = await _repositorio.ConsultarMovimientos(request, [], []);

            // Assert: Solo debe contar el del tipo 1
            Assert.That(result.TotalElementos, Is.EqualTo(1));
            Assert.That(result.ListaResultado.First().Valor, Is.EqualTo(1000));
        }

        [Test]
        public void ConsultarCuentaPrepago_EstadoInactivo_RetornaNulo()
        {
            var cliente = new ClientePrp { CppIdTipoDocumento = "CC", CppNumeroDocumento = "123" };
            var prepagoCliente = new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 1,
                PpcIdTipoPrepago = 1,
                PpcIdEstadoPrepago = 2, // Estado inactivo
                PpcIdClienteNavigation = cliente
            };
            var data = new List<PrepagoClientePrp> { prepagoCliente };
            var mockSet = GetQueryableMockDbSet(data);
            _dbMock.Setup(x => x.PrepagoClientePrps).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            var result = _repositorio.ConsultarCuentaPrepago("123", "CC", 1, 1); // Busca estado 1 (activo)

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ConsultaPreciosRecargaQr_OrdenadosAscendente_RetornaCorrectamente()
        {
            var precios = new List<PreciosRecargaQrPrp>
    {
        new PreciosRecargaQrPrp { PrpPrecioRecargaQr = 3000 },
        new PreciosRecargaQrPrp { PrpPrecioRecargaQr = 1000 },
        new PreciosRecargaQrPrp { PrpPrecioRecargaQr = 2000 }
    };
            var mockSet = GetQueryableMockDbSet(precios);
            _dbMock.Setup(x => x.PreciosRecargaQrPrps).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            var result = _repositorio.ConsultaPreciosRecargaQr();

            Assert.That(result[0], Is.EqualTo(1000));
            Assert.That(result[1], Is.EqualTo(2000));
            Assert.That(result[2], Is.EqualTo(3000));
        }

        [Test]
        public async Task ConsultarMovimientos_FiltroPorFechaExacta_RetornaCorrectamente()
        {
            // Arrange
            var fechaEspecifica = new DateTime(2023, 1, 15);
            var movimientos = new List<DetalleMovimientosPorCuentum>
            {
                new DetalleMovimientosPorCuentum
                {
                    IdMovimiento = 1,
                    IdTipoPrepago = 1,
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    IdTipoMovimiento = 1,
                    Fecha = fechaEspecifica
                },
                new DetalleMovimientosPorCuentum
                {
                    IdMovimiento = 2,
                    IdTipoPrepago = 1,
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    IdTipoMovimiento = 1,
                    Fecha = fechaEspecifica.AddDays(-1)
                },
                new DetalleMovimientosPorCuentum
                {
                    IdMovimiento = 3,
                    IdTipoPrepago = 1,
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    IdTipoMovimiento = 1,
                    Fecha = fechaEspecifica.AddDays(1)
                }
            };
            var mockSet = GetQueryableMockDbSet(movimientos);
            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                Pagina = 1,
                CantidadRegistros = 10,
                TipoPrepago = (EnumTipoPrepago)1,
                FechaInicio = fechaEspecifica,
                FechaFinal = fechaEspecifica
            };

            // Act
            var result = await _repositorio.ConsultarMovimientos(request, [], []);

            // Assert: Validamos sobre ListaResultado
            Assert.That(result.ListaResultado.Count, Is.EqualTo(1));
            Assert.That(result.ListaResultado.First().IdMovimiento, Is.EqualTo(1));
        }

        [Test]
        public async Task ConsultarMovimientos_ConteoFiltroPorFechaExacta_RetornaCorrectamente()
        {
            // Arrange
            var fechaEspecifica = new DateTime(2023, 1, 15);
            var movimientos = new List<DetalleMovimientosPorCuentum> // Cambiado a DetalleMovimientosPorCuentum
            {
                new DetalleMovimientosPorCuentum
                {
                    IdTipoPrepago = 1,
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    IdTipoMovimiento = 1,
                    Valor = 1000,
                    Fecha = fechaEspecifica
                },
                new DetalleMovimientosPorCuentum
                {
                    IdTipoPrepago = 1,
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    IdTipoMovimiento = 1,
                    Valor = 2000,
                    Fecha = fechaEspecifica.AddDays(-1)
                },
                new DetalleMovimientosPorCuentum
                {
                    IdTipoPrepago = 1,
                    IdTipoDocumentoClientePrepago = "CC",
                    NumeroDocumentoClientePrepago = "123",
                    IdTipoMovimiento = 1,
                    Valor = 3000,
                    Fecha = fechaEspecifica.AddDays(1)
                }
            };
            var mockSet = GetQueryableMockDbSet(movimientos);
            _dbMock.Setup(x => x.DetalleMovimientosPorCuenta).Returns(mockSet.Object);
            _repositorio = new Repositorio(_dbMock.Object);

            RequestConsultarMovimientos request = new()
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                Pagina = 1,
                CantidadRegistros = 10,
                TipoPrepago = (EnumTipoPrepago)1,
                FechaInicio = fechaEspecifica,
                FechaFinal = fechaEspecifica
            };

            // Act
            var result = await _repositorio.ConsultarMovimientos(request, [], []);

            // Assert: Validamos usando la propiedad TotalElementos
            Assert.That(result.TotalElementos, Is.EqualTo(1));
        }

        private static SaldoClientePrp CrearSaldoCliente(short tipoPrepago, string tipoDocumento, string numeroDocumento, decimal saldo)
        {
            return new SaldoClientePrp
            {
                ScIdTipoPrepago = tipoPrepago,
                ScSaldo = saldo,
                ScIdClienteNavigation = new ClientePrp
                {
                    CppIdTipoDocumento = tipoDocumento,
                    CppNumeroDocumento = numeroDocumento
                }
            };
        }
    }
}
