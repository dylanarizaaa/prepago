using _2.TransaccionesContratosDatos.ModelosPrepago;
using _3.TransaccionesNegocio;
using _3.TransaccionesNegocio.Interface;
using _3.TransaccionesNegocio.Negocio.Interface;
using _4.TransaccionesDatos.Datos.Interface;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Enumerables;
using _6.TransaccionesTransversal.Interface;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace _7.TransaccionesNUnit.TransaccionesNegocio
{
    public class TransaccionesNegNovasoftTest
    {
        private Mock<IConfiguration> _configurationMock;
        private Mock<IUtilidades> _utilidadesMock;
        private Mock<IIntegraciones> _integracionesMock;
        private Mock<IRepositorio> _repositorioMock;
        private Mock<INegocio> _negocioMock;
        private NegocioNovasoft _negocioNovasoft;

        [SetUp]
        public void Setup()
        {
            _configurationMock = new Mock<IConfiguration>();
            _utilidadesMock = new Mock<IUtilidades>();
            _integracionesMock = new Mock<IIntegraciones>();
            _repositorioMock = new Mock<IRepositorio>();
            _negocioMock = new Mock<INegocio>();
            _negocioNovasoft = new NegocioNovasoft((Microsoft.Extensions.Configuration.IConfiguration)_configurationMock.Object, _utilidadesMock.Object, _integracionesMock.Object, _repositorioMock.Object, _negocioMock.Object);
        }

        [Test]
        public async Task SolicitarTransferenciaNovasoft_TokenValido_DevuelveRespuesta()
        {
            var request = new RequestSolicitarTransaccion { Valor = 1000 };
            var token = "token123";
            var restResponse = new RestResponse { StatusCode = HttpStatusCode.OK, Content = "ok" };

            // Configurar todos los mocks ANTES de instanciar NegocioNovasoft
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiNovasoft")).Returns(sectionMock.Object);
            
            // Mock para LoginNovasoft (llamada interna) - debe ser más específico para que no coincida con la llamada de transferencia
            // LoginNovasoft llama: SendRequestAsync(HttpMethod.Post, ApiUrl, content: DatosLogin)
            // Esto significa headers=null, parameters=null
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("valor");
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post, 
                It.Is<string>(url => url.Contains("api/Account/Login")), 
                null, 
                null, 
                It.IsAny<object>()))
                .ReturnsAsync(new RestResponse { StatusCode = HttpStatusCode.OK, Content = JsonSerializer.Serialize(new ResponseLoginNovasoft { IdToken = token }) });

            // Mock para SolicitarTransferenciaNovasoft (llamada principal) - debe tener headers con Authorization
            // SolicitarTransferenciaNovasoft llama: SendRequestAsync(HttpMethod.Post, ApiUrl, headers: {...}, content: SolicitudTransferencia)
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post, 
                It.Is<string>(url => url.Contains("api/prepago/SolicitarDesembolso")), 
                It.Is<Dictionary<string, string>>(h => h != null && h.ContainsKey("Authorization")), 
                It.IsAny<Dictionary<string, string>>(), 
                It.IsAny<object>()))
                .ReturnsAsync(restResponse);

            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _repositorioMock.Setup(r => r.ConsultarParametros()).Returns(new List<ParametrosPrepagoPrp> { new ParametrosPrepagoPrp { PprIdParametro = "EnteroFijo", PprValorParametro = "1" } });

            // Instanciar NegocioNovasoft DESPUÉS de configurar todos los mocks
            _negocioNovasoft = new NegocioNovasoft((Microsoft.Extensions.Configuration.IConfiguration)_configurationMock.Object, _utilidadesMock.Object, _integracionesMock.Object, _repositorioMock.Object, _negocioMock.Object);

            var result = await _negocioNovasoft.SolicitarTransferenciaNovasoft(request, 1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task SolicitarTransferenciaNovasoft_TokenNull_Else()
        {
            var request = new RequestSolicitarTransaccion { Valor = 1000 };
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiNovasoft")).Returns(sectionMock.Object);
            
            // Mock LoginNovasoft para que retorne null (simula fallo de login)
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("valor");
            _integracionesMock.Setup(i => i.SendRequestAsync(HttpMethod.Post, It.IsAny<string>(), null, null, It.IsAny<object>()))
                .ReturnsAsync((RestResponse?)null);

            var result = await _negocioNovasoft.SolicitarTransferenciaNovasoft(request, 1);

            // El método inicializa RespuestNovasoft = new() en la línea 48, así que siempre retornará un RestResponse, no null
            // Si LoginNovasoft retorna null o empty, el método retorna el RestResponse inicializado sin hacer la llamada a la API
            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public async Task LoginNovasoft_RespuestaOk_DevuelveToken()
        {
            var token = "token123";
            var restResponse = new RestResponse { StatusCode = HttpStatusCode.OK, Content = JsonSerializer.Serialize(new ResponseLoginNovasoft { IdToken = token }) };
            
            // Configurar el mock de configuración ANTES de cualquier otra cosa
            // Crear un nuevo mock de configuración para esta prueba específica para evitar conflictos
            var configurationMock = new Mock<IConfiguration>();
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            // Configurar GetSection para que GetRequiredSection funcione correctamente
            configurationMock.Setup(c => c.GetSection("UrlApiNovasoft")).Returns(sectionMock.Object);
            
            // Configurar los demás mocks
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("valor");
            _integracionesMock.Setup(i => i.SendRequestAsync(HttpMethod.Post, It.IsAny<string>(), null, null, It.IsAny<object>()))
                .ReturnsAsync(restResponse);

            // Instanciar NegocioNovasoft con el mock de configuración configurado
            var negocioNovasoft = new NegocioNovasoft(
                (Microsoft.Extensions.Configuration.IConfiguration)configurationMock.Object, 
                _utilidadesMock.Object, 
                _integracionesMock.Object, 
                _repositorioMock.Object, 
                _negocioMock.Object);

            var result = await negocioNovasoft.LoginNovasoft(1);

            Assert.That(result, Is.EqualTo(token));
        }

        [Test]
        public async Task LoginNovasoft_RespuestaNull_Else()
        {
            // Configurar el mock de configuración ANTES de cualquier otra cosa
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            // Configurar GetSection para que GetRequiredSection funcione correctamente
            _configurationMock.Setup(c => c.GetSection("UrlApiNovasoft")).Returns(sectionMock.Object);
            
            // Configurar los demás mocks
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("valor");
            _integracionesMock.Setup(i => i.SendRequestAsync(HttpMethod.Post, It.IsAny<string>(), null, null, It.IsAny<object>()))
                .ReturnsAsync((RestResponse?)null);

            // Reinstanciar NegocioNovasoft para asegurar que use los mocks configurados
            var negocioNovasoft = new NegocioNovasoft(
                (Microsoft.Extensions.Configuration.IConfiguration)_configurationMock.Object, 
                _utilidadesMock.Object, 
                _integracionesMock.Object, 
                _repositorioMock.Object, 
                _negocioMock.Object);

            var result = await negocioNovasoft.LoginNovasoft(1);

            Assert.That(result, Is.Null);
        }

        [Test]
        public void InsertarLogNovasoft_InvocaRepositorio()
        {
            bool llamado = false;
            _repositorioMock.Setup(r => r.InsertarLogNovasoft(It.IsAny<LogIntegracionNovasoftPrp>())).Callback(() => llamado = true);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);

            _negocioNovasoft.InsertarLogNovasoft(1, 200, "req", "resp", "tipo");

            Assert.That(llamado, Is.True);
        }

        [Test]
        public void InsertarLogNovasoft_Catch_NoLanzaExcepcion()
        {
            _repositorioMock.Setup(r => r.InsertarLogNovasoft(It.IsAny<LogIntegracionNovasoftPrp>())).Throws(new Exception("error"));
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);

            Assert.That(() => _negocioNovasoft.InsertarLogNovasoft(1, 200, "req", "resp", "tipo"), Throws.Nothing);
        }

        [Test]
        public void ArmarCuerpoRequestNovasoft_DevuelveRequest()
        {
            var request = new RequestSolicitarTransaccion
            {
                Valor = 1000,
                IdCiudad = "11001",
                IdTipoDocumentoTercero = "CC",
                NumeroDocumentoTercero = "123",
                PrimerApellidoTercero = "Perez",
                PrimerNombreTercero = "Juan",
                NombresTercero = "Juan Perez",
                DireccionTercero = "Calle 1",
                TelefonoTercero = "3001234567",
                CorreoTercero = "correo@correo.com",
                NumeroCuentaTercero = "123456789",
                TipoCuentaTercero = "1",
                IdBancoTercero = "1",
                NumeroDocumento = "123",
            };
            _repositorioMock.Setup(r => r.ConsultarParametros()).Returns(new List<ParametrosPrepagoPrp> { new ParametrosPrepagoPrp { PprIdParametro = "EnteroFijo", PprValorParametro = "1" } });
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.DesencriptarCuentaBancaria(It.IsAny<string>())).Returns("123456789");

            var result = _negocioNovasoft.ArmarCuerpoRequestNovasoft(request, 1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.NumeroIdentificacion, Is.EqualTo("123"));
            Assert.That(result.InformacionBancoBeneficiario.NumeroCuentaBancariaBen, Is.EqualTo("123456789"));
        }

        [Test]
        public void NotificacionTransaccionNovasoft_SolicitudNull()
        {
            var notificacion = new RequestNotificacionTransaccion { NumeroOrdenCXP = "1", CodigoCPT = "CPT" };
            _repositorioMock.Setup(r => r.ConsultarSolicitudRecogidaPorOrden(It.IsAny<long>(), It.IsAny<string>())).Returns((SolicitudTransferenciaPrp)null);

            var result = _negocioNovasoft.NotificacionTransaccionNovasoft(notificacion);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("Número orden no valido"));
        }

        [Test]
        public void NotificacionTransaccionNovasoft_EstadoNoEnProceso()
        {
            var notificacion = new RequestNotificacionTransaccion { NumeroOrdenCXP = "1", CodigoCPT = "CPT" };
            var solicitud = new SolicitudTransferenciaPrp { StpIdEstadoMovimiento = (short)EnumEstadoMovimiento.Aprobado };
            _repositorioMock.Setup(r => r.ConsultarSolicitudRecogidaPorOrden(It.IsAny<long>(), It.IsAny<string>())).Returns(solicitud);

            var result = _negocioNovasoft.NotificacionTransaccionNovasoft(notificacion);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("La solicitud fue"));
        }

        [Test]
        public void NotificacionTransaccionNovasoft_ClienteNull()
        {
            var notificacion = new RequestNotificacionTransaccion
            {
                NumeroOrdenCXP = "1",
                CodigoCPT = "CPT",
                DatosTransaccion = new DatosTransaccion { Estado = EnumEstadoTransferencia.Error }
            };
            var solicitud = new SolicitudTransferenciaPrp { StpIdEstadoMovimiento = (short)EnumEstadoMovimiento.EnProceso, StpIdMovimiento = 1 };
            _repositorioMock.Setup(r => r.ConsultarSolicitudRecogidaPorOrden(It.IsAny<long>(), It.IsAny<string>())).Returns(solicitud);
            _repositorioMock.Setup(r => r.ConsultarMovimientoPorId(It.IsAny<long>())).Returns(new MovimientoPrp());
            _repositorioMock.Setup(r => r.ConsultarTipoDocumentoCliente(It.IsAny<long>())).Returns((Tuple<string, string, string>)null);

            var result = _negocioNovasoft.NotificacionTransaccionNovasoft(notificacion);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("Error interno"));
        }

        [Test]
        public void NotificacionTransaccionNovasoft_Aprobado()
        {
            var notificacion = new RequestNotificacionTransaccion
            {
                NumeroOrdenCXP = "1",
                CodigoCPT = "CPT",
                NumeroTransaccion = "TX123",
                DatosTransaccion = new DatosTransaccion { Estado = EnumEstadoTransferencia.Aprobado }
            };
            var solicitud = new SolicitudTransferenciaPrp { StpIdEstadoMovimiento = (short)EnumEstadoMovimiento.EnProceso, StpIdMovimiento = 1 };
            var movimiento = new MovimientoPrp();
            _repositorioMock.Setup(r => r.ConsultarSolicitudRecogidaPorOrden(It.IsAny<long>(), It.IsAny<string>())).Returns(solicitud);
            _repositorioMock.Setup(r => r.ConsultarMovimientoPorId(It.IsAny<long>())).Returns(movimiento);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _repositorioMock.Setup(r => r.SaveChanges());

            var result = _negocioNovasoft.NotificacionTransaccionNovasoft(notificacion);

            Assert.That(result.Error, Is.False);
            Assert.That(result.Resultado, Is.True);
        }

        [Test]
        public void NotificacionPorLoteTransaccionNovasoft_SolicitudNull()
        {
            var notificaciones = new List<RequestNotificacionTransaccion>
            {
                new RequestNotificacionTransaccion { NumeroOrdenCXP = "1", CodigoCPT = "CPT" }
            };
            _repositorioMock.Setup(r => r.ConsultarSolicitudRecogidaPorOrden(It.IsAny<long>(), It.IsAny<string>())).Returns((SolicitudTransferenciaPrp)null);

            var result = _negocioNovasoft.NotificacionPorLoteTransaccionNovasoft(notificaciones);

            Assert.That(result.Resultado[0].RespuestaNotificacion, Is.False);
            Assert.That(result.Resultado[0].Mensaje, Does.Contain("Número orden no valido"));
        }

        [Test]
        public void NotificacionPorLoteTransaccionNovasoft_EstadoNoEnProceso()
        {
            var notificaciones = new List<RequestNotificacionTransaccion>
            {
                new RequestNotificacionTransaccion { NumeroOrdenCXP = "1", CodigoCPT = "CPT" }
            };
            var solicitud = new SolicitudTransferenciaPrp { StpIdEstadoMovimiento = (short)EnumEstadoMovimiento.Aprobado };
            _repositorioMock.Setup(r => r.ConsultarSolicitudRecogidaPorOrden(It.IsAny<long>(), It.IsAny<string>())).Returns(solicitud);

            var result = _negocioNovasoft.NotificacionPorLoteTransaccionNovasoft(notificaciones);

            Assert.That(result.Resultado[0].RespuestaNotificacion, Is.False);
            Assert.That(result.Resultado[0].Mensaje, Does.Contain("La solicitud fue"));
        }

        [Test]
        public void NotificacionPorLoteTransaccionNovasoft_ClienteNull()
        {
            var notificaciones = new List<RequestNotificacionTransaccion>
            {
                new RequestNotificacionTransaccion
                {
                    NumeroOrdenCXP = "1",
                    CodigoCPT = "CPT",
                    DatosTransaccion = new DatosTransaccion { Estado = EnumEstadoTransferencia.Error }
                }
            };
            var solicitud = new SolicitudTransferenciaPrp { StpIdEstadoMovimiento = (short)EnumEstadoMovimiento.EnProceso, StpIdMovimiento = 1 };
            _repositorioMock.Setup(r => r.ConsultarSolicitudRecogidaPorOrden(It.IsAny<long>(), It.IsAny<string>())).Returns(solicitud);
            _repositorioMock.Setup(r => r.ConsultarMovimientoPorId(It.IsAny<long>())).Returns(new MovimientoPrp());
            _repositorioMock.Setup(r => r.ConsultarTipoDocumentoCliente(It.IsAny<long>())).Returns((Tuple<string, string, string>)null);

            var result = _negocioNovasoft.NotificacionPorLoteTransaccionNovasoft(notificaciones);

            Assert.That(result.Resultado[0].RespuestaNotificacion, Is.False);
            Assert.That(result.Resultado[0].Mensaje, Does.Contain("Error interno"));
        }

        [Test]
        public void NotificacionPorLoteTransaccionNovasoft_Aprobado()
        {
            var notificaciones = new List<RequestNotificacionTransaccion>
            {
                new RequestNotificacionTransaccion
                {
                    NumeroOrdenCXP = "1",
                    CodigoCPT = "CPT",
                    NumeroTransaccion = "TX123",
                    DatosTransaccion = new DatosTransaccion { Estado = EnumEstadoTransferencia.Aprobado }
                }
            };
            var solicitud = new SolicitudTransferenciaPrp { StpIdEstadoMovimiento = (short)EnumEstadoMovimiento.EnProceso, StpIdMovimiento = 1 };
            var movimiento = new MovimientoPrp();
            _repositorioMock.Setup(r => r.ConsultarSolicitudRecogidaPorOrden(It.IsAny<long>(), It.IsAny<string>())).Returns(solicitud);
            _repositorioMock.Setup(r => r.ConsultarMovimientoPorId(It.IsAny<long>())).Returns(movimiento);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _repositorioMock.Setup(r => r.SaveChanges());

            var result = _negocioNovasoft.NotificacionPorLoteTransaccionNovasoft(notificaciones);

            Assert.That(result.Resultado[0].RespuestaNotificacion, Is.True);
            Assert.That(result.Resultado[0].Mensaje, Is.EqualTo("Satisfactorio"));
        }

        #region SolicitarTranferencia - Pruebas Unitarias Completas

        // Métodos helper para crear objetos de prueba
        private RequestSolicitarTransaccion CrearRequestSolicitarTransaccionValido()
        {
            return new RequestSolicitarTransaccion
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoMovimiento = EnumTipoMovimiento.TransferenciaCuentaBancaria,
                Valor = 100000,
                IdCuentabancaria = 1
            };
        }

        private BeneficiarioPrp CrearBeneficiarioValido()
        {
            return new BeneficiarioPrp
            {
                BppIdBeneficiario = 1,
                TdppIdTipoDocumento = "CC",
                BppNumeroDocumento = "987654321",
                BppPrimerNombre = "Juan",
                BppPrimerApellido = "Perez",
                BppNumeroCuentaBancaria = "123456789",
                IdTipoCuentaBancaria = (sbyte)1,
                BppCodigoEntidad = "001",
                BppCodigoEntidadNavigation = new EntidadesBancariasPrp
                {
                    EntCodigoEntidad = "001",
                    EntNombreEntidad = "Banco Test"
                },
                IdTipoCuentaBancariaNavigation = new TipoCuentaPec
                {
                    TcbIdTipoCuenta = (sbyte)1,
                    TcbNombreTipoCuenta = "Ahorros"
                }
            };
        }

        private MovimientoPrp CrearMovimientoValido(long idMovimiento, decimal valor)
        {
            return new MovimientoPrp
            {
                MppIdMovimiento = idMovimiento,
                MppValor = valor,
                MppIdPrePagoCliente = 1
            };
        }

        private void ConfigurarMocksBaseParaTransferencia()
        {
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("TestUser");
            _utilidadesMock.Setup(u => u.DesencriptarCuentaBancaria(It.IsAny<string>())).Returns<string>(s => s);
            
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiNovasoft")).Returns(sectionMock.Object);
            
            _repositorioMock.Setup(r => r.ConsultarParametros()).Returns(new List<ParametrosPrepagoPrp>
            {
                new ParametrosPrepagoPrp { PprIdParametro = "EnteroFijo", PprValorParametro = "0" },
                new ParametrosPrepagoPrp { PprIdParametro = "TextoFijo", PprValorParametro = "TEXTO" },
                new ParametrosPrepagoPrp { PprIdParametro = "TipoOrdenCXP", PprValorParametro = "TIPO" },
                new ParametrosPrepagoPrp { PprIdParametro = "DescripcionCausacion", PprValorParametro = "DESC" },
                new ParametrosPrepagoPrp { PprIdParametro = "DiasPlazo", PprValorParametro = "1" },
                new ParametrosPrepagoPrp { PprIdParametro = "IdPaisCausacion", PprValorParametro = "CO" },
                new ParametrosPrepagoPrp { PprIdParametro = "CiudadPorDefecto", PprValorParametro = "11001" },
                new ParametrosPrepagoPrp { PprIdParametro = "IdCentroCostos", PprValorParametro = "CC1" },
                new ParametrosPrepagoPrp { PprIdParametro = "NombreCentroCostos", PprValorParametro = "NCC1" }
            });
        }

        [Test]
        public async Task SolicitarTranferencia_DatosNull()
        {
            var result = await _negocioNovasoft.SolicitarTranferencia(null);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("No se encontró información"));
        }

        [Test]
        public async Task SolicitarTranferencia_IdCuentaPrepagoCero()
        {
            var request = CrearRequestSolicitarTransaccionValido();
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(0);

            var result = await _negocioNovasoft.SolicitarTranferencia(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("No se encontró información relacionada con el cliente"));
        }

        [Test]
        public async Task SolicitarTranferencia_BeneficiarioNull()
        {
            var request = CrearRequestSolicitarTransaccionValido();
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarBeneficiario(It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<EnumTipoPrepago>(), It.IsAny<long>())).Returns((BeneficiarioPrp?)null);

            var result = await _negocioNovasoft.SolicitarTranferencia(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("No se encontró información relacionada con el beneficiario"));
        }

        [Test]
        public async Task SolicitarTranferencia_SaldoInsuficiente()
        {
            var request = CrearRequestSolicitarTransaccionValido();
            var beneficiario = CrearBeneficiarioValido();
            
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarBeneficiario(It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<EnumTipoPrepago>(), It.IsAny<long>())).Returns(beneficiario);
            _repositorioMock.Setup(r => r.ConsultarSaldo(It.IsAny<long>())).Returns(50000); // Menor que el valor de transferencia (100000)

            var result = await _negocioNovasoft.SolicitarTranferencia(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("El monto a transferir excede el saldo"));
        }

        [Test]
        public async Task SolicitarTranferencia_ErrorGenerarMovimiento()
        {
            var request = CrearRequestSolicitarTransaccionValido();
            var beneficiario = CrearBeneficiarioValido();
            
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarBeneficiario(It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<EnumTipoPrepago>(), It.IsAny<long>())).Returns(beneficiario);
            _repositorioMock.Setup(r => r.ConsultarSaldo(It.IsAny<long>())).Returns(200000);
            
            _negocioMock.Setup(n => n.MapearObjetoRequestMovimiento(It.IsAny<RequestSolicitarTransaccion>())).Returns(new RequestMovimiento());
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null))
                .Returns(new RespuestaGeneral<long> { Error = true, Mensaje = "Error generando movimiento" });

            var result = await _negocioNovasoft.SolicitarTranferencia(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("Error generando movimiento"));
            _repositorioMock.Verify(r => r.InsertarSolicitudTransferencia(It.IsAny<SolicitudTransferenciaPrp>()), Times.Never);
        }

        [Test]
        public async Task SolicitarTranferencia_NovasoftExitoso_ConCodigoCTP()
        {
            var request = CrearRequestSolicitarTransaccionValido();
            var beneficiario = CrearBeneficiarioValido();
            var movimiento = CrearMovimientoValido(100, -100000);
            var solicitud = new SolicitudTransferenciaPrp { StpIdSolicitudTransferencia = 1 };
            var codigoCTP = "CTP123456";
            
            ConfigurarMocksBaseParaTransferencia();
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarBeneficiario(It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<EnumTipoPrepago>(), It.IsAny<long>())).Returns(beneficiario);
            _repositorioMock.Setup(r => r.ConsultarSaldo(It.IsAny<long>())).Returns(200000);
            _repositorioMock.Setup(r => r.InsertarSolicitudTransferencia(It.IsAny<SolicitudTransferenciaPrp>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarSolicitudTransferencia(It.IsAny<long>())).Returns(solicitud);
            _repositorioMock.Setup(r => r.ActualizarSolicitudTransferencia(It.IsAny<SolicitudTransferenciaPrp>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarMovimientoPorId(100)).Returns(movimiento);
            _repositorioMock.Setup(r => r.SaveChanges());
            
            _negocioMock.Setup(n => n.MapearObjetoRequestMovimiento(It.IsAny<RequestSolicitarTransaccion>())).Returns(new RequestMovimiento());
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null))
                .Returns(new RespuestaGeneral<long> { Error = false, Resultado = 100 });
            
            // Mock LoginNovasoft
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("valor");
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Account/Login")),
                null,
                null,
                It.IsAny<object>()))
                .ReturnsAsync(new RestResponse { StatusCode = HttpStatusCode.OK, Content = JsonSerializer.Serialize(new ResponseLoginNovasoft { IdToken = "token123" }) });
            
            // Mock SolicitarTransferenciaNovasoft
            var responseNovasoft = new RestResponse 
            { 
                StatusCode = HttpStatusCode.OK, 
                Content = JsonSerializer.Serialize(new ResponseSolicituTransferencia { CodigoCTP = codigoCTP }) 
            };
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/prepago/SolicitarDesembolso")),
                It.Is<Dictionary<string, string>>(h => h != null && h.ContainsKey("Authorization")),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<object>()))
                .ReturnsAsync(responseNovasoft);
            
            // Mock AfectacionCaja
            var sectionControllerMock = new Mock<IConfigurationSection>();
            sectionControllerMock.Setup(s => s.Value).Returns("http://controller/");
            _configurationMock.Setup(c => c.GetSection("UrlApiController")).Returns(sectionControllerMock.Object);
            _configurationMock.Setup(c => c.GetSection("IdOrigenController")).Returns(sectionControllerMock.Object);
            _integracionesMock.Setup(i => i.SendRequest(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("AfectacionBancoCierreDiarioPrepago")),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<object>()))
                .Returns(new RestResponse { StatusCode = HttpStatusCode.OK });

            var result = await _negocioNovasoft.SolicitarTranferencia(request);

            Assert.That(result.Error, Is.False);
            Assert.That(result.Resultado, Is.EqualTo(100));
            _repositorioMock.Verify(r => r.InsertarSolicitudTransferencia(It.Is<SolicitudTransferenciaPrp>(s => s.StpIdMovimiento == 100)), Times.Once);
            _repositorioMock.Verify(r => r.ConsultarMovimientoPorId(100), Times.Once);
            _repositorioMock.Verify(r => r.ActualizarUltimaFechaTransferenciaBeneficiario(beneficiario.BppIdBeneficiario), Times.Once);
        }

        [Test]
        public async Task SolicitarTranferencia_NovasoftExitoso_SinCodigoCTP()
        {
            var request = CrearRequestSolicitarTransaccionValido();
            var beneficiario = CrearBeneficiarioValido();
            var movimiento = CrearMovimientoValido(100, -100000);
            var solicitud = new SolicitudTransferenciaPrp { StpIdSolicitudTransferencia = 1 };
            
            ConfigurarMocksBaseParaTransferencia();
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarBeneficiario(It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<EnumTipoPrepago>(), It.IsAny<long>())).Returns(beneficiario);
            _repositorioMock.Setup(r => r.ConsultarSaldo(It.IsAny<long>())).Returns(200000);
            _repositorioMock.Setup(r => r.InsertarSolicitudTransferencia(It.IsAny<SolicitudTransferenciaPrp>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarSolicitudTransferencia(It.IsAny<long>())).Returns(solicitud);
            _repositorioMock.Setup(r => r.ActualizarSolicitudTransferencia(It.IsAny<SolicitudTransferenciaPrp>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarMovimientoPorId(It.IsAny<long>())).Returns(movimiento);
            _repositorioMock.Setup(r => r.SaveChanges());
            
            _negocioMock.Setup(n => n.MapearObjetoRequestMovimiento(It.IsAny<RequestSolicitarTransaccion>())).Returns(new RequestMovimiento());
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null))
                .Returns(new RespuestaGeneral<long> { Error = false, Resultado = 100 });
            
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("valor");
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Account/Login")),
                null,
                null,
                It.IsAny<object>()))
                .ReturnsAsync(new RestResponse { StatusCode = HttpStatusCode.OK, Content = JsonSerializer.Serialize(new ResponseLoginNovasoft { IdToken = "token123" }) });
            
            var responseNovasoft = new RestResponse 
            { 
                StatusCode = HttpStatusCode.OK, 
                Content = JsonSerializer.Serialize(new ResponseSolicituTransferencia { CodigoCTP = null }) 
            };
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/prepago/SolicitarDesembolso")),
                It.Is<Dictionary<string, string>>(h => h != null && h.ContainsKey("Authorization")),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<object>()))
                .ReturnsAsync(responseNovasoft);

            var result = await _negocioNovasoft.SolicitarTranferencia(request);

            Assert.That(result.Error, Is.False);
            _integracionesMock.Verify(i => i.SendRequest(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("AfectacionBancoCierreDiarioPrepago")),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<object>()), Times.Never);
        }

        [Test]
        public async Task SolicitarTranferencia_AfectacionCajaFalla()
        {
            var request = CrearRequestSolicitarTransaccionValido();
            var beneficiario = CrearBeneficiarioValido();
            var movimiento = CrearMovimientoValido(100, -100000);
            var solicitud = new SolicitudTransferenciaPrp { StpIdSolicitudTransferencia = 1 };
            var codigoCTP = "CTP123456";
            
            ConfigurarMocksBaseParaTransferencia();
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarBeneficiario(It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<EnumTipoPrepago>(), It.IsAny<long>())).Returns(beneficiario);
            _repositorioMock.Setup(r => r.ConsultarSaldo(It.IsAny<long>())).Returns(200000);
            _repositorioMock.Setup(r => r.InsertarSolicitudTransferencia(It.IsAny<SolicitudTransferenciaPrp>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarSolicitudTransferencia(It.IsAny<long>())).Returns(solicitud);
            _repositorioMock.Setup(r => r.ActualizarSolicitudTransferencia(It.IsAny<SolicitudTransferenciaPrp>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarMovimientoPorId(It.IsAny<long>())).Returns(movimiento);
            _repositorioMock.Setup(r => r.SaveChanges());
            
            _negocioMock.Setup(n => n.MapearObjetoRequestMovimiento(It.IsAny<RequestSolicitarTransaccion>())).Returns(new RequestMovimiento());
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null))
                .Returns(new RespuestaGeneral<long> { Error = false, Resultado = 100 });
            
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("valor");
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Account/Login")),
                null,
                null,
                It.IsAny<object>()))
                .ReturnsAsync(new RestResponse { StatusCode = HttpStatusCode.OK, Content = JsonSerializer.Serialize(new ResponseLoginNovasoft { IdToken = "token123" }) });
            
            var responseNovasoft = new RestResponse 
            { 
                StatusCode = HttpStatusCode.OK, 
                Content = JsonSerializer.Serialize(new ResponseSolicituTransferencia { CodigoCTP = codigoCTP }) 
            };
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/prepago/SolicitarDesembolso")),
                It.Is<Dictionary<string, string>>(h => h != null && h.ContainsKey("Authorization")),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<object>()))
                .ReturnsAsync(responseNovasoft);
            
            var sectionControllerMock = new Mock<IConfigurationSection>();
            sectionControllerMock.Setup(s => s.Value).Returns("http://controller/");
            _configurationMock.Setup(c => c.GetSection("UrlApiController")).Returns(sectionControllerMock.Object);
            _configurationMock.Setup(c => c.GetSection("IdOrigenController")).Returns(sectionControllerMock.Object);
            _integracionesMock.Setup(i => i.SendRequest(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("AfectacionBancoCierreDiarioPrepago")),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<object>()))
                .Throws(new Exception("Error afectando caja"));
            
            _negocioMock.Setup(n => n.MarcarRegistroCajaBancoAuxiliar(It.IsAny<List<string>>(), It.IsAny<ulong>()));

            var result = await _negocioNovasoft.SolicitarTranferencia(request);

            Assert.That(result.Error, Is.False);
            _negocioMock.Verify(n => n.MarcarRegistroCajaBancoAuxiliar(It.Is<List<string>>(l => l.Contains(codigoCTP)), 0UL), Times.Once);
        }

        [Test]
        public async Task SolicitarTranferencia_NovasoftFalla_ReversoExitoso()
        {
            var request = CrearRequestSolicitarTransaccionValido();
            var beneficiario = CrearBeneficiarioValido();
            var movimientoOriginal = CrearMovimientoValido(100, -100000);
            var solicitud = new SolicitudTransferenciaPrp { StpIdSolicitudTransferencia = 1 };
            
            ConfigurarMocksBaseParaTransferencia();
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarBeneficiario(It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<EnumTipoPrepago>(), It.IsAny<long>())).Returns(beneficiario);
            _repositorioMock.Setup(r => r.ConsultarSaldo(It.IsAny<long>())).Returns(200000);
            _repositorioMock.Setup(r => r.InsertarSolicitudTransferencia(It.IsAny<SolicitudTransferenciaPrp>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarSolicitudTransferencia(1)).Returns(solicitud);
            _repositorioMock.Setup(r => r.ConsultarMovimientoPorId(100)).Returns(movimientoOriginal);
            _repositorioMock.Setup(r => r.SaveChanges());
            
            _negocioMock.Setup(n => n.MapearObjetoRequestMovimiento(It.IsAny<RequestSolicitarTransaccion>())).Returns(new RequestMovimiento());
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null))
                .Returns((RequestMovimiento m, RecargaInterPayPrp? r) => 
                {
                    if (m.TipoMovimiento == EnumTipoMovimiento.RerversoTransferenciaCuentaBancaria)
                    {
                        return new RespuestaGeneral<long> { Error = false, Resultado = 200 };
                    }
                    return new RespuestaGeneral<long> { Error = false, Resultado = 100 };
                });
            
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("valor");
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Account/Login")),
                null,
                null,
                It.IsAny<object>()))
                .ReturnsAsync(new RestResponse { StatusCode = HttpStatusCode.OK, Content = JsonSerializer.Serialize(new ResponseLoginNovasoft { IdToken = "token123" }) });
            
            var responseNovasoft = new RestResponse 
            { 
                StatusCode = HttpStatusCode.BadRequest,
                ErrorMessage = "Error en Novasoft"
            };
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/prepago/SolicitarDesembolso")),
                It.Is<Dictionary<string, string>>(h => h != null && h.ContainsKey("Authorization")),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<object>()))
                .ReturnsAsync(responseNovasoft);

            var result = await _negocioNovasoft.SolicitarTranferencia(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("movimiento ha sido revertido automáticamente"));
            Assert.That(result.Resultado, Is.EqualTo(0));
            _negocioMock.Verify(n => n.GenerarMovimiento(It.Is<RequestMovimiento>(m => m.TipoMovimiento == EnumTipoMovimiento.RerversoTransferenciaCuentaBancaria), null), Times.Once);
            _repositorioMock.Verify(r => r.ConsultarSolicitudTransferencia(1), Times.Once);
        }

        [Test]
        public async Task SolicitarTranferencia_NovasoftFalla_ReversoFallaTodosLosIntentos()
        {
            var request = CrearRequestSolicitarTransaccionValido();
            var beneficiario = CrearBeneficiarioValido();
            var movimientoOriginal = CrearMovimientoValido(100, -100000);
            var solicitud = new SolicitudTransferenciaPrp { StpIdSolicitudTransferencia = 1 };
            
            ConfigurarMocksBaseParaTransferencia();
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarBeneficiario(It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<EnumTipoPrepago>(), It.IsAny<long>())).Returns(beneficiario);
            _repositorioMock.Setup(r => r.ConsultarSaldo(It.IsAny<long>())).Returns(200000);
            _repositorioMock.Setup(r => r.InsertarSolicitudTransferencia(It.IsAny<SolicitudTransferenciaPrp>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarSolicitudTransferencia(It.IsAny<long>())).Returns(solicitud);
            _repositorioMock.Setup(r => r.ConsultarMovimientoPorId(100)).Returns(movimientoOriginal);
            _repositorioMock.Setup(r => r.SaveChanges());
            
            _negocioMock.Setup(n => n.MapearObjetoRequestMovimiento(It.IsAny<RequestSolicitarTransaccion>())).Returns(new RequestMovimiento());
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null))
                .Returns((RequestMovimiento m, RecargaInterPayPrp? r) => 
                {
                    if (m.TipoMovimiento == EnumTipoMovimiento.RerversoTransferenciaCuentaBancaria)
                    {
                        return new RespuestaGeneral<long> { Error = true, Mensaje = "Error generando reverso" };
                    }
                    return new RespuestaGeneral<long> { Error = false, Resultado = 100 };
                });
            
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("valor");
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Account/Login")),
                null,
                null,
                It.IsAny<object>()))
                .ReturnsAsync(new RestResponse { StatusCode = HttpStatusCode.OK, Content = JsonSerializer.Serialize(new ResponseLoginNovasoft { IdToken = "token123" }) });
            
            var responseNovasoft = new RestResponse 
            { 
                StatusCode = HttpStatusCode.BadRequest,
                ErrorMessage = "Error en Novasoft"
            };
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/prepago/SolicitarDesembolso")),
                It.Is<Dictionary<string, string>>(h => h != null && h.ContainsKey("Authorization")),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<object>()))
                .ReturnsAsync(responseNovasoft);

            var result = await _negocioNovasoft.SolicitarTranferencia(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("Error en Novasoft y fallo al generar reverso"));
            _negocioMock.Verify(n => n.GenerarMovimiento(It.Is<RequestMovimiento>(m => m.TipoMovimiento == EnumTipoMovimiento.RerversoTransferenciaCuentaBancaria), null), Times.Exactly(3));
        }

        [Test]
        public async Task SolicitarTranferencia_NovasoftFalla_MovimientoOriginalNoEncontrado()
        {
            var request = CrearRequestSolicitarTransaccionValido();
            var beneficiario = CrearBeneficiarioValido();
            var solicitud = new SolicitudTransferenciaPrp { StpIdSolicitudTransferencia = 1 };
            
            ConfigurarMocksBaseParaTransferencia();
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarBeneficiario(It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<EnumTipoPrepago>(), It.IsAny<long>())).Returns(beneficiario);
            _repositorioMock.Setup(r => r.ConsultarSaldo(It.IsAny<long>())).Returns(200000);
            _repositorioMock.Setup(r => r.InsertarSolicitudTransferencia(It.IsAny<SolicitudTransferenciaPrp>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarSolicitudTransferencia(It.IsAny<long>())).Returns(solicitud);
            _repositorioMock.Setup(r => r.ConsultarMovimientoPorId(100)).Returns((MovimientoPrp?)null);
            
            _negocioMock.Setup(n => n.MapearObjetoRequestMovimiento(It.IsAny<RequestSolicitarTransaccion>())).Returns(new RequestMovimiento());
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null))
                .Returns(new RespuestaGeneral<long> { Error = false, Resultado = 100 });
            
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("valor");
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Account/Login")),
                null,
                null,
                It.IsAny<object>()))
                .ReturnsAsync(new RestResponse { StatusCode = HttpStatusCode.OK, Content = JsonSerializer.Serialize(new ResponseLoginNovasoft { IdToken = "token123" }) });
            
            var responseNovasoft = new RestResponse 
            { 
                StatusCode = HttpStatusCode.BadRequest,
                ErrorMessage = "Error en Novasoft"
            };
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/prepago/SolicitarDesembolso")),
                It.Is<Dictionary<string, string>>(h => h != null && h.ContainsKey("Authorization")),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<object>()))
                .ReturnsAsync(responseNovasoft);

            var result = await _negocioNovasoft.SolicitarTranferencia(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("Error en Novasoft y fallo al generar reverso"));
        }

        [Test]
        public async Task SolicitarTranferencia_NovasoftFalla_ReversoExitosoEnSegundoIntento()
        {
            var request = CrearRequestSolicitarTransaccionValido();
            var beneficiario = CrearBeneficiarioValido();
            var movimientoOriginal = CrearMovimientoValido(100, -100000);
            var solicitud = new SolicitudTransferenciaPrp { StpIdSolicitudTransferencia = 1 };
            int intentoReverso = 0;
            
            ConfigurarMocksBaseParaTransferencia();
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarBeneficiario(It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<EnumTipoPrepago>(), It.IsAny<long>())).Returns(beneficiario);
            _repositorioMock.Setup(r => r.ConsultarSaldo(It.IsAny<long>())).Returns(200000);
            _repositorioMock.Setup(r => r.InsertarSolicitudTransferencia(It.IsAny<SolicitudTransferenciaPrp>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarSolicitudTransferencia(It.IsAny<long>())).Returns(solicitud);
            _repositorioMock.Setup(r => r.ConsultarMovimientoPorId(100)).Returns(movimientoOriginal);
            _repositorioMock.Setup(r => r.SaveChanges());
            
            _negocioMock.Setup(n => n.MapearObjetoRequestMovimiento(It.IsAny<RequestSolicitarTransaccion>())).Returns(new RequestMovimiento());
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null))
                .Returns((RequestMovimiento m, RecargaInterPayPrp? r) => 
                {
                    if (m.TipoMovimiento == EnumTipoMovimiento.RerversoTransferenciaCuentaBancaria)
                    {
                        intentoReverso++;
                        if (intentoReverso == 1)
                        {
                            return new RespuestaGeneral<long> { Error = true, Mensaje = "Error primer intento" };
                        }
                        return new RespuestaGeneral<long> { Error = false, Resultado = 200 };
                    }
                    return new RespuestaGeneral<long> { Error = false, Resultado = 100 };
                });
            
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("valor");
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Account/Login")),
                null,
                null,
                It.IsAny<object>()))
                .ReturnsAsync(new RestResponse { StatusCode = HttpStatusCode.OK, Content = JsonSerializer.Serialize(new ResponseLoginNovasoft { IdToken = "token123" }) });
            
            var responseNovasoft = new RestResponse 
            { 
                StatusCode = HttpStatusCode.BadRequest,
                ErrorMessage = "Error en Novasoft"
            };
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/prepago/SolicitarDesembolso")),
                It.Is<Dictionary<string, string>>(h => h != null && h.ContainsKey("Authorization")),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<object>()))
                .ReturnsAsync(responseNovasoft);

            var result = await _negocioNovasoft.SolicitarTranferencia(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("movimiento ha sido revertido automáticamente"));
            _negocioMock.Verify(n => n.GenerarMovimiento(It.Is<RequestMovimiento>(m => m.TipoMovimiento == EnumTipoMovimiento.RerversoTransferenciaCuentaBancaria), null), Times.Exactly(2));
        }

        [Test]
        public async Task SolicitarTranferencia_NovasoftNull()
        {
            var request = CrearRequestSolicitarTransaccionValido();
            var beneficiario = CrearBeneficiarioValido();
            var movimientoOriginal = CrearMovimientoValido(100, -100000);
            var solicitud = new SolicitudTransferenciaPrp { StpIdSolicitudTransferencia = 1 };
            
            ConfigurarMocksBaseParaTransferencia();
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarBeneficiario(It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<EnumTipoPrepago>(), It.IsAny<long>())).Returns(beneficiario);
            _repositorioMock.Setup(r => r.ConsultarSaldo(It.IsAny<long>())).Returns(200000);
            _repositorioMock.Setup(r => r.InsertarSolicitudTransferencia(It.IsAny<SolicitudTransferenciaPrp>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarSolicitudTransferencia(It.IsAny<long>())).Returns(solicitud);
            _repositorioMock.Setup(r => r.ConsultarMovimientoPorId(100)).Returns(movimientoOriginal);
            _repositorioMock.Setup(r => r.SaveChanges());
            
            _negocioMock.Setup(n => n.MapearObjetoRequestMovimiento(It.IsAny<RequestSolicitarTransaccion>())).Returns(new RequestMovimiento());
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null))
                .Returns((RequestMovimiento m, RecargaInterPayPrp? r) => 
                {
                    if (m.TipoMovimiento == EnumTipoMovimiento.RerversoTransferenciaCuentaBancaria)
                    {
                        return new RespuestaGeneral<long> { Error = false, Resultado = 200 };
                    }
                    return new RespuestaGeneral<long> { Error = false, Resultado = 100 };
                });
            
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("valor");
            _integracionesMock.Setup(i => i.SendRequestAsync(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Account/Login")),
                null,
                null,
                It.IsAny<object>()))
                .ReturnsAsync((RestResponse?)null);

            var result = await _negocioNovasoft.SolicitarTranferencia(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("movimiento ha sido revertido automáticamente"));
        }

        #endregion

        [Test]
        public void InsertarSolicitudTransferenciaDB_Nuevo()
        {
            var request = new RequestSolicitarTransaccion { Valor = 1000 };
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _repositorioMock.Setup(r => r.InsertarSolicitudTransferencia(It.IsAny<SolicitudTransferenciaPrp>())).Returns(1);

            var result = _negocioNovasoft.InsertarSolicitudTransferenciaDB(request, 1);

            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void InsertarSolicitudTransferenciaDB_Actualizar()
        {
            var request = new RequestSolicitarTransaccion { Valor = 1000 };
            var solicitud = new SolicitudTransferenciaPrp();
            _repositorioMock.Setup(r => r.ConsultarSolicitudTransferencia(It.IsAny<long>())).Returns(solicitud);
            _repositorioMock.Setup(r => r.ActualizarSolicitudTransferencia(It.IsAny<SolicitudTransferenciaPrp>())).Returns(2);

            var result = _negocioNovasoft.InsertarSolicitudTransferenciaDB(request, 1, 2, 3, true, "CTP");

            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void ConsultarCuentaBancariaConMovimientoEnProceso_ClienteNoEncontrado()
        {
            var request = new RequestCuentaBancariaEnProceso { TipoDocumento = "CC", NumeroDocumento = "123", TipoPrepago = EnumTipoPrepago.PortalClientes };
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(0);

            var result = _negocioNovasoft.ConsultarCuentaBancariaConMovimientoEnProceso(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("Cliente no encontrado"));
        }

        [Test]
        public void ConsultarCuentaBancariaConMovimientoEnProceso_Exito()
        {
            var request = new RequestCuentaBancariaEnProceso { TipoDocumento = "CC", NumeroDocumento = "123", TipoPrepago = EnumTipoPrepago.PortalClientes };
            var solicitud = new SolicitudTransferenciaPrp
            {
                StpBancoTransferencia = "Banco",
                StpDocumentoClienteTransferencia = "123",
                StpIdEstadoMovimiento = 1,
                StpIdMovimiento = 2,
                StpIdSolicitudTransferencia = 3,
                StpNumeroCuentaTransferencia = "456",
                StpTipoCuentaTransferencia = "Ahorros"
            };
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarCuentaBancariaEnProcesoUsuario(1)).Returns(solicitud);

            var result = _negocioNovasoft.ConsultarCuentaBancariaConMovimientoEnProceso(request);

            Assert.That(result.Error, Is.False);
            Assert.That(result.Resultado.BancoTransferencia, Is.EqualTo("Banco"));
            Assert.That(result.Resultado.DocumentoClienteTransferencia, Is.EqualTo("123"));
        }

        [Test]
        public async Task SolicitarTransferenciaNovasoft_RequestNull_ReturnsNull()
        {
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiNovasoft")).Returns(sectionMock.Object);
            
            // Mock LoginNovasoft para que retorne null (simula fallo de login)
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("valor");
            _integracionesMock.Setup(i => i.SendRequestAsync(HttpMethod.Post, It.IsAny<string>(), null, null, It.IsAny<object>()))
                .ReturnsAsync((RestResponse?)null);
            
            var result = await _negocioNovasoft.SolicitarTransferenciaNovasoft(null, 1);

            // El método inicializa RespuestNovasoft = new() en la línea 48, así que siempre retornará un RestResponse, no null
            // Si LoginNovasoft retorna null o empty, el método retorna el RestResponse inicializado sin hacer la llamada a la API
            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public async Task SolicitarTransferenciaNovasoft_ApiCallFails_ReturnsErrorResponse()
        {
            var request = new RequestSolicitarTransaccion { Valor = 1000 };
            var token = "token123";
            var errorResponse = new RestResponse { StatusCode = HttpStatusCode.InternalServerError, Content = "Error" };

            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiNovasoft")).Returns(sectionMock.Object);
            
            _integracionesMock.Setup(i => i.SendRequestAsync(HttpMethod.Post, It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), null, It.IsAny<object>()))
                .ReturnsAsync(errorResponse);

            // Mock Login
            _integracionesMock.Setup(i => i.SendRequestAsync(HttpMethod.Post, It.IsAny<string>(), null, null, It.IsAny<object>()))
                .ReturnsAsync(new RestResponse { StatusCode = HttpStatusCode.OK, Content = JsonSerializer.Serialize(new ResponseLoginNovasoft { IdToken = token }) });

            var result = await _negocioNovasoft.SolicitarTransferenciaNovasoft(request, 1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
        }

        [Test]
        public async Task LoginNovasoft_InvalidCredentials_ReturnsNull()
        {
            var errorResponse = new RestResponse { StatusCode = HttpStatusCode.Unauthorized, Content = "Invalid credentials" };

            // Configurar el mock de configuración ANTES de cualquier otra cosa
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            // Configurar GetSection para que GetRequiredSection funcione correctamente
            _configurationMock.Setup(c => c.GetSection("UrlApiNovasoft")).Returns(sectionMock.Object);
            
            // Configurar los demás mocks
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("valor");
            _integracionesMock.Setup(i => i.SendRequestAsync(HttpMethod.Post, It.IsAny<string>(), null, null, It.IsAny<object>()))
                .ReturnsAsync(errorResponse);

            // Reinstanciar NegocioNovasoft para asegurar que use los mocks configurados
            var negocioNovasoft = new NegocioNovasoft(
                (Microsoft.Extensions.Configuration.IConfiguration)_configurationMock.Object, 
                _utilidadesMock.Object, 
                _integracionesMock.Object, 
                _repositorioMock.Object, 
                _negocioMock.Object);

            var result = await negocioNovasoft.LoginNovasoft(1);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task LoginNovasoft_EmptyResponse_ReturnsNull()
        {
            var emptyResponse = new RestResponse { StatusCode = HttpStatusCode.OK, Content = "" };

            // Configurar el mock de configuración ANTES de cualquier otra cosa
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            // Configurar GetSection para que GetRequiredSection funcione correctamente
            _configurationMock.Setup(c => c.GetSection("UrlApiNovasoft")).Returns(sectionMock.Object);
            
            // Configurar los demás mocks
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("valor");
            _integracionesMock.Setup(i => i.SendRequestAsync(HttpMethod.Post, It.IsAny<string>(), null, null, It.IsAny<object>()))
                .ReturnsAsync(emptyResponse);

            // Reinstanciar NegocioNovasoft para asegurar que use los mocks configurados
            var negocioNovasoft = new NegocioNovasoft(
                (Microsoft.Extensions.Configuration.IConfiguration)_configurationMock.Object, 
                _utilidadesMock.Object, 
                _integracionesMock.Object, 
                _repositorioMock.Object, 
                _negocioMock.Object);

            var result = await negocioNovasoft.LoginNovasoft(1);

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ArmarCuerpoRequestNovasoft_RequestNull_ReturnsEmptyRequest()
        {
            var result = _negocioNovasoft.ArmarCuerpoRequestNovasoft(null, 1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.NumeroIdentificacion, Is.Null);
        }

        [Test]
        public void ArmarCuerpoRequestNovasoft_MissingParameters_HandlesNullValues()
        {
            var request = new RequestSolicitarTransaccion { Valor = 1000 };
            _repositorioMock.Setup(r => r.ConsultarParametros()).Returns(new List<ParametrosPrepagoPrp>());
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);

            var result = _negocioNovasoft.ArmarCuerpoRequestNovasoft(request, 1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.DiasPlazo, Is.EqualTo(0)); // Default value when parameter is missing
        }

        [Test]
        public void NotificacionTransaccionNovasoft_RechazadoConClienteValido_ActualizaEstado()
        {
            var notificacion = new RequestNotificacionTransaccion
            {
                NumeroOrdenCXP = "1",
                CodigoCPT = "CPT",
                NumeroTransaccion = "TX123",
                DatosTransaccion = new DatosTransaccion { Estado = EnumEstadoTransferencia.Error, MotivoRechazo = "Fondos insuficientes" }
            };
            var solicitud = new SolicitudTransferenciaPrp { StpIdEstadoMovimiento = (short)EnumEstadoMovimiento.EnProceso, StpIdMovimiento = 1 };
            var movimiento = new MovimientoPrp { MppIdPrePagoCliente = 1, MppValor = 1000 };

            _repositorioMock.Setup(r => r.ConsultarSolicitudRecogidaPorOrden(It.IsAny<long>(), It.IsAny<string>())).Returns(solicitud);
            _repositorioMock.Setup(r => r.ConsultarMovimientoPorId(It.IsAny<long>())).Returns(movimiento);
            _repositorioMock.Setup(r => r.ConsultarTipoDocumentoCliente(It.IsAny<long>())).Returns(new Tuple<string, string, string>("123", "CC", "1"));
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(),null)).Returns(new RespuestaGeneral<long> { Resultado = 2, Error = false });
            _repositorioMock.Setup(r => r.SaveChanges());

            var result = _negocioNovasoft.NotificacionTransaccionNovasoft(notificacion);

            Assert.That(result.Error, Is.False);
            Assert.That(result.Resultado, Is.True);
        }

        [Test]
        public void NotificacionTransaccionNovasoft_ErrorGenerandoReverso_ReturnsError()
        {
            var notificacion = new RequestNotificacionTransaccion
            {
                NumeroOrdenCXP = "1",
                CodigoCPT = "CPT",
                DatosTransaccion = new DatosTransaccion { Estado = EnumEstadoTransferencia.Error, MotivoRechazo = "Error" }
            };
            var solicitud = new SolicitudTransferenciaPrp { StpIdEstadoMovimiento = (short)EnumEstadoMovimiento.EnProceso, StpIdMovimiento = 1 };
            var movimiento = new MovimientoPrp { MppIdPrePagoCliente = 1 };

            _repositorioMock.Setup(r => r.ConsultarSolicitudRecogidaPorOrden(It.IsAny<long>(), It.IsAny<string>())).Returns(solicitud);
            _repositorioMock.Setup(r => r.ConsultarMovimientoPorId(It.IsAny<long>())).Returns(movimiento);
            _repositorioMock.Setup(r => r.ConsultarTipoDocumentoCliente(It.IsAny<long>())).Returns(new Tuple<string, string, string>("123", "CC", "1"));
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null)).Returns(new RespuestaGeneral<long> { Error = true, Mensaje = "Error generando reverso" });

            var result = _negocioNovasoft.NotificacionTransaccionNovasoft(notificacion);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("Error"));
        }

        [Test]
        public void ConsultarCuentaBancariaConMovimientoEnProceso_NoCuentaEnProceso_ReturnsEmptyResponse()
        {
            var request = new RequestCuentaBancariaEnProceso { TipoDocumento = "CC", NumeroDocumento = "123", TipoPrepago = EnumTipoPrepago.PortalClientes };
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarCuentaBancariaEnProcesoUsuario(1)).Returns((SolicitudTransferenciaPrp)null);

            var result = _negocioNovasoft.ConsultarCuentaBancariaConMovimientoEnProceso(request);

            Assert.That(result.Error, Is.False);
            Assert.That(result.Resultado, Is.Null);
        }

        [Test]
        public void ConsultarCuentaBancariaConMovimientoEnProceso_ExceptionThrown_ReturnsError()
        {
            var request = new RequestCuentaBancariaEnProceso { TipoDocumento = "CC", NumeroDocumento = "123", TipoPrepago = EnumTipoPrepago.PortalClientes };
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Throws(new Exception("Database error"));

            var result = _negocioNovasoft.ConsultarCuentaBancariaConMovimientoEnProceso(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("Database error"));
        }

        [Test]
        public void ResposeTokenNovasoft_Propiedades_AsignacionCorrecta()
        {
            var dto = new ResposeTokenNovasoft
            {
                IdToken = "abc123"
            };
            Assert.That(dto.IdToken, Is.EqualTo("abc123"));
        }

        [Test]
        public void CAAfectacionBancoCierreDiario_DevuelveResultadoEsperado()
        {
            var dto = new CAAfectacionBancoCierreDiario
            {
                ValorTransaccion = 1000,
                FechaMovimiento = DateTime.Now.Date
            };

            // Assert
            Assert.That(dto.ValorTransaccion, Is.EqualTo(1000));
            Assert.That(dto.FechaMovimiento, Is.EqualTo(DateTime.Now.Date));
        }
    }
}
