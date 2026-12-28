using _2.DescuentoContratoDatos.ModelosPrepago;
using _3.DescuentoNegocio;
using _4.DescuentoDatos.Interface;
using _6.DescuentoTransversal.Cache;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Entidades.ProcesamientoAutomatico;
using _6.DescuentoTransversal.Entidades.ProyeccionDescuento;
using _6.DescuentoTransversal.Enumerables;
using _6.DescuentoTransversal.Interface;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Net;


namespace _7.DescuentoNUnit.DescuentoNegocio
{
    public class NegocioProcesamientoAutomaticoTest
    {
        private Mock<IRepositorio> _repositorioMock;
        private Mock<IRedisCacheServicio> _redisMock;
        private Mock<IUtilidades> _utilidadesMock;
        private Mock<IAwsParameterStoreService> _awsParameterStore;
        private IConfiguration _configuration;
        private Mock<IIntegraciones> _integracionesMock;
        private Mock<IDescuentosCache> _descuentosCacheMock;
        private NegocioProcesamientoAutomatico _negocio;

        [SetUp]
        public void Setup()
        {
            _repositorioMock = new Mock<IRepositorio>();
            _redisMock = new Mock<IRedisCacheServicio>();
            _utilidadesMock = new Mock<IUtilidades>();
            _awsParameterStore = new Mock<IAwsParameterStoreService>();
            
            // Crear configuración real para evitar problemas con GetRequiredSection
            var configData = new Dictionary<string, string>
            {
                { "ServiciosExternos:UrlCuentaEnviosCloud", "https://api.test.com/" },
                { "ProcesamientoAutomatico:CantidadRegistrosProcesamiento", "100" },
                { "ServiciosExternos:ParametroTiempoCacheRedis", "NombreParametroAWS" }
            };
            _configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(configData)
                .Build();
            
            _integracionesMock = new Mock<IIntegraciones>();
            _descuentosCacheMock = new Mock<IDescuentosCache>();
            _negocio = new NegocioProcesamientoAutomatico(
                _repositorioMock.Object,
                _utilidadesMock.Object,
                _configuration,
                _integracionesMock.Object,
                _descuentosCacheMock.Object,
                _redisMock.Object,
                _awsParameterStore.Object);
        }

        #region EjecucionDescuentoAutomaticoHoy Tests

        [Test]
        public async Task EjecucionDescuentoAutomaticoHoy_Exitoso_RetornaOk()
        {
            // Arrange
            DateTime fechaHoy = new(2025, 12, 15);
            var historial = CrearHistorialEjecucion(1, fechaHoy.AddDays(-30), fechaHoy);
            var usuarios = CrearListaUsuariosInterpay();
            var rangos = CrearListaRangosDetalle();

            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaHoy);
            _repositorioMock
                .Setup(r => r.ObtenerPeriodoEjecucion(It.IsAny<DateTime>(), It.IsAny<EnumEstadoHistorialEjecucion>()))
                .ReturnsAsync(historial);
            
            // Usar SetupSequence para evitar bucle infinito
            _repositorioMock
                .SetupSequence(r => r.ConsultarUsuariosInterpayPaginado(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>()))
                .ReturnsAsync(usuarios)
                .ReturnsAsync(new List<PrepagoClientePrp>());

            _repositorioMock
                .Setup(r => r.ActualizarHistoricoEjecucionDescuentoAutomatico(It.IsAny<HistorialEjecucionDescuentoAutomaticoPrp>()))
                .Returns(Task.CompletedTask);
            _repositorioMock
                .Setup(r => r.ConsultarReglaDetallePorIdPeriodoAsync(historial.HedIdPeriodo))
                .ReturnsAsync(rangos);
            _repositorioMock
                .Setup(r => r.LimpiarDescuentosExistentes(It.IsAny<List<UsuarioConteoEnviosInterpay>> (), It.IsAny<HistorialEjecucionDescuentoAutomaticoPrp>()))
                .Returns(Task.CompletedTask);


            var respuestaConteo = new Respuesta<List<UsuarioConteoEnviosInterpay>>
            {
                OperacionExitosa = true,
                Resultado = new List<UsuarioConteoEnviosInterpay>
                {
                    new UsuarioConteoEnviosInterpay
                    {
                        IdPrepagoCliente = 1,
                        NumeroIdentificacion = "123456",
                        IdTipoIdentificacion = "CC",
                        CantidadGuias = 50,
                        Monto = 500000m
                    }
                }
            };


            _descuentosCacheMock
                .Setup(c => c.CreateKey(It.IsAny<EnumLlavesCache>(), It.IsAny<object[]>()))
                .Returns("cache-key");

            _descuentosCacheMock
                .Setup(c => c.ClearCache(It.IsAny<string>()));

            // Act
            _repositorioMock
                .Setup(r => r.LimpiarDescuentosExistentes(It.IsAny<List<UsuarioConteoEnviosInterpay>>(), It.IsAny<HistorialEjecucionDescuentoAutomaticoPrp>()))
                .Returns(Task.CompletedTask);
            RespuestaGeneral<bool> resultado = await _negocio.EjecucionDescuentoAutomaticoHoy();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Mensaje, Does.Contain("Se aplicaron descuentos a"));
            });
        }

        [Test]
        public async Task EjecucionDescuentoAutomaticoHoy_SinPeriodo_RetornaNotFound()
        {
            // Arrange
            DateTime fechaHoy = new(2025, 12, 15);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaHoy);
            _repositorioMock
                .Setup(r => r.ObtenerPeriodoEjecucion(It.IsAny<DateTime>(), It.IsAny<EnumEstadoHistorialEjecucion>()))
                .ReturnsAsync((HistorialEjecucionDescuentoAutomaticoPrp?)null);

            // Act
            RespuestaGeneral<bool> resultado = await _negocio.EjecucionDescuentoAutomaticoHoy();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Mensaje, Does.Contain("No se encontraron periodos para ejecutar"));
            });
        }

        [Test]
        public async Task EjecucionDescuentoAutomaticoHoy_SinUsuarios_RetornaNotFound()
        {
            // Arrange
            DateTime fechaHoy = new(2025, 12, 15);
            var historial = CrearHistorialEjecucion(1, fechaHoy.AddDays(-30), fechaHoy);
            var rangos = CrearListaRangosDetalle();

            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaHoy);
            _repositorioMock
                .Setup(r => r.ObtenerPeriodoEjecucion(It.IsAny<DateTime>(), It.IsAny<EnumEstadoHistorialEjecucion>()))
                .ReturnsAsync(historial);
            _repositorioMock
                .Setup(r => r.ConsultarReglaDetallePorIdPeriodoAsync(historial.HedIdPeriodo))
                .ReturnsAsync(rangos);
            _repositorioMock
                .Setup(r => r.ConsultarUsuariosInterpayPaginado(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new List<PrepagoClientePrp>());
            _repositorioMock
                .Setup(r => r.ActualizarHistoricoEjecucionDescuentoAutomatico(It.IsAny<HistorialEjecucionDescuentoAutomaticoPrp>()))
                .Returns(Task.CompletedTask);
            _repositorioMock
                .Setup(r => r.ConsultarReglaDetallePorIdPeriodoAsync(historial.HedIdPeriodo))
                .ReturnsAsync(CrearListaRangosDetalle());
            _repositorioMock
                .Setup(r => r.ConsultarUsuariosInterpayPaginado(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new List<PrepagoClientePrp>());

            // Act
            RespuestaGeneral<bool> resultado = await _negocio.EjecucionDescuentoAutomaticoHoy();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Mensaje, Does.Contain("No se encontraron usuarios Interpay para aplicar descuento"));
            });
        }

        [Test]
        public async Task EjecucionDescuentoAutomaticoHoy_Error_RetornaInternalServerError()
        {
            // Arrange
            DateTime fechaHoy = new(2025, 12, 15);
            var historial = CrearHistorialEjecucion(1, fechaHoy.AddDays(-30), fechaHoy);
            var rangos = CrearListaRangosDetalle();

            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaHoy);
            _repositorioMock
                .Setup(r => r.ObtenerPeriodoEjecucion(It.IsAny<DateTime>(), It.IsAny<EnumEstadoHistorialEjecucion>()))
                .ReturnsAsync(historial);
            _repositorioMock
                .Setup(r => r.ConsultarReglaDetallePorIdPeriodoAsync(historial.HedIdPeriodo))
                .ReturnsAsync(rangos);
            _repositorioMock
                .Setup(r => r.ActualizarHistoricoEjecucionDescuentoAutomatico(It.IsAny<HistorialEjecucionDescuentoAutomaticoPrp>()))
                .Returns(Task.CompletedTask);
            _repositorioMock
                .Setup(r => r.ConsultarReglaDetallePorIdPeriodoAsync(historial.HedIdPeriodo))
                .ReturnsAsync(CrearListaRangosDetalle());
            
            _repositorioMock
                .Setup(r => r.ConsultarUsuariosInterpayPaginado(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>()))
                .ThrowsAsync(new Exception("Value cannot be null"));

            // Act
            RespuestaGeneral<bool> resultado = await _negocio.EjecucionDescuentoAutomaticoHoy();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
                Assert.That(resultado.Mensaje, Does.Contain("Value cannot be null"));
            });

            // Verificar que se actualizó el historial con estado Fallido
            _repositorioMock.Verify(r => r.ActualizarHistoricoEjecucionDescuentoAutomatico(
                It.Is<HistorialEjecucionDescuentoAutomaticoPrp>(h =>
                    h.HedIdEstadoHistorialEjecucion == (short)EnumEstadoHistorialEjecucion.Fallido)),
                Times.AtLeastOnce);
        }

        #endregion

        #region EjecucionDescuentoAutomaticoPorFecha Tests

        [Test]
        public async Task EjecucionDescuentoAutomaticoPorFecha_Exitoso_RetornaOk()
        {
            // Arrange
            DateTime fechaEjecucion = new(2025, 12, 10);
            var historial = CrearHistorialEjecucion(1, fechaEjecucion.AddDays(-30), fechaEjecucion);
            var usuarios = CrearListaUsuariosInterpay();
            var rangos = CrearListaRangosDetalle();

            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaEjecucion);
            _repositorioMock
                .Setup(r => r.ObtenerPeriodoEjecucion(It.IsAny<DateTime>(), It.IsAny<EnumEstadoHistorialEjecucion>()))
                .ReturnsAsync(historial);
            
            _repositorioMock
                .SetupSequence(r => r.ConsultarUsuariosInterpayPaginado(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>()))
                .ReturnsAsync(usuarios)
                .ReturnsAsync(new List<PrepagoClientePrp>());

            _repositorioMock
                .Setup(r => r.ActualizarHistoricoEjecucionDescuentoAutomatico(It.IsAny<HistorialEjecucionDescuentoAutomaticoPrp>()))
                .Returns(Task.CompletedTask);
            _repositorioMock
                .Setup(r => r.ConsultarReglaDetallePorIdPeriodoAsync(historial.HedIdPeriodo))
                .ReturnsAsync(rangos);
            _repositorioMock
                .Setup(r => r.LimpiarDescuentosExistentes(It.IsAny<List<UsuarioConteoEnviosInterpay>>(), It.IsAny<HistorialEjecucionDescuentoAutomaticoPrp>()))
                .Returns(Task.CompletedTask);


            var respuestaConteo = new Respuesta<List<UsuarioConteoEnviosInterpay>>
            {
                OperacionExitosa = true,
                Resultado = new List<UsuarioConteoEnviosInterpay>
                {
                    new UsuarioConteoEnviosInterpay
                    {
                        IdPrepagoCliente = 1,
                        NumeroIdentificacion = "123456",
                        IdTipoIdentificacion = "CC",
                        CantidadGuias = 50,
                        Monto = 500000m
                    }
                }
            };


            _descuentosCacheMock
                .Setup(c => c.CreateKey(It.IsAny<EnumLlavesCache>(), It.IsAny<object[]>()))
                .Returns("cache-key");

            // Act
            RespuestaGeneral<bool> resultado = await _negocio.EjecucionDescuentoAutomaticoPorFecha(fechaEjecucion);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Mensaje, Does.Contain("Se aplicaron descuentos a"));
            });
        }

        [Test]
        public async Task EjecucionDescuentoAutomaticoPorFecha_SinPeriodo_RetornaNotFound()
        {
            // Arrange
            DateTime fechaEjecucion = new(2025, 12, 10);
            _repositorioMock
                .Setup(r => r.ObtenerPeriodoEjecucion(It.IsAny<DateTime>(), It.IsAny<EnumEstadoHistorialEjecucion>()))
                .ReturnsAsync((HistorialEjecucionDescuentoAutomaticoPrp?)null);

            // Act
            RespuestaGeneral<bool> resultado = await _negocio.EjecucionDescuentoAutomaticoPorFecha(fechaEjecucion);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Mensaje, Does.Contain("No se encontraron periodos para ejecutar"));
            });
        }

        [Test]
        public async Task EjecucionDescuentoAutomaticoPorFecha_SinUsuarios_RetornaNotFound()
        {
            // Arrange
            DateTime fechaEjecucion = new(2025, 12, 10);
            var historial = CrearHistorialEjecucion(1, fechaEjecucion.AddDays(-30), fechaEjecucion);
            var rangos = CrearListaRangosDetalle();

            _repositorioMock
                .Setup(r => r.ObtenerPeriodoEjecucion(It.IsAny<DateTime>(), It.IsAny<EnumEstadoHistorialEjecucion>()))
                .ReturnsAsync(historial);
            _repositorioMock
                .Setup(r => r.ConsultarReglaDetallePorIdPeriodoAsync(historial.HedIdPeriodo))
                .ReturnsAsync(rangos);
            _repositorioMock
                .Setup(r => r.ConsultarUsuariosInterpayPaginado(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new List<PrepagoClientePrp>());
            _repositorioMock
                .Setup(r => r.ActualizarHistoricoEjecucionDescuentoAutomatico(It.IsAny<HistorialEjecucionDescuentoAutomaticoPrp>()))
                .Returns(Task.CompletedTask);
            _repositorioMock
                .Setup(r => r.ConsultarReglaDetallePorIdPeriodoAsync(historial.HedIdPeriodo))
                .ReturnsAsync(CrearListaRangosDetalle());
            _repositorioMock
                .Setup(r => r.ConsultarUsuariosInterpayPaginado(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new List<PrepagoClientePrp>());

            // Act
            RespuestaGeneral<bool> resultado = await _negocio.EjecucionDescuentoAutomaticoPorFecha(fechaEjecucion);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Mensaje, Does.Contain("No se encontraron usuarios Interpay para aplicar descuento"));
            });
        }

        [Test]
        public async Task EjecucionDescuentoAutomaticoPorFecha_Error_RetornaInternalServerError()
        {
            // Arrange
            DateTime fechaEjecucion = new(2025, 12, 10);
            DateTime fechaActual = new(2025, 12, 10);
            var historial = CrearHistorialEjecucion(1, fechaEjecucion.AddDays(-30), fechaEjecucion);
            var rangos = CrearListaRangosDetalle();

            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaActual);
            _repositorioMock
                .Setup(r => r.ObtenerPeriodoEjecucion(It.IsAny<DateTime>(), It.IsAny<EnumEstadoHistorialEjecucion>()))
                .ReturnsAsync(historial);
            _repositorioMock
                .Setup(r => r.ConsultarReglaDetallePorIdPeriodoAsync(historial.HedIdPeriodo))
                .ReturnsAsync(rangos);
            _repositorioMock
                .Setup(r => r.ActualizarHistoricoEjecucionDescuentoAutomatico(It.IsAny<HistorialEjecucionDescuentoAutomaticoPrp>()))
                .Returns(Task.CompletedTask);
            _repositorioMock
                .Setup(r => r.ConsultarReglaDetallePorIdPeriodoAsync(historial.HedIdPeriodo))
                .ReturnsAsync(CrearListaRangosDetalle());
            _repositorioMock
                .Setup(r => r.ConsultarUsuariosInterpayPaginado(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>()))
                .ThrowsAsync(new Exception("Error de conexión"));

            // Act
            RespuestaGeneral<bool> resultado = await _negocio.EjecucionDescuentoAutomaticoPorFecha(fechaEjecucion);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
                Assert.That(resultado.Mensaje, Does.Contain("Error de conexión"));
            });

            // Verificar que se actualizó el historial con estado Fallido
            _repositorioMock.Verify(r => r.ActualizarHistoricoEjecucionDescuentoAutomatico(
                It.Is<HistorialEjecucionDescuentoAutomaticoPrp>(h =>
                    h.HedIdEstadoHistorialEjecucion == (short)EnumEstadoHistorialEjecucion.Fallido)),
                Times.AtLeastOnce);
        }

        #endregion

        [Test]
        public async Task EvaluarDescuentosCliente_DatosEnCache_RetornaExitosoDesdeCache()
        {
            RequestEvaluarBeneficiosCliente request = new()
            {
                NumeroDocumento = "123456789",
                TipoDocumento = (EnumTipoDocumento)1,
                TipoPrepago = (EnumTipoPrepago)1,
                Concepto = EnumConceptoDescuento.Flete
            };

            ResponseDescuentoBeneficio datosCache = new();

            _redisMock
                .Setup(x => x.ObtenerDatos<ResponseDescuentoBeneficio>(It.IsAny<string>()))
                .ReturnsAsync(datosCache);

            // Act
            RespuestaGeneral<ResponseDescuentoBeneficio> resultado = await _negocio.EvaluarDescuentosCliente(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Descripcion, Is.EqualTo("Exitoso (Desde Caché)"));
                Assert.That(resultado.Resultado, Is.Not.Null);
            });

            _repositorioMock.Verify(x => x.ConsultarPeriodoActualDescuento(), Times.Never);
        }

        [Test]
        public async Task EvaluarDescuentosCliente_SinPeriodoActivo_RetornaError500()
        {
            // Arrange

            RequestEvaluarBeneficiosCliente request = new()
            {
                NumeroDocumento = "123456789",
                TipoDocumento = (EnumTipoDocumento)1,
                TipoPrepago = (EnumTipoPrepago)1,
                Concepto = EnumConceptoDescuento.Flete
            };

            _redisMock
                .Setup(x => x.ObtenerDatos<ResponseDescuentoBeneficio>(It.IsAny<string>()))
                .ReturnsAsync((ResponseDescuentoBeneficio?)null);

            _repositorioMock
                .Setup(x => x.ConsultarPeriodoActualDescuento())
                .ReturnsAsync((PeriodoDescuento?)null);

            // Act
            var resultado = await _negocio.EvaluarDescuentosCliente(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
                Assert.That(resultado.Mensaje, Does.Contain("No se encontró un periodo de descuento"));
                Assert.That(resultado.Resultado, Is.Null);
            });
        }

        [Test]
        public async Task EvaluarDescuentosCliente_ErrorAlConsultarEnvios_RetornaError500()
        {
            // Arrange
            RequestEvaluarBeneficiosCliente request = new()
            {
                NumeroDocumento = "123456789",
                TipoDocumento = (EnumTipoDocumento)1,
                TipoPrepago = (EnumTipoPrepago)1,
                Concepto = EnumConceptoDescuento.Flete
            };
            PeriodoDescuento periodoActivo = new() 
            {
                IdPeriodo = 1,
                FechaInicioPeriodo = DateTime.Now.AddDays(-10),
                FechaFinPeriodo = DateTime.Now.AddDays(10)
            };

            _redisMock
                .Setup(x => x.ObtenerDatos<ResponseDescuentoBeneficio>(It.IsAny<string>()))
                .ReturnsAsync((ResponseDescuentoBeneficio?)null);

            _repositorioMock
                .Setup(x => x.ConsultarPeriodoActualDescuento())
                .ReturnsAsync(periodoActivo);

            var respuestaEnviosVacia = new Respuesta<List<UsuarioConteoEnviosInterpay>>
            {
                Resultado = new List<UsuarioConteoEnviosInterpay>()
            };

            _integracionesMock
                .Setup(x => x.SolicitarTokenKeycloak(It.IsAny<Func<string, Task<Respuesta<List<UsuarioConteoEnviosInterpay>>?>>>()))
                .ReturnsAsync(respuestaEnviosVacia);

            // Act
            var resultado = await _negocio.EvaluarDescuentosCliente(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
                Assert.That(resultado.Mensaje, Does.Contain("Ocurrió un error al consultar el histórico de envíos"));
            });
        }

        [Test]
        public async Task EvaluarDescuentosCliente_FlujoExitoso_CalculaYGuardaEnCache()
        {
            // Arrange
            RequestEvaluarBeneficiosCliente request = new()
            {
                NumeroDocumento = "123456789",
                TipoDocumento = (EnumTipoDocumento)1,
                TipoPrepago = (EnumTipoPrepago)1,
                Concepto = EnumConceptoDescuento.Flete
            };

            PeriodoDescuento periodoActivo = new()
            {
                IdPeriodo = 1,
                FechaInicioPeriodo = DateTime.Now.AddDays(-10),
                FechaFinPeriodo = DateTime.Now.AddDays(10)
            };

            Respuesta<List<UsuarioConteoEnviosInterpay>> respuestaEnvios = new()
            {
                Resultado = [new UsuarioConteoEnviosInterpay { CantidadGuias = 25 }]
            };

            List<ConceptoDescuentoDto> conceptosFlete =
            [
                new ConceptoDescuentoDto { IdConcepto = 2, NombreConcepto = "Flete", PorcentajeDescuento = 10 }
            ];

            List<RangoDescuento> rangosDisponibles =
            [
                new () { IdRango = 1, EnviosRequeridosMinimos = 1, EnviosRequeridosMaximos = 20, Cumplido = false, Conceptos = conceptosFlete },
                new () { IdRango = 2, EnviosRequeridosMinimos = 21, EnviosRequeridosMaximos = 40, Cumplido = false, Conceptos = conceptosFlete },
                new () { IdRango = 3, EnviosRequeridosMinimos = 41, EnviosRequeridosMaximos = 60, Cumplido = false, Conceptos = conceptosFlete }
            ];

            string llaveSimulada = "Prepago:Descuentos:CC:123456789:PortalClientes";

            _redisMock
                .Setup(x => x.ObtenerDatos<ResponseDescuentoBeneficio>(llaveSimulada))
                .ReturnsAsync((ResponseDescuentoBeneficio?)null);

            _repositorioMock
                .Setup(x => x.ConsultarPeriodoActualDescuento())
                .ReturnsAsync(periodoActivo);

            _integracionesMock
                .Setup(x => x.SolicitarTokenKeycloak(It.IsAny<Func<string, Task<Respuesta<List<UsuarioConteoEnviosInterpay>>?>>>()))
                .ReturnsAsync(respuestaEnvios);

            _repositorioMock
                .Setup(x => x.ConsultarRangosPorPeriodo(periodoActivo.IdPeriodo))
                .ReturnsAsync(rangosDisponibles);

            _awsParameterStore
                .Setup(x => x.GetParameterCacheAsync(It.IsAny<string>()))
                .ReturnsAsync("24");

            _redisMock
                .Setup(x => x.GuardarDatos(llaveSimulada, It.IsAny<ResponseDescuentoBeneficio>(), It.IsAny<TimeSpan>()))
                .Returns(Task.CompletedTask);

            // Act
            RespuestaGeneral<ResponseDescuentoBeneficio> resultado = await _negocio.EvaluarDescuentosCliente(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Descripcion, Is.EqualTo("Exitoso"));
                Assert.That(resultado.Resultado, Is.Not.Null);

                ResponseDescuentoBeneficio respuesta = resultado.Resultado!;

                Assert.That(respuesta.TotalEnviosRealizados, Is.EqualTo(25));
                Assert.That(respuesta.EnviosFaltantesSiguienteRango, Is.EqualTo(16));
                Assert.That(respuesta.SiguienteDescuento, Is.EqualTo(10));

                RangoDescuento? rangoGanador = respuesta.RangosDisponibles.FirstOrDefault(r => r.IdRango == 2);
                Assert.That(rangoGanador!.Cumplido, Is.True);
            });

            _redisMock.Verify(x =>
                x.GuardarDatos(llaveSimulada, It.IsAny<ResponseDescuentoBeneficio>(), TimeSpan.FromHours(24)), Times.Once);
        }

        #region Helpers

        private static HistorialEjecucionDescuentoAutomaticoPrp CrearHistorialEjecucion(int periodoId, DateTime fechaInicio, DateTime fechaFin)
        {
            return new HistorialEjecucionDescuentoAutomaticoPrp
            {
                HedId = 1,
                HedIdPeriodo = periodoId,
                HedFechaInicioPeriodo = fechaInicio,
                HedFechaFinPeriodo = fechaFin,
                HedIdEstadoHistorialEjecucion = (short)EnumEstadoHistorialEjecucion.Pendiente,
                HedUsuarioEjecutor = "Sistema",
                HedRegistrosProcesados = 0
            };
        }

        private static List<PrepagoClientePrp> CrearListaUsuariosInterpay()
        {
            // Fecha de creación debe ser anterior al periodo para que DiasActivo sea mayor
            DateTime fechaCreacionCliente = new DateTime(2024, 1, 1);
            var cliente = new ClientePrp
            {
                CppIdCliente = 1,
                CppNumeroDocumento = "123456",
                CppIdTipoDocumento = "CC",
                CppPrimerNombre = "Juan",
                CppPrimerApellido = "Pérez",
                CppFechaCreacion = fechaCreacionCliente,
                CppUsuarioCreacion = "test"
            };

            return new List<PrepagoClientePrp>
            {
                new PrepagoClientePrp
                {
                    PpcIdPrepagoCliente = 1,
                    PpcIdCliente = cliente.CppIdCliente,
                    PpcIdTipoPrepago = (short)EnumTipoPrepago.PortalClientes,
                    PpcIdEstadoPrepago = (short)EnumEstadoPrepago.Activo,
                    PpcIdClienteNavigation = cliente
                }
            };
        }

        private static List<RangoDetalle> CrearListaRangosDetalle()
        {
            return new List<RangoDetalle>
            {
                new RangoDetalle
                {
                    IdRango = 1,
                    RangoDesde = 1,
                    RangoHasta = 100,
                    RangoDesdePromedio = 0.1m,
                    RangoHastaPromedio = 5.0m,
                    Conceptos = new List<RangoConceptoDetalle>
                    {
                        new RangoConceptoDetalle
                        {
                            IdConcepto = 1,
                            CodigoConcepto = "FLETE",
                            NombreConcepto = "Flete",
                            PorcentajeDescuento = 10m
                        }
                    }
                }
            };
        }

        #endregion
    }
}
