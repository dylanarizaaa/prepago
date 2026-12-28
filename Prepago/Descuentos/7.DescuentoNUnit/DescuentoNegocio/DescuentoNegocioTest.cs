using _2.DescuentoContratoDatos.ModelosPrepago;
using _3.DescuentoNegocio;
using _4.DescuentoDatos.Interface;
using _6.DescuentoTransversal.Cache;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Enumerables;
using _6.DescuentoTransversal.Diccionario;
using _6.DescuentoTransversal.Interface;
using _6.DescuentoTransversal.Generico;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace _7.DescuentoNUnit.DescuentoNegocio
{
    public class DescuentoNegocioTest
    {
        private Mock<IRepositorio> _repositorioMock;
        private Mock<IUtilidades> _utilidadesMock;
        private Mock<IConfiguration> _configurationMock; 
        private Mock<IIntegraciones> _integracionesMock;
        private Mock<IDescuentosCache> _descuentosCacheMock;
        private Negocio _negocio;

        [SetUp]
        public void Setup()
        {
            _repositorioMock = new Mock<IRepositorio>();
            _utilidadesMock = new Mock<IUtilidades>();
            _configurationMock = new Mock<IConfiguration>();
            _integracionesMock = new Mock<IIntegraciones>();
            _descuentosCacheMock = new Mock<IDescuentosCache>();
            _negocio = new Negocio(_repositorioMock.Object, _utilidadesMock.Object, _configurationMock.Object, _integracionesMock.Object, _descuentosCacheMock.Object);
        }

        #region DescuentoPersonalizado

        [Test]
        public async Task AgregarDescuento_RetornaOkCuandoRepositorioConfirma()
        {
            const string usuarioEsperado = "test-user";
            DateTime fechaColombia = new(2025, 12, 15);
            PrepagoClientePrp cliente = CrearCuentaPrepago("123456", fechaColombia);

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuarioEsperado);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaColombia);

            RequestDescuento request = new ()
            {
                IdCliente = 99,
                Acta = "ACTA-123",
                FechaVigencia = new DateTime(2026, 1, 1),
                ConceptoDescuento =
                [
                    new() { IdConcepto = 10, PorcentajeDescuentoConcepto = 12.5m }
                ]
            };

            _repositorioMock
                .Setup(r => r.ConsultarCuentaPrepagoXIdClientePrepago(request.IdCliente))
                .ReturnsAsync(cliente);

            _descuentosCacheMock
                .Setup(c => c.CreateKey(It.IsAny<EnumLlavesCache>(), It.IsAny<object[]>()))
                .Returns("cache-key");

            _descuentosCacheMock
                .Setup(c => c.ClearCache(It.IsAny<string>()));

            _repositorioMock
                .Setup(r => r.AgregarDescuento(
                    It.IsAny<DescuentoInterPayPrp>(),
                    It.IsAny<List<DescuentoConceptoInterpayPrp>>(),
                    It.IsAny<string>()))
                .ReturnsAsync(true);

            RespuestaGeneral<bool> resultado = await _negocio.AgregarDescuento(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.Mensaje, Is.EqualTo("Se agrega descuento correctamente"));
            });

            _repositorioMock.Verify(r => r.AgregarDescuento(
                It.Is<DescuentoInterPayPrp>(d =>
                    d.DipIdPrepagoCliente == request.IdCliente &&
                    d.DipActa == request.Acta &&
                    d.DipFechaVigencia == request.FechaVigencia &&
                    d.DipUsuarioCreacion == usuarioEsperado &&
                    d.DipFecha == fechaColombia),
                It.Is<List<DescuentoConceptoInterpayPrp>>(lista =>
                    lista.Count == request.ConceptoDescuento.Count &&
                    lista.All(dc =>
                        dc.DciIdConcepto == request.ConceptoDescuento.First().IdConcepto &&
                        dc.DciPorcentajeDescuento == request.ConceptoDescuento.First().PorcentajeDescuentoConcepto &&
                        dc.DciFechaVigencia == request.FechaVigencia &&
                        dc.DciFechaCreacion == fechaColombia &&
                        dc.DciUsuarioCreacion == usuarioEsperado)),
                usuarioEsperado), Times.Once);
        }

        [Test]
        public async Task AgregarDescuento_RetornaErrorCuandoRepositorioFalla()
        {
            const string usuarioEsperado = "otro-usuario";
            DateTime fechaColombia = new(2025, 12, 16);
            PrepagoClientePrp cliente = CrearCuentaPrepago("654321", fechaColombia);

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuarioEsperado);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaColombia);

            RequestDescuento request = new ()
            {
                IdCliente = 100,
                Acta = "ACTA-456",
                FechaVigencia = new DateTime(2026, 2, 1),
                ConceptoDescuento =
                [
                    new() { IdConcepto = 22, PorcentajeDescuentoConcepto = 5m }
                ]
            };

            _repositorioMock
                .Setup(r => r.ConsultarCuentaPrepagoXIdClientePrepago(request.IdCliente))
                .ReturnsAsync(cliente);

            _descuentosCacheMock
                .Setup(c => c.CreateKey(It.IsAny<EnumLlavesCache>(), It.IsAny<object[]>()))
                .Returns("cache-key");

            _descuentosCacheMock
                .Setup(c => c.ClearCache(It.IsAny<string>()));

            _repositorioMock
                .Setup(r => r.AgregarDescuento(It.IsAny<DescuentoInterPayPrp>(), It.IsAny<List<DescuentoConceptoInterpayPrp>>(), usuarioEsperado))
                .ReturnsAsync(false);

            RespuestaGeneral<bool> resultado = await _negocio.AgregarDescuento(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.UnprocessableEntity));
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.Mensaje, Is.EqualTo("Error al agregar descuento personalizado"));
            });

            _repositorioMock.Verify(r => r.AgregarDescuento(
                It.Is<DescuentoInterPayPrp>(d => d.DipIdPrepagoCliente == request.IdCliente),
                It.IsAny<List<DescuentoConceptoInterpayPrp>>(),
                usuarioEsperado), Times.Once);
        }

        [Test]
        public async Task ConsultarUltimoDescuentoxIdentificacion_ClienteNoExiste_RetornaNoContent()
        {
            const string numeroDocumento = "111111";
                                                                                                                                                                                                                                                                                                                                                                                            
            _descuentosCacheMock
                .Setup(c => c.CreateKey(It.IsAny<EnumLlavesCache>(), It.IsAny<object[]>()))
                .Returns("cache-key-cliente");

            _descuentosCacheMock
                .Setup(c => c.GetOrCreateCachedValueAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<Task<PrepagoClientePrp?>>>(),
                    It.IsAny<TimeSpan?>()))
                .ReturnsAsync((PrepagoClientePrp?)null);

            _repositorioMock
                .Setup(r => r.ConsultarCuentaPrepago(
                    numeroDocumento,                                     
                    EnumTipoDocumento.CC,
                    (short)EnumTipoPrepago.PortalClientes,
                    (short)EnumEstadoPrepago.Activo))
                .ReturnsAsync((PrepagoClientePrp?)null);

            RespuestaGeneral<ResponseClienteDescuentoConsumoExterno> resultado =
                await _negocio.ConsultarUltimoDescuentoxIdentificacion(numeroDocumento, EnumTipoDocumento.CC);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
                Assert.That(resultado.Mensaje, Is.EqualTo("El cliente no existe o no se encuentra activo"));
                Assert.That(resultado.Descripcion, Is.EqualTo("No se encontraron registros válidos del cliente"));
                Assert.That(resultado.Resultado, Is.Not.Null);
            });
        }

        [Test]
        public async Task ConsultarUltimoDescuentoxIdentificacion_DescuentoAutomatico_MapeaConceptos()
        {
            const string numeroDocumento = "123456";
            DateTime fechaHoy = new(2025, 12, 15);
            PrepagoClientePrp cliente = CrearCuentaPrepago(numeroDocumento, fechaHoy);
            DescuentoInterPayPrp descuentoAutomatico = CrearDescuentoAutomatico(fechaHoy, "ACTA-AUTO", "FLETE", 15m);

            _descuentosCacheMock
                .Setup(c => c.CreateKey(It.IsAny<EnumLlavesCache>(), It.IsAny<object[]>()))
                .Returns((EnumLlavesCache key, object[] args) => $"cache-key-{key}-{string.Join("-", args)}");

            _descuentosCacheMock
                .Setup(c => c.GetOrCreateCachedValueAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<Task<PrepagoClientePrp?>>>(),
                    It.IsAny<TimeSpan?>()))
                .Returns<string, Func<Task<PrepagoClientePrp?>>, TimeSpan?>(async (key, callback, duration) => await callback());

            _descuentosCacheMock
                .Setup(c => c.GetOrCreateCachedValueAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<Task<ResponseDescuentoConsumoExterno?>>>(),
                    It.IsAny<TimeSpan?>()))
                .Returns<string, Func<Task<ResponseDescuentoConsumoExterno?>>, TimeSpan?>(async (key, callback, duration) => await callback());

            _repositorioMock
                .Setup(r => r.ConsultarCuentaPrepago(
                    numeroDocumento,
                    EnumTipoDocumento.CC,
                    (short)EnumTipoPrepago.PortalClientes,
                    (short)EnumEstadoPrepago.Activo))
                .ReturnsAsync(cliente);

            _repositorioMock
                .Setup(r => r.ConsultarUltimoDescuentoxIdentificacion(numeroDocumento, EnumTipoDocumento.CC, EnumTipoPrepago.PortalClientes))
                .ReturnsAsync(descuentoAutomatico);

            RespuestaGeneral<ResponseClienteDescuentoConsumoExterno> resultado =
                await _negocio.ConsultarUltimoDescuentoxIdentificacion(numeroDocumento, EnumTipoDocumento.CC);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado!.Cliente, Is.Not.Null);
                Assert.That(resultado.Resultado.Descuento, Is.Not.Null);
                Assert.That(resultado.Resultado.Descuento.Conceptos, Is.Not.Empty);
                Assert.That(resultado.Resultado.Descuento.Conceptos[0].CodigoConcepto, Is.EqualTo("FLETE"));
                Assert.That(resultado.Resultado.Descuento.Conceptos[0].Porcentaje, Is.EqualTo(15m));
                Assert.That(resultado.Resultado.Descuento.Acta, Is.EqualTo("ACTA-AUTO"));
            });
        }

        [Test]
        public async Task ConsultarUltimoDescuentoxIdentificacion_DescuentoPersonalizado_MapeaConceptos()
        {
            const string numeroDocumento = "234567";
            DateTime fechaHoy = new(2025, 12, 15);
            PrepagoClientePrp cliente = CrearCuentaPrepago(numeroDocumento, fechaHoy);
            DescuentoInterPayPrp descuentoPersonalizado = CrearDescuentoPersonalizado(fechaHoy, "ACTA-PERS", "SEGURO", 20m);

            _descuentosCacheMock
                .Setup(c => c.CreateKey(It.IsAny<EnumLlavesCache>(), It.IsAny<object[]>()))
                .Returns((EnumLlavesCache key, object[] args) => $"cache-key-{key}-{string.Join("-", args)}");

            _descuentosCacheMock
                .Setup(c => c.GetOrCreateCachedValueAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<Task<PrepagoClientePrp?>>>(),
                    It.IsAny<TimeSpan?>()))
                .Returns<string, Func<Task<PrepagoClientePrp?>>, TimeSpan?>(async (key, callback, duration) => await callback());

            _descuentosCacheMock
                .Setup(c => c.GetOrCreateCachedValueAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<Task<ResponseDescuentoConsumoExterno?>>>(),
                    It.IsAny<TimeSpan?>()))
                .Returns<string, Func<Task<ResponseDescuentoConsumoExterno?>>, TimeSpan?>(async (key, callback, duration) => await callback());

            _repositorioMock
                .Setup(r => r.ConsultarCuentaPrepago(
                    numeroDocumento,
                    EnumTipoDocumento.CC,
                    (short)EnumTipoPrepago.PortalClientes,
                    (short)EnumEstadoPrepago.Activo))
                .ReturnsAsync(cliente);

            _repositorioMock
                .Setup(r => r.ConsultarUltimoDescuentoxIdentificacion(numeroDocumento, EnumTipoDocumento.CC, EnumTipoPrepago.PortalClientes))
                .ReturnsAsync(descuentoPersonalizado);

            RespuestaGeneral<ResponseClienteDescuentoConsumoExterno> resultado =
                await _negocio.ConsultarUltimoDescuentoxIdentificacion(numeroDocumento, EnumTipoDocumento.CC);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado!.Cliente, Is.Not.Null);
                Assert.That(resultado.Resultado.Descuento, Is.Not.Null);
                Assert.That(resultado.Resultado.Descuento.Conceptos, Is.Not.Empty);
                Assert.That(resultado.Resultado.Descuento.Conceptos[0].CodigoConcepto, Is.EqualTo("SEGURO"));
                Assert.That(resultado.Resultado.Descuento.Conceptos[0].Porcentaje, Is.EqualTo(20m));
                Assert.That(resultado.Resultado.Descuento.Acta, Is.EqualTo("ACTA-PERS"));
            });
        }

        [Test]
        public async Task ConsultarUltimoDescuentoxIdentificacion_SinDescuento_AplicaDescuentoBase()
        {
            const string numeroDocumento = "345678";
            DateTime fechaHoy = new(2025, 12, 15);
            PrepagoClientePrp cliente = CrearCuentaPrepago(numeroDocumento, fechaHoy);

            _descuentosCacheMock
                .Setup(c => c.CreateKey(It.IsAny<EnumLlavesCache>(), It.IsAny<object[]>()))
                .Returns((EnumLlavesCache key, object[] args) => $"cache-key-{key}-{string.Join("-", args)}");

            _descuentosCacheMock
                .Setup(c => c.GetOrCreateCachedValueAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<Task<PrepagoClientePrp?>>>(),
                    It.IsAny<TimeSpan?>()))
                .Returns<string, Func<Task<PrepagoClientePrp?>>, TimeSpan?>(async (key, callback, duration) => await callback());

            _descuentosCacheMock
                .Setup(c => c.GetOrCreateCachedValueAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<Task<ResponseDescuentoConsumoExterno?>>>(),
                    It.IsAny<TimeSpan?>()))
                .Returns<string, Func<Task<ResponseDescuentoConsumoExterno?>>, TimeSpan?>(async (key, callback, duration) => await callback());

            _repositorioMock
                .Setup(r => r.ConsultarCuentaPrepago(
                    numeroDocumento,
                    EnumTipoDocumento.CC,
                    (short)EnumTipoPrepago.PortalClientes,
                    (short)EnumEstadoPrepago.Activo))
                .ReturnsAsync(cliente);

            _repositorioMock
                .Setup(r => r.ConsultarUltimoDescuentoxIdentificacion(numeroDocumento, EnumTipoDocumento.CC, EnumTipoPrepago.PortalClientes))
                .ReturnsAsync((DescuentoInterPayPrp?)null);

            var parametrosDescuentoBase = new List<ParametrosPrepagoPrp>
            {
                new() { PprIdParametro = EnumParametros.AplicarDescuentoBasePrepago.ToString(), PprValorParametro = "1" },
                new() { PprIdParametro = EnumParametros.DescuentoPrepagoBase.ToString(), PprValorParametro = "10" },
                new() { PprIdParametro = EnumParametros.NombreDescuentoBase.ToString(), PprValorParametro = "Descuento Base" },
                new() { PprIdParametro = EnumParametros.ConceptoDescuentoBase.ToString(), PprValorParametro = "Flete" }
            };
            _repositorioMock
                .Setup(r => r.ConsultarParametros(It.IsAny<List<string>>()))
                .Returns(parametrosDescuentoBase); // Si este método también pasó a ser asíncrono, cambia .Returns a .ReturnsAsync

            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaHoy);

            RespuestaGeneral<ResponseClienteDescuentoConsumoExterno> resultado =
                await _negocio.ConsultarUltimoDescuentoxIdentificacion(numeroDocumento, EnumTipoDocumento.CC);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado!.Cliente, Is.Not.Null);
                Assert.That(resultado.Resultado.Descuento, Is.Not.Null);
                Assert.That(resultado.Resultado.Descuento.Conceptos, Is.Not.Empty);
                Assert.That(resultado.Resultado.Descuento.Conceptos[0].CodigoConcepto, Is.EqualTo("Flete"));
                Assert.That(resultado.Resultado.Descuento.Conceptos[0].Porcentaje, Is.EqualTo(10));
            });
        }

        [Test]
        public async Task ConsultarUltimoDescuentoxIdentificacion_SinDescuento_SinDescuentoBaseActivo()
        {
            const string numeroDocumento = "456789";
            DateTime fechaHoy = new(2025, 12, 15);
            PrepagoClientePrp cliente = CrearCuentaPrepago(numeroDocumento, fechaHoy);

            _descuentosCacheMock
                .Setup(c => c.CreateKey(It.IsAny<EnumLlavesCache>(), It.IsAny<object[]>()))
                .Returns((EnumLlavesCache key, object[] args) => $"cache-key-{key}-{string.Join("-", args)}");

            _descuentosCacheMock
                .Setup(c => c.GetOrCreateCachedValueAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<Task<PrepagoClientePrp?>>>(),
                    It.IsAny<TimeSpan?>()))
                .Returns<string, Func<Task<PrepagoClientePrp?>>, TimeSpan?>(async (key, callback, duration) => await callback());

            _descuentosCacheMock
                .Setup(c => c.GetOrCreateCachedValueAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<Task<ResponseDescuentoConsumoExterno?>>>(),
                    It.IsAny<TimeSpan?>()))
                .Returns<string, Func<Task<ResponseDescuentoConsumoExterno?>>, TimeSpan?>(async (key, callback, duration) => await callback());

            _repositorioMock
                .Setup(r => r.ConsultarCuentaPrepago(
                    numeroDocumento,
                    EnumTipoDocumento.CC,
                    (short)EnumTipoPrepago.PortalClientes,
                    (short)EnumEstadoPrepago.Activo))
                .ReturnsAsync(cliente);

            _repositorioMock
                .Setup(r => r.ConsultarUltimoDescuentoxIdentificacion(numeroDocumento, EnumTipoDocumento.CC, EnumTipoPrepago.PortalClientes))
                .ReturnsAsync((DescuentoInterPayPrp?)null);

            var parametrosSinDescuentoBase = new List<ParametrosPrepagoPrp>
            {
                new() { PprIdParametro = EnumParametros.AplicarDescuentoBasePrepago.ToString(), PprValorParametro = "0" }
            };
            _repositorioMock
                .Setup(r => r.ConsultarParametros(It.IsAny<List<string>>()))
                .Returns(parametrosSinDescuentoBase);

            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaHoy);

            RespuestaGeneral<ResponseClienteDescuentoConsumoExterno> resultado =
                await _negocio.ConsultarUltimoDescuentoxIdentificacion(numeroDocumento, EnumTipoDocumento.CC);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado!.Cliente, Is.Not.Null);
                Assert.That(resultado.Resultado.Descuento, Is.Not.Null);
                Assert.That(resultado.Resultado.Descuento.Conceptos, Is.Empty);
            });
        }

        [Test]
        public async Task ListarDescuentosCliente_CuentaInexistente_RetornaNotFound()
        {
            RequestPaginarDescuentos request = new ()
            {
                NumeroIdentificacion = 987654,
                TipoIdentificacion = EnumTipoDocumento.CC,
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            _repositorioMock
                .Setup(r => r.ConsultarCuentaPrepago(
                    request.NumeroIdentificacion.ToString(),
                    request.TipoIdentificacion,
                    (short)EnumEstadoPrepago.Activo,
                    (short)EnumTipoDescuento.Personalizado))
                .ReturnsAsync((PrepagoClientePrp?)null);

            RespuestaGeneral<ResponseConsultaDescuentosPaginado> resultado = await _negocio.ListarDescuentosCliente(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Mensaje, Is.EqualTo("El cliente no tiene una cuenta prepago activa."));
                Assert.That(resultado.Descripcion, Is.EqualTo("Cuenta prepago no encontrada"));
            });

            _repositorioMock.Verify(r => r.ConsultarDescuentosIdCliente(It.IsAny<PrepagoClientePrp>(), It.IsAny<RequestPaginarDescuentos>()), Times.Never);
        }

        [Test]
        public async Task ListarDescuentosCliente_CuentaSinDescuentos_RetornaNotFound()
        {
            RequestPaginarDescuentos request = new ()
            {
                NumeroIdentificacion = 123321,
                TipoIdentificacion = EnumTipoDocumento.CC,
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            PrepagoClientePrp cuenta = CrearCuentaPrepago(request.NumeroIdentificacion.ToString(), DateTime.UtcNow);

            _repositorioMock
                .Setup(r => r.ConsultarCuentaPrepago(
                    request.NumeroIdentificacion.ToString(),
                    request.TipoIdentificacion,
                    (short)EnumEstadoPrepago.Activo,
                    (short)EnumTipoDescuento.Personalizado))
                .ReturnsAsync(cuenta);

            _repositorioMock
                .Setup(r => r.ConsultarDescuentosIdCliente(cuenta, request))
                .ReturnsAsync((ResponseConsultaDescuentosPaginado?)null);

            RespuestaGeneral<ResponseConsultaDescuentosPaginado> resultado = await _negocio.ListarDescuentosCliente(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Mensaje, Is.EqualTo("El cliente no tiene descuentos configurados."));
                Assert.That(resultado.Descripcion, Is.EqualTo("Descuentos no encontrados."));
            });
        }

        [Test]
        public async Task ListarDescuentosCliente_CuentaValida_RetornaOk()
        {
            var request = new RequestPaginarDescuentos
            {
                NumeroIdentificacion = 222333,
                TipoIdentificacion = EnumTipoDocumento.CC,
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            PrepagoClientePrp cuenta = CrearCuentaPrepago(request.NumeroIdentificacion.ToString(), DateTime.UtcNow);
            var listado = new ResultadoPaginado<ResponseDescuento>(new List<ResponseDescuento>
            {
                new ResponseDescuento
                {
                    IdDescuento = 1,
                    Acta = "ACTA-LIST",
                    TipoDescuento = EnumTipoDescuento.Personalizado,
                    FechaCambio = DateTime.UtcNow,
                    Estado = true,
                    NombreUsuarioGraba = "test"
                }
            }, 1, request.NumeroPagina, request.TamanoPagina);

            var respuestaEsperada = new ResponseConsultaDescuentosPaginado
            {
                Cliente = new ResponseCliente
                {
                    IdCliente = cuenta.PpcIdPrepagoCliente,
                    DocumentoCliente = cuenta.PpcIdClienteNavigation.CppNumeroDocumento,
                    NombreCliente = "Juan Pérez"
                },
                ListadoDescuentos = listado
            };

            _repositorioMock
                .Setup(r => r.ConsultarCuentaPrepago(
                    request.NumeroIdentificacion.ToString(),
                    request.TipoIdentificacion,
                    (short)EnumEstadoPrepago.Activo,
                    (short)EnumTipoDescuento.Personalizado))
                .ReturnsAsync(cuenta);

            _repositorioMock
                .Setup(r => r.ConsultarDescuentosIdCliente(cuenta, request))
                .ReturnsAsync(respuestaEsperada);

            RespuestaGeneral<ResponseConsultaDescuentosPaginado> resultado = await _negocio.ListarDescuentosCliente(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.SameAs(respuestaEsperada));
            });
        }

        [Test]
        public async Task ConsultaDetalleDescuento_SinDetalle_RetornaNotFound()
        {
            const long clienteId = 4;
            const int descuentoId = 999;

            _repositorioMock
                .Setup(r => r.ConsultarDetalleDescuento(clienteId, descuentoId))
                .ReturnsAsync((ResponseDescuentoDetalle?)null);

            RespuestaGeneral<ResponseDescuentoDetalle> resultado =
                await _negocio.ConsultaDetalleDescuento(clienteId, descuentoId);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.Null);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.Mensaje, Is.EqualTo("El descuento no cuenta con detalle"));
                Assert.That(resultado.Descripcion, Is.EqualTo("Fallido"));
            });

            _repositorioMock.Verify(r => r.ConsultarDetalleDescuento(clienteId, descuentoId), Times.Once);
        }

        [Test]
        public async Task ConsultaDetalleDescuento_ConDetalle_RetornaOk()
        {
            const long clienteId = 5;
            const int descuentoId = 111;
            ResponseDescuentoDetalle detalle = CrearDetalleDescuento();

            _repositorioMock
                .Setup(r => r.ConsultarDetalleDescuento(clienteId, descuentoId))
                .ReturnsAsync(detalle);

            RespuestaGeneral<ResponseDescuentoDetalle> resultado =
                await _negocio.ConsultaDetalleDescuento(clienteId, descuentoId);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.SameAs(detalle));
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.Mensaje, Is.EqualTo("Exitoso"));
                Assert.That(resultado.Descripcion, Is.EqualTo("Exitoso"));
            });

            _repositorioMock.Verify(r => r.ConsultarDetalleDescuento(clienteId, descuentoId), Times.Once);
        }

        [Test]
        public async Task EliminarDescuento_SinDescuentos_RetornaBadRequest()
        {
            const long clienteId = 1;

            _repositorioMock
                .Setup(r => r.ConsultarDescuentoExistentePorCliente(clienteId))
                .Returns(new List<DescuentoInterPayPrp>());

            RespuestaGeneral<bool> resultado = await _negocio.EliminarDescuento(clienteId);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.Mensaje, Is.EqualTo("El cliente no tiene descuentos personalizados actualmente"));
            });

            _repositorioMock.Verify(r => r.EliminarDescuento(It.IsAny<List<DescuentoInterPayPrp>>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task EliminarDescuento_RetornaOkCuandoRepositorioConfirma()
        {
            const long clienteId = 2;
            const string usuario = "usuario-borrar";
            DateTime fechaColombia = new(2025, 12, 15);
            PrepagoClientePrp cliente = CrearCuentaPrepago("222222", fechaColombia);
            List<DescuentoInterPayPrp> descuentos = new()
            {
                CrearDescuentoPersonalizado(DateTime.UtcNow.Date, "ACTA-BORRAR", "BOR-COD", 5m)
            };

            _repositorioMock
                .Setup(r => r.ConsultarDescuentoExistentePorCliente(clienteId))
                .Returns(descuentos);

            _repositorioMock
                .Setup(r => r.ConsultarCuentaPrepagoXIdClientePrepago(clienteId))
                .ReturnsAsync(cliente);

            _descuentosCacheMock
                .Setup(c => c.CreateKey(It.IsAny<EnumLlavesCache>(), It.IsAny<object[]>()))
                .Returns("cache-key");

            _descuentosCacheMock
                .Setup(c => c.ClearCache(It.IsAny<string>()));

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuario);

            _repositorioMock
                .Setup(r => r.EliminarDescuento(descuentos, usuario))
                .ReturnsAsync(true);

            RespuestaGeneral<bool> resultado = await _negocio.EliminarDescuento(clienteId);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.Mensaje, Is.EqualTo("Descuento Eliminado"));
            });

            _repositorioMock.Verify(r => r.EliminarDescuento(descuentos, usuario), Times.Once);
        }

        [Test]
        public async Task EliminarDescuento_RetornaBadRequestCuandoRepositorioFalla()
        {
            const long clienteId = 3;
            const string usuario = "usuario-falla";
            DateTime fechaColombia = new(2025, 12, 15);
            PrepagoClientePrp cliente = CrearCuentaPrepago("333333", fechaColombia);
            var descuentos = new List<DescuentoInterPayPrp>
            {
                CrearDescuentoPersonalizado(DateTime.UtcNow.Date, "ACTA-FALLA", "FALLA-COD", 3m)
            };

            _repositorioMock
                .Setup(r => r.ConsultarDescuentoExistentePorCliente(clienteId))
                .Returns(descuentos);

            _repositorioMock
                .Setup(r => r.ConsultarCuentaPrepagoXIdClientePrepago(clienteId))
                .ReturnsAsync(cliente);

            _descuentosCacheMock
                .Setup(c => c.CreateKey(It.IsAny<EnumLlavesCache>(), It.IsAny<object[]>()))
                .Returns("cache-key");

            _descuentosCacheMock
                .Setup(c => c.ClearCache(It.IsAny<string>()));

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuario);

            _repositorioMock
                .Setup(r => r.EliminarDescuento(descuentos, usuario))
                .ReturnsAsync(false);

            RespuestaGeneral<bool> resultado = await _negocio.EliminarDescuento(clienteId);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.Mensaje, Is.EqualTo("Error al eliminar descuento personalizado"));
            });

            _repositorioMock.Verify(r => r.EliminarDescuento(descuentos, usuario), Times.Once);
        }

        #endregion

        #region DescuentoAutomatico

        [Test]
        public void ObtenerListaDeConceptos_SinDatos_RetornaMensajeInformativo()
        {
            _repositorioMock
                .Setup(r => r.ConsultarConceptos())
                .Returns(new List<ConceptoDescuentoPrp>());

            RespuestaGeneral<List<ResponseConceptos>> resultado = _negocio.ObtenerListaDeConceptos();

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.Empty);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("No se encontraron conceptos creados."));
                Assert.That(resultado.Descripcion, Is.EqualTo("Consulta completada."));
            });

            _repositorioMock.Verify(r => r.ConsultarConceptos(), Times.Once);
        }

        [Test]
        public void ObtenerListaDeConceptos_ConDatos_RetornaListado()
        {
            var datosRepositorio = new List<ConceptoDescuentoPrp>
            {
                CrearConceptoPrp(1, "Concepto A"),
                CrearConceptoPrp(2, "Concepto B")
            };

            _repositorioMock
                .Setup(r => r.ConsultarConceptos())
                .Returns(datosRepositorio);

            RespuestaGeneral<List<ResponseConceptos>> resultado = _negocio.ObtenerListaDeConceptos();

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Has.Count.EqualTo(2));
                Assert.That(resultado.Mensaje, Is.EqualTo("Se encontraron 2 conceptos creados."));
                Assert.That(resultado.Descripcion, Is.EqualTo("Consulta exitosa."));
                Assert.That(resultado.Resultado[0].IdConcepto, Is.EqualTo(1));
                Assert.That(resultado.Resultado[1].NombreConcepto, Is.EqualTo("Concepto B"));
            });

            _repositorioMock.Verify(r => r.ConsultarConceptos(), Times.Once);
        }

        [Test]
        public async Task ConsultarRangosDescuentoPeriodo_SinReglas_RetornaNotFound()
        {
            const int periodoId = 5;

            // Sin reglas: lista vacía (el método usa response.Count == 0, no admite null)
            _repositorioMock
                .Setup(r => r.ConsultarReglaDetallePorIdPeriodoAsync(periodoId))
                .ReturnsAsync(new List<RangoDetalle>());

            RespuestaGeneral<List<RangoDetalle>> resultado = await _negocio.ConsultarRangosDescuentoPeriodo(periodoId);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.Null);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Mensaje, Is.EqualTo("Datos no encontrados."));
                Assert.That(resultado.Descripcion, Is.EqualTo("No se encontraron registros de ese periodo"));
            });

            _repositorioMock.Verify(r => r.ConsultarReglaDetallePorIdPeriodoAsync(periodoId), Times.Once);
        }

        [Test]
        public async Task ConsultarRangosDescuentoPeriodo_ConReglas_RetornaDatos()
        {
            const int periodoId = 10;
            var rangos = new List<RangoDetalle>
            {
                CrearRangoDetalle(100, 1, 5),
                CrearRangoDetalle(101, 6, 10)
            };

            _repositorioMock
                .Setup(r => r.ConsultarReglaDetallePorIdPeriodoAsync(periodoId))
                .ReturnsAsync(rangos);

            RespuestaGeneral<List<RangoDetalle>> resultado = await _negocio.ConsultarRangosDescuentoPeriodo(periodoId);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.SameAs(rangos));
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Se encontro una regla creada."));
                Assert.That(resultado.Descripcion, Is.EqualTo("Consulta exitosa."));
                Assert.That(resultado.Resultado, Has.Count.EqualTo(2));
            });

            _repositorioMock.Verify(r => r.ConsultarReglaDetallePorIdPeriodoAsync(periodoId), Times.Once);
        }

        [Test]
        public async Task InsertarPeriodoDescuento_FechaAnterior_RetornaBadRequest()
        {
            DateTime fechaSistema = new(2025, 12, 15);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaSistema);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            RequestRangoEnvioDescuento request = CrearRequestRangoEnvioDescuento(fechaSistema.AddDays(-1), fechaSistema.AddDays(4));

            RespuestaGeneral<bool> resultado = await _negocio.InsertarPeriodoDescuento(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.Mensaje, Is.EqualTo("Error"));
                Assert.That(resultado.Descripcion, Is.EqualTo(ApiMensajes.Routes[EnumMensajes.ErrorCreacionDiaAnterior]));
            });

            _repositorioMock.Verify(r => r.InsertarReglasConHistorial(It.IsAny<PeriodoEnviosDescuentoPrp>(), It.IsAny<List<HistorialEjecucionDescuentoAutomaticoPrp>>()), Times.Never);
            _integracionesMock.Verify(i => i.ConsultarEstructuraCorreo(), Times.Never);
        }

        [Test]
        public async Task InsertarPeriodoDescuento_ReglasActivas_RetornaAdvertencia()
        {
            DateTime fechaSistema = new(2025, 12, 15);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaSistema);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            RequestRangoEnvioDescuento request = CrearRequestRangoEnvioDescuento(fechaSistema.AddDays(5), fechaSistema.AddDays(12));

            _repositorioMock
                .Setup(r => r.ConsultarReglasSolapadas(It.IsAny<RequestRangoEnvioDescuento>(), It.IsAny<List<int>>()))
                .Returns(new List<RangoEnviosDescuentoPrp>
                {
            CrearReglaSolapada(10, EnumEstadoRangoDescuento.Pendiente)
                });

            RespuestaGeneral<bool> resultado = await _negocio.InsertarPeriodoDescuento(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.Accepted)); // 202
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.Mensaje, Is.EqualTo("Existen reglas activas que serán canceladas. ¿Desea continuar?"));
                Assert.That(resultado.Descripcion, Is.EqualTo("Se cancelarán 1 reglas existentes. Debe confirmar la anulación."));
            });

            _repositorioMock.Verify(r => r.ConsultarReglasSolapadas(
                It.IsAny<RequestRangoEnvioDescuento>(),
                It.Is<List<int>>(estados => estados.Contains((int)EnumEstadoRangoDescuento.Pendiente))),
                Times.Once);

            _repositorioMock.Verify(r => r.InsertarReglasConHistorial(It.IsAny<PeriodoEnviosDescuentoPrp>(), It.IsAny<List<HistorialEjecucionDescuentoAutomaticoPrp>>()), Times.Never);
            _repositorioMock.Verify(r => r.CancelarReglasExistentes(It.IsAny<List<int>>()), Times.Never);
            _integracionesMock.Verify(i => i.ConsultarEstructuraCorreo(), Times.Never);
        }

        [Test]
        public async Task InsertarPeriodoDescuento_Valido_PersisteYRetornaOk()
        {
            DateTime fechaSistema = new(2025, 12, 15);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaSistema);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            RequestRangoEnvioDescuento request = CrearRequestRangoEnvioDescuento(fechaSistema.AddDays(5), periodicidad: 2, diasPeriodo: 5);

            _repositorioMock
                .Setup(r => r.ConsultarReglasSolapadas(It.IsAny<RequestRangoEnvioDescuento>(), It.IsAny<List<int>>()))
                .Returns(new List<RangoEnviosDescuentoPrp>());

            _repositorioMock
                .Setup(r => r.InsertarReglasConHistorial(It.IsAny<PeriodoEnviosDescuentoPrp>(), It.IsAny<List<HistorialEjecucionDescuentoAutomaticoPrp>>()))
                .Returns(Task.CompletedTask);

            _integracionesMock
                .Setup(i => i.ConsultarEstructuraCorreo())
                .ReturnsAsync((RespuestaGeneral<List<ResponseMensajesNotificacion>>?)null);

            RespuestaGeneral<bool> resultado = await _negocio.InsertarPeriodoDescuento(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Mensaje, Is.EqualTo("Regla creada con éxito"));
                Assert.That(resultado.Descripcion, Is.EqualTo("Regla creada con éxito"));
            });

            _repositorioMock.Verify(r => r.ConsultarReglasSolapadas(
                It.IsAny<RequestRangoEnvioDescuento>(),
                It.Is<List<int>>(estados => estados.Contains((int)EnumEstadoRangoDescuento.Pendiente))),
                Times.Once);

            _repositorioMock.Verify(r => r.CancelarReglasExistentes(It.IsAny<List<int>>()), Times.Never);

            _repositorioMock.Verify(r => r.InsertarReglasConHistorial(
                It.Is<PeriodoEnviosDescuentoPrp>(periodo =>
                    periodo.PedIdForma == request.IdFormaDescuento &&
                    periodo.PedFechaInicio == request.FechaVigenciaDesde &&
                    periodo.PedFechaFin == request.FechaVigenciaHasta &&
                    periodo.RangoEnviosDescuentoPrps.Count == request.Rangos.Count),
                It.Is<List<HistorialEjecucionDescuentoAutomaticoPrp>>(historial =>
                    historial.Count == request.Periodicidad &&
                    historial[0].HedFechaInicioPeriodo == request.FechaVigenciaDesde)),
                Times.Once);

            _integracionesMock.Verify(i => i.ConsultarEstructuraCorreo(), Times.Once);
        }

        [Test]
        public async Task ConsultarHistoricoReglas_SinRegistros_RetornaNoContent()
        {
            var request = new RequestPaginarDatosHistorico
            {
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            ResultadoPaginado<ResponseReglasHistorico> paginado = ResultadoPaginado<ResponseReglasHistorico>.CrearPaginado(
                new List<ResponseReglasHistorico>(),
                request.NumeroPagina,
                request.TamanoPagina,
                0);

            _repositorioMock
                .Setup(r => r.ConsultarHistoricoReglas(request))
                .ReturnsAsync(paginado);

            RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>> resultado =
                await _negocio.ConsultarHistoricoReglas(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.Null);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
                Assert.That(resultado.Mensaje, Is.EqualTo("Datos no encontrados."));
                Assert.That(resultado.Descripcion, Is.EqualTo("No se encontraron registros en el histórico."));
            });

            _repositorioMock.Verify(r => r.ConsultarHistoricoReglas(request), Times.Once);
        }

        [Test]
        public async Task ConsultarHistoricoReglas_ConRegistros_NumeraCorrectamente()
        {
            var request = new RequestPaginarDatosHistorico
            {
                NumeroPagina = 1,
                TamanoPagina = 2
            };

            var registros = new List<ResponseReglasHistorico>
            {
                CrearResponseReglaHistorico(10),
                CrearResponseReglaHistorico(11)
            };

            ResultadoPaginado<ResponseReglasHistorico> paginado = ResultadoPaginado<ResponseReglasHistorico>.CrearPaginado(
                registros,
                request.NumeroPagina,
                request.TamanoPagina,
                registros.Count);

            _repositorioMock
                .Setup(r => r.ConsultarHistoricoReglas(request))
                .ReturnsAsync(paginado);

            RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>> resultado =
                await _negocio.ConsultarHistoricoReglas(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.SameAs(paginado));
                Assert.That(resultado.Resultado!.ListaResultado, Has.Count.EqualTo(2));
                Assert.That(resultado.Resultado.ListaResultado[0].Numero, Is.EqualTo(1));
                Assert.That(resultado.Resultado.ListaResultado[1].Numero, Is.EqualTo(2));
                Assert.That(resultado.Mensaje, Is.EqualTo("Se encontraron registros históricos."));
                Assert.That(resultado.Descripcion, Is.EqualTo("Consulta exitosa."));
            });

            _repositorioMock.Verify(r => r.ConsultarHistoricoReglas(request), Times.Once);
        }

        [Test]
        public async Task ConsultarReglasDescuento_SinRegistros_RetornaNotFound()
        {
            var request = new RequestPaginarDatos
            {
                NumeroPagina = 1,
                TamanoPagina = 5
            };

            ResultadoPaginado<ResponseReglasDescuento> paginado = ResultadoPaginado<ResponseReglasDescuento>.CrearPaginado(
                new List<ResponseReglasDescuento>(),
                request.NumeroPagina,
                request.TamanoPagina,
                0);

            _repositorioMock
                .Setup(r => r.ConsultarReglasDescuento(request))
                .ReturnsAsync(paginado);

            RespuestaGeneral<ResultadoPaginado<ResponseReglasDescuento>> resultado =
                await _negocio.ConsultarReglasDescuento(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.Null);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Mensaje, Is.EqualTo("Datos no encontrados."));
                Assert.That(resultado.Descripcion, Is.EqualTo("No se encontraron reglas pendientes."));
            });

            _repositorioMock.Verify(r => r.ConsultarReglasDescuento(request), Times.Once);
        }

        [Test]
        public async Task ConsultarReglasDescuento_ConRegistros_NumeraCorrectamente()
        {
            var request = new RequestPaginarDatos
            {
                NumeroPagina = 1,
                TamanoPagina = 3
            };

            var registros = new List<ResponseReglasDescuento>
            {
                CrearResponseRegla(13),
                CrearResponseRegla(14)
            };

            ResultadoPaginado<ResponseReglasDescuento> paginado = ResultadoPaginado<ResponseReglasDescuento>.CrearPaginado(
                registros,
                request.NumeroPagina,
                request.TamanoPagina,
                registros.Count);

            _repositorioMock
                .Setup(r => r.ConsultarReglasDescuento(request))
                .ReturnsAsync(paginado);

            RespuestaGeneral<ResultadoPaginado<ResponseReglasDescuento>> resultado =
                await _negocio.ConsultarReglasDescuento(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.SameAs(paginado));
                Assert.That(resultado.Resultado!.ListaResultado, Has.Count.EqualTo(2));
                Assert.That(resultado.Resultado.ListaResultado[0].Numero, Is.EqualTo(1));
                Assert.That(resultado.Resultado.ListaResultado[1].Numero, Is.EqualTo(2));
                Assert.That(resultado.Mensaje, Is.EqualTo("Se encontraron reglas pendientes."));
                Assert.That(resultado.Descripcion, Is.EqualTo("Consulta exitosa."));
            });

            _repositorioMock.Verify(r => r.ConsultarReglasDescuento(request), Times.Once);
        }

        [Test]
        public async Task ModificarEstadoRegla_PeriodoNoExiste_RetornaNotFound()
        {
            var request = new RequestDecisionRegla
            {
                IdPeriodo = 1,
                Estado = true
            };

            _repositorioMock
                .Setup(r => r.ObtenerPeriodoPorId(request.IdPeriodo))
                .ReturnsAsync((PeriodoEnviosDescuentoPrp?)null);

            RespuestaGeneral<bool> resultado = await _negocio.ModificarEstadoRegla(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Mensaje, Is.EqualTo("No se encontro el registro"));
                Assert.That(resultado.Descripcion, Is.EqualTo("No se encuentra el registro del Período de Descuento"));
                Assert.That(resultado.Resultado, Is.False);
            });

            _repositorioMock.Verify(r => r.ModificarEstadoRegla(It.IsAny<PeriodoEnviosDescuentoPrp>()), Times.Never);
        }

        [Test]
        public async Task ModificarEstadoRegla_Aprobacion_ActualizaYNotifica()
        {
            DateTime fecha = new(2025, 12, 15);
            var request = new RequestDecisionRegla
            {
                IdPeriodo = 3,
                Estado = true
            };

            PeriodoEnviosDescuentoPrp periodo = CrearPeriodo(request.IdPeriodo);
            periodo.RangoEnviosDescuentoPrps = new List<RangoEnviosDescuentoPrp>();
            periodo.HistorialEjecucionDescuentoAutomaticoPrps = new List<HistorialEjecucionDescuentoAutomaticoPrp>();

            _repositorioMock.Setup(r => r.ObtenerPeriodoPorId(request.IdPeriodo)).ReturnsAsync(periodo);
            _repositorioMock.Setup(r => r.ConsultarUsuariosANotificar(It.IsAny<bool>()))
                .ReturnsAsync(new List<NotificacionesUsuariosDescuentosPrp>());
            _repositorioMock.Setup(r => r.ConsultarListaUsuariosNotificacion())
                .ReturnsAsync(new List<NotificacionesUsuariosDescuentosPrp>());
            _repositorioMock.Setup(r => r.ConsultarTipoUsuarioANotificar())
                .ReturnsAsync(new List<NotificacionesUsuariosDescuentosPrp>());
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fecha);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-modifica");
            _repositorioMock.Setup(r => r.ConsultarReglasSolapadas(It.IsAny<RequestRangoEnvioDescuento>(), It.IsAny<List<int>>()))
                .Returns(new List<RangoEnviosDescuentoPrp>());

            _repositorioMock.Setup(r => r.ModificarEstadoRegla(It.IsAny<PeriodoEnviosDescuentoPrp>()))
                .Returns(Task.CompletedTask);

            _integracionesMock.Setup(i => i.ConsultarEstructuraCorreo())
                .ReturnsAsync(new RespuestaGeneral<List<ResponseMensajesNotificacion>>
                {
                    Error = false,
                    StatusCode = (int)HttpStatusCode.OK,
                    Resultado = new List<ResponseMensajesNotificacion>()
                });

            RespuestaGeneral<bool> resultado = await _negocio.ModificarEstadoRegla(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Mensaje, Is.EqualTo("Actualización exitosa"));
                Assert.That(resultado.Descripcion, Is.EqualTo("Regla aprobada correctamente."));
            });

            _repositorioMock.Verify(r => r.ModificarEstadoRegla(
                It.Is<PeriodoEnviosDescuentoPrp>(p =>
                    p.PedIdPeriodo == request.IdPeriodo &&
                    p.PedIdEstado == (int)EnumEstadoRangoDescuento.Aprobado &&
                    p.PedUsuarioModificacion == "usuario-modifica" &&
                    p.PedFechaModificacion == fecha)),
                Times.Once);
            _repositorioMock.Verify(r => r.ActualizarHistorialPorReglaRechazada(It.IsAny<int>()), Times.Never);
            _integracionesMock.Verify(i => i.ConsultarEstructuraCorreo(), Times.Once);
        }

        [Test]
        public async Task ModificarEstadoRegla_Rechazo_ActualizaHistorial()
        {
            DateTime fecha = new(2025, 12, 15);
            var request = new RequestDecisionRegla
            {
                IdPeriodo = 4,
                Estado = false,
                Comentario = "No cumple"
            };

            PeriodoEnviosDescuentoPrp periodo = CrearPeriodo(request.IdPeriodo);

            _repositorioMock.Setup(r => r.ObtenerPeriodoPorId(request.IdPeriodo)).ReturnsAsync(periodo);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fecha);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-modifica");

            _repositorioMock.Setup(r => r.ModificarEstadoRegla(It.IsAny<PeriodoEnviosDescuentoPrp>())).Returns(Task.CompletedTask);
            _repositorioMock.Setup(r => r.ActualizarHistorialPorReglaRechazada(request.IdPeriodo)).Returns(Task.CompletedTask);

            _integracionesMock.Setup(i => i.ConsultarEstructuraCorreo()).ReturnsAsync((RespuestaGeneral<List<ResponseMensajesNotificacion>>?)null);

            RespuestaGeneral<bool> resultado = await _negocio.ModificarEstadoRegla(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Descripcion, Is.EqualTo("Regla rechazada correctamente."));
            });

            _repositorioMock.Verify(r => r.ModificarEstadoRegla(
                It.Is<PeriodoEnviosDescuentoPrp>(p =>
                    p.PedIdPeriodo == request.IdPeriodo &&
                    p.PedIdEstado == (int)EnumEstadoRangoDescuento.Rechazado &&
                    p.PedObservacion == request.Comentario)),
                Times.Once);
            _repositorioMock.Verify(r => r.ActualizarHistorialPorReglaRechazada(request.IdPeriodo), Times.Once);
            _integracionesMock.Verify(i => i.ConsultarEstructuraCorreo(), Times.Once);
        }

        #endregion

        #region NotificacionUsuarios

        [Test]
        public async Task VerificarCorreoUsuario_UsuarioExisteConCorreo_RetornaTrue()
        {
            const string usuarioRed = "usuario-test";
            const string correo = "usuario@test.com";

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuarioRed);

            var usuarioExistente = new NotificacionesUsuariosDescuentosPrp
            {
                NudIdNotificacionUsuario = 1,
                NudCorreo = correo,
                NudUsuarioRedCorreo = usuarioRed,
                NudUsuarioCreacion = usuarioRed,
                NudFechaCreacion = DateTime.UtcNow
            };

            _repositorioMock
                .Setup(r => r.ConsultarUsuarioRedParametrizador(usuarioRed))
                .ReturnsAsync(usuarioExistente);

            RespuestaGeneral<bool> resultado = await _negocio.VerificarCorreoUsuario();

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("El usuario ya tiene un correo registrado."));
                Assert.That(resultado.Descripcion, Is.EqualTo("Verificacion de correo exitosa"));
            });

            _repositorioMock.Verify(r => r.ConsultarUsuarioRedParametrizador(usuarioRed), Times.Once);
            _utilidadesMock.Verify(u => u.ObtenerUsuario(), Times.Once);
        }

        [Test]
        public async Task VerificarCorreoUsuario_UsuarioExisteSinCorreo_RetornaFalse()
        {
            const string usuarioRed = "usuario-sin-correo";

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuarioRed);

            var usuarioExistente = new NotificacionesUsuariosDescuentosPrp
            {
                NudIdNotificacionUsuario = 2,
                NudCorreo = null!,
                NudUsuarioRedCorreo = usuarioRed,
                NudUsuarioCreacion = usuarioRed,
                NudFechaCreacion = DateTime.UtcNow
            };

            _repositorioMock
                .Setup(r => r.ConsultarUsuarioRedParametrizador(usuarioRed))
                .ReturnsAsync(usuarioExistente);

            RespuestaGeneral<bool> resultado = await _negocio.VerificarCorreoUsuario();

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("El usuario no tiene un correo registrado."));
                Assert.That(resultado.Descripcion, Is.EqualTo("Verificacion de correo exitosa"));
            });

            _repositorioMock.Verify(r => r.ConsultarUsuarioRedParametrizador(usuarioRed), Times.Once);
        }

        [Test]
        public async Task VerificarCorreoUsuario_UsuarioExisteConCorreoVacio_RetornaFalse()
        {
            const string usuarioRed = "usuario-correo-vacio";

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuarioRed);

            var usuarioExistente = new NotificacionesUsuariosDescuentosPrp
            {
                NudIdNotificacionUsuario = 3,
                NudCorreo = string.Empty,
                NudUsuarioRedCorreo = usuarioRed,
                NudUsuarioCreacion = usuarioRed,
                NudFechaCreacion = DateTime.UtcNow
            };

            _repositorioMock
                .Setup(r => r.ConsultarUsuarioRedParametrizador(usuarioRed))
                .ReturnsAsync(usuarioExistente);

            RespuestaGeneral<bool> resultado = await _negocio.VerificarCorreoUsuario();

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("El usuario no tiene un correo registrado."));
                Assert.That(resultado.Descripcion, Is.EqualTo("Verificacion de correo exitosa"));
            });

            _repositorioMock.Verify(r => r.ConsultarUsuarioRedParametrizador(usuarioRed), Times.Once);
        }

        [Test]
        public async Task VerificarCorreoUsuario_UsuarioNoExiste_RetornaFalse()
        {
            const string usuarioRed = "usuario-inexistente";

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuarioRed);

            _repositorioMock
                .Setup(r => r.ConsultarUsuarioRedParametrizador(usuarioRed))
                .ReturnsAsync((NotificacionesUsuariosDescuentosPrp?)null);

            RespuestaGeneral<bool> resultado = await _negocio.VerificarCorreoUsuario();

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("El usuario no tiene un correo registrado."));
                Assert.That(resultado.Descripcion, Is.EqualTo("Verificacion de correo exitosa"));
            });

            _repositorioMock.Verify(r => r.ConsultarUsuarioRedParametrizador(usuarioRed), Times.Once);
        }

        [Test]
        public async Task ConsultarUsuariosNotificacion_ConUsuarios_RetornaListaMapeada()
        {
            var usuariosRepositorio = new List<NotificacionesUsuariosDescuentosPrp>
            {
                new NotificacionesUsuariosDescuentosPrp
                {
                    NudIdNotificacionUsuario = 1,
                    NudCorreo = "usuario1@test.com",
                    NudUsuarioRedCorreo = "user1",
                    NudUsuarioCreacion = "admin",
                    NudFechaCreacion = DateTime.UtcNow
                },
                new NotificacionesUsuariosDescuentosPrp
                {
                    NudIdNotificacionUsuario = 2,
                    NudCorreo = "usuario2@test.com",
                    NudUsuarioRedCorreo = "user2",
                    NudUsuarioCreacion = "admin",
                    NudFechaCreacion = DateTime.UtcNow
                },
                new NotificacionesUsuariosDescuentosPrp
                {
                    NudIdNotificacionUsuario = 3,
                    NudCorreo = "usuario3@test.com",
                    NudUsuarioRedCorreo = null,
                    NudUsuarioCreacion = "admin",
                    NudFechaCreacion = DateTime.UtcNow
                }
            };

            _repositorioMock
                .Setup(r => r.ConsultarListaUsuariosNotificacion())
                .ReturnsAsync(usuariosRepositorio);

            RespuestaGeneral<List<ResponseUsuarioNotificacionDescuento>> resultado =
                await _negocio.ConsultarUsuariosNotificacion();

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Consulta exitosa"));
                Assert.That(resultado.Descripcion, Is.EqualTo("Se consulto los usuarios a notificar"));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado, Has.Count.EqualTo(3));
                Assert.That(resultado.Resultado[0].IdUsuarioNotificacion, Is.EqualTo(1));
                Assert.That(resultado.Resultado[0].Correo, Is.EqualTo("usuario1@test.com"));
                Assert.That(resultado.Resultado[1].IdUsuarioNotificacion, Is.EqualTo(2));
                Assert.That(resultado.Resultado[1].Correo, Is.EqualTo("usuario2@test.com"));
                Assert.That(resultado.Resultado[2].IdUsuarioNotificacion, Is.EqualTo(3));
                Assert.That(resultado.Resultado[2].Correo, Is.EqualTo("usuario3@test.com"));
            });

            _repositorioMock.Verify(r => r.ConsultarListaUsuariosNotificacion(), Times.Once);
        }

        [Test]
        public async Task ConsultarUsuariosNotificacion_ListaVacia_RetornaListaVacia()
        {
            _repositorioMock
                .Setup(r => r.ConsultarListaUsuariosNotificacion())
                .ReturnsAsync(new List<NotificacionesUsuariosDescuentosPrp>());

            RespuestaGeneral<List<ResponseUsuarioNotificacionDescuento>> resultado =
                await _negocio.ConsultarUsuariosNotificacion();

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Consulta exitosa"));
                Assert.That(resultado.Descripcion, Is.EqualTo("Se consulto los usuarios a notificar"));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado, Is.Empty);
            });

            _repositorioMock.Verify(r => r.ConsultarListaUsuariosNotificacion(), Times.Once);
        }

        [Test]
        public async Task ConsultarUsuariosNotificacion_UnSoloUsuario_RetornaListaConUnElemento()
        {
            var usuarioRepositorio = new List<NotificacionesUsuariosDescuentosPrp>
            {
                new NotificacionesUsuariosDescuentosPrp
                {
                    NudIdNotificacionUsuario = 10,
                    NudCorreo = "unico@test.com",
                    NudUsuarioRedCorreo = "unico-user",
                    NudUsuarioCreacion = "admin",
                    NudFechaCreacion = DateTime.UtcNow
                }
            };

            _repositorioMock
                .Setup(r => r.ConsultarListaUsuariosNotificacion())
                .ReturnsAsync(usuarioRepositorio);

            RespuestaGeneral<List<ResponseUsuarioNotificacionDescuento>> resultado =
                await _negocio.ConsultarUsuariosNotificacion();

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Consulta exitosa"));
                Assert.That(resultado.Descripcion, Is.EqualTo("Se consulto los usuarios a notificar"));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado, Has.Count.EqualTo(1));
                Assert.That(resultado.Resultado[0].IdUsuarioNotificacion, Is.EqualTo(10));
                Assert.That(resultado.Resultado[0].Correo, Is.EqualTo("unico@test.com"));
            });

            _repositorioMock.Verify(r => r.ConsultarListaUsuariosNotificacion(), Times.Once);
        }

        [Test]
        public async Task CrearUsuariosNotificacion_Parametrizador_CorreoExiste_ActualizaUsuarioRed()
        {
            const string usuarioRed = "usuario-param";
            const string correo = "param@interrapidisimo.com";
            DateTime fechaActual = new(2025, 12, 15);

            var request = new RequestNotificacionesUsuariosDescuentos
            {
                Correo = correo,
                Parametrizador = true
            };

            var usuarioExistente = new NotificacionesUsuariosDescuentosPrp
            {
                NudIdNotificacionUsuario = 1,
                NudCorreo = correo,
                NudUsuarioRedCorreo = null,
                NudUsuarioCreacion = "admin",
                NudFechaCreacion = DateTime.UtcNow
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuarioRed);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaActual);

            _repositorioMock
                .Setup(r => r.ConsultarExisteCorreoParametrizador(correo))
                .ReturnsAsync(usuarioExistente);

            _repositorioMock
                .Setup(r => r.ActualizarUsuarioRedParametrizador(It.IsAny<NotificacionesUsuariosDescuentosPrp>()))
                .Returns(Task.CompletedTask);

            _repositorioMock
                .Setup(r => r.RegistrarAuditoriaUsuariosNotificaciones(It.IsAny<AuditoriaNotificacionesUsuariosPrp>()))
                .Returns(Task.CompletedTask);

            RespuestaGeneral<bool> resultado = await _negocio.CrearUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Usuario red actualizado exitosamente"));
            });

            _repositorioMock.Verify(r => r.ConsultarExisteCorreoParametrizador(correo), Times.Once);
            _repositorioMock.Verify(r => r.ActualizarUsuarioRedParametrizador(
                It.Is<NotificacionesUsuariosDescuentosPrp>(u =>
                    u.NudCorreo == correo &&
                    u.NudUsuarioRedCorreo == usuarioRed &&
                    u.NudUsuarioActualizacion == usuarioRed &&
                    u.NudFechaActualizacion == fechaActual)),
                Times.Once);
        }

        [Test]
        public async Task CrearUsuariosNotificacion_Parametrizador_CorreoNoExiste_CreaNuevoCorreo()
        {
            const string usuarioRed = "usuario-param-nuevo";
            const string correo = "nuevo@interrapidisimo.com";
            DateTime fechaActual = new(2025, 12, 16);

            var request = new RequestNotificacionesUsuariosDescuentos
            {
                Correo = correo,
                Parametrizador = true
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuarioRed);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaActual);

            _repositorioMock
                .Setup(r => r.ConsultarExisteCorreoParametrizador(correo))
                .ReturnsAsync((NotificacionesUsuariosDescuentosPrp?)null);

            _repositorioMock
                .Setup(r => r.CrearCorreoParametrizador(It.IsAny<NotificacionesUsuariosDescuentosPrp>()))
                .Returns(Task.CompletedTask);

            _repositorioMock
                .Setup(r => r.RegistrarAuditoriaUsuariosNotificaciones(It.IsAny<AuditoriaNotificacionesUsuariosPrp>()))
                .Returns(Task.CompletedTask);

            RespuestaGeneral<bool> resultado = await _negocio.CrearUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Correo creado exitosamente"));
            });

            _repositorioMock.Verify(r => r.ConsultarExisteCorreoParametrizador(correo), Times.Once);
            _repositorioMock.Verify(r => r.CrearCorreoParametrizador(
                It.Is<NotificacionesUsuariosDescuentosPrp>(u =>
                    u.NudCorreo == correo &&
                    u.NudUsuarioRedCorreo == usuarioRed &&
                    u.NudUsuarioCreacion == usuarioRed &&
                    u.NudFechaCreacion == fechaActual)),
                Times.Once);
        }

        [Test]
        public async Task CrearUsuariosNotificacion_CorreoVacio_RetornaError()
        {
            var request = new RequestNotificacionesUsuariosDescuentos
            {
                Correo = string.Empty,
                Parametrizador = false
            };

            RespuestaGeneral<bool> resultado = await _negocio.CrearUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Mensaje, Is.EqualTo("El correo es obligatorio."));
            });

            _repositorioMock.Verify(r => r.InsertarUsuariosNotificaciones(It.IsAny<List<NotificacionesUsuariosDescuentosPrp>>()), Times.Never);
        }

        [Test]
        public async Task CrearUsuariosNotificacion_CorreoSinArroba_RetornaError()
        {
            var request = new RequestNotificacionesUsuariosDescuentos
            {
                Correo = "correoinvalido",
                Parametrizador = false
            };

            RespuestaGeneral<bool> resultado = await _negocio.CrearUsuariosNotificacion(request);

            // ValidarRequestNotificacion se ejecuta primero y rechaza por dominio @interrapidisimo.com (no por formato vacío)
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.False);
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Mensaje, Is.EqualTo("Uno o más correos no pertenecen al dominio @interrapidisimo.com."));
                Assert.That(resultado.Descripcion, Is.Null);
            });

            _repositorioMock.Verify(r => r.InsertarUsuariosNotificaciones(It.IsAny<List<NotificacionesUsuariosDescuentosPrp>>()), Times.Never);
        }

        [Test]
        public async Task CrearUsuariosNotificacion_TodosLosCorreosExisten_RetornaMensajeInformativo()
        {
            const string usuarioRed = "usuario-insert";
            DateTime fechaActual = new(2025, 12, 17);

            var request = new RequestNotificacionesUsuariosDescuentos
            {
                Correo = "existente1@interrapidisimo.com, existente2@interrapidisimo.com",
                Parametrizador = false
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuarioRed);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaActual);

            _repositorioMock
                .Setup(r => r.ConsultarCorreosExistentes(It.IsAny<List<string>>()))
                .ReturnsAsync(new List<string> { "existente1@interrapidisimo.com", "existente2@interrapidisimo.com" });

            _repositorioMock
                .Setup(r => r.RegistrarAuditoriaUsuariosNotificaciones(It.IsAny<AuditoriaNotificacionesUsuariosPrp>()))
                .Returns(Task.CompletedTask);

            RespuestaGeneral<bool> resultado = await _negocio.CrearUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("No se insertaron nuevos usuarios. Todos los correos proporcionados ya existían."));
            });

            _repositorioMock.Verify(r => r.ConsultarCorreosExistentes(It.IsAny<List<string>>()), Times.Once);
            _repositorioMock.Verify(r => r.InsertarUsuariosNotificaciones(It.IsAny<List<NotificacionesUsuariosDescuentosPrp>>()), Times.Never);
        }

        [Test]
        public async Task CrearUsuariosNotificacion_CorreosNuevos_InsertaCorrectamente()
        {
            const string usuarioRed = "usuario-insert-nuevo";
            DateTime fechaActual = new(2025, 12, 18);

            var request = new RequestNotificacionesUsuariosDescuentos
            {
                Correo = "nuevo1@interrapidisimo.com, nuevo2@interrapidisimo.com",
                Parametrizador = false
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuarioRed);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaActual);

            _repositorioMock
                .Setup(r => r.ConsultarCorreosExistentes(It.IsAny<List<string>>()))
                .ReturnsAsync(new List<string>());

            _repositorioMock
                .Setup(r => r.InsertarUsuariosNotificaciones(It.IsAny<List<NotificacionesUsuariosDescuentosPrp>>()))
                .Returns(Task.CompletedTask);

            _repositorioMock
                .Setup(r => r.RegistrarAuditoriaUsuariosNotificaciones(It.IsAny<AuditoriaNotificacionesUsuariosPrp>()))
                .Returns(Task.CompletedTask);

            RespuestaGeneral<bool> resultado = await _negocio.CrearUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Se insertaron los correos a notificar correctamente."));
            });

            _repositorioMock.Verify(r => r.ConsultarCorreosExistentes(It.IsAny<List<string>>()), Times.Once);
            _repositorioMock.Verify(r => r.InsertarUsuariosNotificaciones(
                It.Is<List<NotificacionesUsuariosDescuentosPrp>>(lista =>
                    lista.Count == 2 &&
                    lista.Any(u => u.NudCorreo == "nuevo1@interrapidisimo.com" && u.NudUsuarioCreacion == usuarioRed) &&
                    lista.Any(u => u.NudCorreo == "nuevo2@interrapidisimo.com" && u.NudUsuarioCreacion == usuarioRed))),
                Times.Once);
        }

        [Test]
        public async Task CrearUsuariosNotificacion_CorreosMixtos_InsertaSoloLosNuevos()
        {
            const string usuarioRed = "usuario-insert-mixto";
            DateTime fechaActual = new(2025, 12, 19);

            var request = new RequestNotificacionesUsuariosDescuentos
            {
                Correo = "existente@interrapidisimo.com, nuevo@interrapidisimo.com",
                Parametrizador = false
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuarioRed);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaActual);

            _repositorioMock
                .Setup(r => r.ConsultarCorreosExistentes(It.IsAny<List<string>>()))
                .ReturnsAsync(new List<string> { "existente@interrapidisimo.com" });

            _repositorioMock
                .Setup(r => r.InsertarUsuariosNotificaciones(It.IsAny<List<NotificacionesUsuariosDescuentosPrp>>()))
                .Returns(Task.CompletedTask);

            _repositorioMock
                .Setup(r => r.RegistrarAuditoriaUsuariosNotificaciones(It.IsAny<AuditoriaNotificacionesUsuariosPrp>()))
                .Returns(Task.CompletedTask);

            RespuestaGeneral<bool> resultado = await _negocio.CrearUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Se insertaron los correos a notificar correctamente."));
            });

            _repositorioMock.Verify(r => r.InsertarUsuariosNotificaciones(
                It.Is<List<NotificacionesUsuariosDescuentosPrp>>(lista =>
                    lista.Count == 1 &&
                    lista[0].NudCorreo == "nuevo@interrapidisimo.com" &&
                    lista[0].NudUsuarioCreacion == usuarioRed)),
                Times.Once);
        }

        [Test]
        public async Task CrearUsuariosNotificacion_CorreosConDuplicados_EliminaDuplicados()
        {
            const string usuarioRed = "usuario-insert-dup";
            DateTime fechaActual = new(2025, 12, 20);

            // El método exige dominio @interrapidisimo.com; se envían duplicados en distinto caso para probar deduplicación
            var request = new RequestNotificacionesUsuariosDescuentos
            {
                Correo = "test@interrapidisimo.com, TEST@INTERRAPIDISIMO.COM, test@interrapidisimo.com",
                Parametrizador = false
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuarioRed);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaActual);

            _repositorioMock
                .Setup(r => r.ConsultarCorreosExistentes(It.IsAny<List<string>>()))
                .ReturnsAsync(new List<string>());

            _repositorioMock
                .Setup(r => r.InsertarUsuariosNotificaciones(It.IsAny<List<NotificacionesUsuariosDescuentosPrp>>()))
                .Returns(Task.CompletedTask);

            _repositorioMock
                .Setup(r => r.RegistrarAuditoriaUsuariosNotificaciones(It.IsAny<AuditoriaNotificacionesUsuariosPrp>()))
                .Returns(Task.CompletedTask);

            RespuestaGeneral<bool> resultado = await _negocio.CrearUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Error, Is.False);
            });

            _repositorioMock.Verify(r => r.InsertarUsuariosNotificaciones(
                It.Is<List<NotificacionesUsuariosDescuentosPrp>>(lista =>
                    lista.Count == 1 &&
                    lista[0].NudCorreo == "test@interrapidisimo.com")),
                Times.Once);
        }

        [Test]
        public async Task EliminarUsuariosNotificacion_ListaVacia_RetornaMensajeInformativo()
        {
            var request = new RequestEliminarUsuarioNotificacion
            {
                UsuariosNotificacion = new List<UsuarioAEliminar>()
            };

            RespuestaGeneral<bool> resultado = await _negocio.EliminarUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("No hay correos a eliminar"));
                Assert.That(resultado.Descripcion, Is.EqualTo("Lista de ids vacia"));
            });

            _repositorioMock.Verify(r => r.EliminarUsuariosNotificacion(It.IsAny<List<ushort>>()), Times.Never);
            _repositorioMock.Verify(r => r.RegistrarAuditoriaUsuariosNotificaciones(It.IsAny<AuditoriaNotificacionesUsuariosPrp>()), Times.Never);
        }

        [Test]
        public async Task EliminarUsuariosNotificacion_UnUsuario_EliminaCorrectamente()
        {
            const ushort idUsuario = 1;
            const string correo = "usuario1@test.com";

            var request = new RequestEliminarUsuarioNotificacion
            {
                UsuariosNotificacion = new List<UsuarioAEliminar>
                {
                    new UsuarioAEliminar
                    {
                        Id = idUsuario,
                        Correo = correo
                    }
                }
            };

            _repositorioMock
                .Setup(r => r.EliminarUsuariosNotificacion(It.IsAny<List<ushort>>()))
                .ReturnsAsync(1);

            _repositorioMock
                .Setup(r => r.RegistrarAuditoriaUsuariosNotificaciones(It.IsAny<AuditoriaNotificacionesUsuariosPrp>()))
                .Returns(Task.CompletedTask);

            RespuestaGeneral<bool> resultado = await _negocio.EliminarUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Se eliminaron usuarios notificacion correctamente."));
                Assert.That(resultado.Descripcion, Is.EqualTo("Eliminación correos completada."));
            });

            _repositorioMock.Verify(r => r.EliminarUsuariosNotificacion(
                It.Is<List<ushort>>(ids =>
                    ids.Count == 1 &&
                    ids[0] == idUsuario)),
                Times.Once);

            _repositorioMock.Verify(r => r.RegistrarAuditoriaUsuariosNotificaciones(
                It.Is<AuditoriaNotificacionesUsuariosPrp>(a =>
                    a.AnuIdAccion == (ushort)EnumAccionAuditoria.Eliminar)),
                Times.Once);
        }

        [Test]
        public async Task EliminarUsuariosNotificacion_MultiplesUsuarios_EliminaTodos()
        {
            var request = new RequestEliminarUsuarioNotificacion
            {
                UsuariosNotificacion = new List<UsuarioAEliminar>
                {
                    new UsuarioAEliminar { Id = 1, Correo = "usuario1@test.com" },
                    new UsuarioAEliminar { Id = 2, Correo = "usuario2@test.com" },
                    new UsuarioAEliminar { Id = 3, Correo = "usuario3@test.com" }
                }
            };

            _repositorioMock
                .Setup(r => r.EliminarUsuariosNotificacion(It.IsAny<List<ushort>>()))
                .ReturnsAsync(3);

            _repositorioMock
                .Setup(r => r.RegistrarAuditoriaUsuariosNotificaciones(It.IsAny<AuditoriaNotificacionesUsuariosPrp>()))
                .Returns(Task.CompletedTask);

            RespuestaGeneral<bool> resultado = await _negocio.EliminarUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Se eliminaron usuarios notificacion correctamente."));
                Assert.That(resultado.Descripcion, Is.EqualTo("Eliminación correos completada."));
            });

            _repositorioMock.Verify(r => r.EliminarUsuariosNotificacion(
                It.Is<List<ushort>>(ids =>
                    ids.Count == 3 &&
                    ids.Contains(1) &&
                    ids.Contains(2) &&
                    ids.Contains(3))),
                Times.Once);

            _repositorioMock.Verify(r => r.RegistrarAuditoriaUsuariosNotificaciones(
                It.Is<AuditoriaNotificacionesUsuariosPrp>(a =>
                    a.AnuIdAccion == (ushort)EnumAccionAuditoria.Eliminar)),
                Times.Once);
        }

        [Test]
        public async Task EliminarUsuariosNotificacion_VerificaExtraccionIdsYCorreos()
        {
            var request = new RequestEliminarUsuarioNotificacion
            {
                UsuariosNotificacion = new List<UsuarioAEliminar>
                {
                    new UsuarioAEliminar { Id = 10, Correo = "correo1@test.com" },
                    new UsuarioAEliminar { Id = 20, Correo = "correo2@test.com" }
                }
            };

            _repositorioMock
                .Setup(r => r.EliminarUsuariosNotificacion(It.IsAny<List<ushort>>()))
                .ReturnsAsync(2);

            _repositorioMock
                .Setup(r => r.RegistrarAuditoriaUsuariosNotificaciones(It.IsAny<AuditoriaNotificacionesUsuariosPrp>()))
                .Returns(Task.CompletedTask);

            RespuestaGeneral<bool> resultado = await _negocio.EliminarUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.Error, Is.False);
            });

            _repositorioMock.Verify(r => r.EliminarUsuariosNotificacion(
                It.Is<List<ushort>>(ids =>
                    ids.Count == 2 &&
                    ids[0] == 10 &&
                    ids[1] == 20)),
                Times.Once);
        }

        #endregion

        #region Helpers

        private static PrepagoClientePrp CrearCuentaPrepago(string numeroDocumento, DateTime fechaCreacion)
        {
            var cliente = new ClientePrp
            {
                CppIdCliente = 555,
                CppPrimerNombre = "Juan",
                CppPrimerApellido = "Pérez",
                CppNumeroDocumento = numeroDocumento,
                CppIdTipoDocumento = "CC",
                CppFechaCreacion = fechaCreacion,
                CppUsuarioCreacion = "test",
                CppIdTipoDocumentoNavigation = new TipoDocumentoPrp
                {
                    TdppIdTipoDocumento = "CC",
                    TdppDescripcion = "Cédula de Ciudadanía",
                    TdppActivo = 1,
                    TdppFechaCreacion = fechaCreacion,
                    TdppUsuarioCreacion = "test"
                }
            };

            return new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 999,
                PpcIdCliente = cliente.CppIdCliente,
                PpcIuc = "IUC-123",
                PpcIdTipoPrepago = (short)EnumTipoPrepago.PortalClientes,
                PpcIdEstadoPrepago = (short)EnumEstadoPrepago.Activo,
                PpcIdClienteNavigation = cliente
            };
        }

        private static ConceptoDescuentoPrp CrearConcepto(string codigo, DateTime fecha, int idConcepto = 1)
        {
            return new ConceptoDescuentoPrp
            {
                CdeIdConcepto = idConcepto,
                CdeCodigoConcepto = codigo,
                CdeNombreConcepto = $"Concepto {codigo}",
                CdeFechaCreacion = fecha,
                CdrUsuarioCreacion = "test",
                CdeActivo = 1
            };
        }

        private static DescuentoInterPayPrp CrearDescuentoAutomatico(DateTime fecha, string acta, string codigoConcepto, decimal porcentaje)
        {
            var concepto = CrearConcepto(codigoConcepto, fecha);
            var rango = new RangoEnviosDescuentoPrp
            {
                RedIdRango = 1,
                RedUsuarioCreacion = "test",
                RedFechaCreacion = fecha,
                RangoConceptoDescuentoPrps = new List<RangoConceptoDescuentoPrp>()
            };

            var rangoConcepto = new RangoConceptoDescuentoPrp
            {
                RcdIdConcepto = concepto.CdeIdConcepto,
                RcdIdConceptoNavigation = concepto,
                RcdIdRango = rango.RedIdRango,
                RcdIdRangoNavigation = rango,
                RcdPorcentajeDescuento = porcentaje,
                RcdFechaCreacion = fecha,
                RcdUsuarioCreacion = "test"
            };

            rango.RangoConceptoDescuentoPrps.Add(rangoConcepto);

            return new DescuentoInterPayPrp
            {
                DipFecha = fecha,
                DipActa = acta,
                DipUsuarioCreacion = "test",
                DipIdTipoDescuento = (short)EnumTipoDescuento.Automático,
                DipIdPrepagoCliente = 999,
                DipIdRango = rango.RedIdRango,
                DipIdRangoNavigation = rango
            };
        }

        private static DescuentoInterPayPrp CrearDescuentoPersonalizado(DateTime fecha, string acta, string codigoConcepto, decimal porcentaje)
        {
            var concepto = CrearConcepto(codigoConcepto, fecha);

            var descuentoConcepto = new DescuentoConceptoInterpayPrp
            {
                DciIdConcepto = concepto.CdeIdConcepto,
                DciIdConceptoNavigation = concepto,
                DciFechaCreacion = fecha,
                DciFechaVigencia = fecha,
                DciUsuarioCreacion = "test",
                DciPorcentajeDescuento = porcentaje
            };

            return new DescuentoInterPayPrp
            {
                DipFecha = fecha,
                DipActa = acta,
                DipUsuarioCreacion = "test",
                DipIdTipoDescuento = (short)EnumTipoDescuento.Personalizado,
                DipIdPrepagoCliente = 999,
                DescuentoConceptoInterpayPrps = new List<DescuentoConceptoInterpayPrp> { descuentoConcepto }
            };
        }

        private static ResponseDescuentoDetalle CrearDetalleDescuento()
        {
            return new ResponseDescuentoDetalle
            {
                DetalleDescuento = new()
                {
                    new ConceptoDescuento
                    {
                        IdConcepto = 1,
                        NombreConcepto = "Detalle prueba",
                        PorcentajeDescuentoConcepto = 20m
                    }
                }
            };
        }

        private static ConceptoDescuentoPrp CrearConceptoPrp(int id, string nombre)
        {
            return new ConceptoDescuentoPrp
            {
                CdeIdConcepto = id,
                CdeNombreConcepto = nombre,
                CdeCodigoConcepto = nombre,
                CdeFechaCreacion = DateTime.UtcNow,
                CdrUsuarioCreacion = "test",
                CdeActivo = 1
            };
        }

        private static RangoDetalle CrearRangoDetalle(int id, int desde, int hasta)
        {
            return new RangoDetalle
            {
                IdRango = id,
                RangoDesde = desde,
                RangoHasta = hasta,
                RangoDesdePromedio = 0,
                RangoHastaPromedio = 0,
                Conceptos = new()
                {
                    new RangoConceptoDetalle
                    {
                        IdConcepto = 1,
                        CodigoConcepto = "C1",
                        NombreConcepto = "Concepto prueba",
                        PorcentajeDescuento = 5m
                    }
                }
            };
        }

        private static RequestRangoEnvioDescuento CrearRequestRangoEnvioDescuento(DateTime desde, DateTime? hasta = null, short periodicidad = 1, short diasPeriodo = 1)
        {
            DateTime fechaHastaCalculada = hasta ?? desde.AddDays(periodicidad * diasPeriodo - 1);
            return new RequestRangoEnvioDescuento
            {
                FechaVigenciaDesde = desde,
                FechaVigenciaHasta = fechaHastaCalculada,
                IdFormaDescuento = 1,
                Periodicidad = periodicidad,
                DiasPeriodo = diasPeriodo,
                ConfirmarAnulacion = false,
                Rangos = new List<RequestRangos>
                {
                    CrearRequestRango(1, 5)
                }
            };
        }

        private static RequestRangos CrearRequestRango(int desde, int hasta)
        {
            return new RequestRangos
            {
                RangoDesde = desde,
                RangoHasta = hasta,
                RangoConcepto = new List<RequestRangoConcepto>
                {
                    new RequestRangoConcepto
                    {
                        IdConcepto = 1,
                        PorcentajeDescuento = 10m
                    }
                }
            };
        }

        private static RangoEnviosDescuentoPrp CrearReglaSolapada(int periodoId, EnumEstadoRangoDescuento estado)
        {
            return new RangoEnviosDescuentoPrp
            {
                RedIdPeriodo = periodoId,
                RedIdPeriodoNavigation = new PeriodoEnviosDescuentoPrp
                {
                    PedIdPeriodo = periodoId,
                    PedIdEstado = (int)estado
                }
            };
        }

        private static ResponseReglasHistorico CrearResponseReglaHistorico(int periodo)
        {
            return new ResponseReglasHistorico
            {
                Numero = 0,
                Tipo = "Tipo prueba",
                Desde = DateTime.UtcNow,
                Hasta = DateTime.UtcNow.AddDays(1),
                UsuarioCreador = "usuario-prueba",
                FechaCreacion = DateTime.UtcNow,
                Estado = "Pendiente",
                Periodo = periodo,
                FechaGestion = DateTime.UtcNow.AddDays(1)
            };
        }

        private static ResponseReglasDescuento CrearResponseRegla(int periodo)
        {
            return new ResponseReglasDescuento
            {
                Numero = 0,
                Tipo = "Tipo prueba",
                Desde = DateTime.UtcNow,
                Hasta = DateTime.UtcNow.AddDays(1),
                UsuarioCreador = "usuario-prueba",
                FechaCreacion = DateTime.UtcNow,
                Estado = "Pendiente",
                Periodo = periodo
            };
        }

        private static PeriodoEnviosDescuentoPrp CrearPeriodo(int periodoId)
        {
            return new PeriodoEnviosDescuentoPrp
            {
                PedIdPeriodo = periodoId,
                PedIdEstado = (int)EnumEstadoRangoDescuento.Pendiente,
                PedIdForma = 1,
                PedUsuarioCreacion = "creador-test",
                PedFechaCreacion = DateTime.UtcNow
            };
        }

        #endregion
    }
}
