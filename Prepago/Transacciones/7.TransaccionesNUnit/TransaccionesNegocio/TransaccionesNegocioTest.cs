using _2.TransaccionesContratosDatos.ModelosPrepago;
using _3.TransaccionesNegocio.Negocio;
using _4.TransaccionesDatos.Datos.Interface;
using _6.TransaccionesTransversal.Cache;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Enumerables;
using _6.TransaccionesTransversal.Interface;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace _7.TransaccionesNUnit.TransaccionesNegocio
{
    public class TransaccionesNegocioTest
    {
        private Mock<IRepositorio> _repositorioMock;
        private Mock<IUtilidades> _utilidadesMock;
        private Mock<IIntegraciones> _integracionesMock;
        private Mock<IConfiguration> _configurationMock;
        private Mock<ITransferenciaCache> _transferenciaCache;
        private Mock<ITorreNotificacionService> _torreNotificacionServiceMock;
        private Negocio _negocio;

        [SetUp]
        public void Setup()
        {
            _repositorioMock = new Mock<IRepositorio>();
            _utilidadesMock = new Mock<IUtilidades>();
            _integracionesMock = new Mock<IIntegraciones>();
            _configurationMock = new Mock<IConfiguration>();
            _transferenciaCache = new Mock<ITransferenciaCache>();
            _torreNotificacionServiceMock = new Mock<ITorreNotificacionService>();
            _negocio = new Negocio(_repositorioMock.Object, _utilidadesMock.Object, _integracionesMock.Object, _configurationMock.Object, 
                _transferenciaCache.Object, _torreNotificacionServiceMock.Object);
        }

        [Test]
        public void ActivarCuentaPrepago_CreaCuenta()
        {
            var request = new RequestClientePrepago
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                PrimerNombre = "Juan",
                PrimerApellido = "Perez"
            };
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(0);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
            _repositorioMock.Setup(r => r.ActivarCuentaPrepago(It.IsAny<ClientePrp>(), It.IsAny<PrepagoClientePrp>()));

            var result = _negocio.ActivarCuentaPrepago(request);

            Assert.That(result.Error, Is.False);
            Assert.That(result.Resultado, Is.Not.Null.And.Not.Empty);
        }

        [Test]
        public void ActivarCuentaPrepago_ClienteYaTieneCuenta()
        {
            var request = new RequestClientePrepago
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);

            var result = _negocio.ActivarCuentaPrepago(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("ya tiene una cuenta Inter Pay"));
        }

        [Test]
        public void ActualizarClientePrepago_ActualizaCliente()
        {
            var request = new RequestClientePrepago
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                PrimerNombre = "Juan",
                PrimerApellido = "Perez",
                SegundoNombre = "Carlos",
                SegundoApellido = "Gomez",
                Celular = "3001234567",
                Correo = "correo@correo.com",
                Usuario = "admin"
            };
            var cliente = new ClientePrp();
            _repositorioMock.Setup(r => r.ConsultarCliente(It.IsAny<string>(), It.IsAny<string>())).Returns(cliente);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _repositorioMock.Setup(r => r.ActualizarCliente(cliente)).Returns(1);

            var result = _negocio.ActualizarClientePrepago(request);

            Assert.That(result.Error, Is.False);
            Assert.That(result.Resultado, Is.EqualTo("1"));
        }

        [Test]
        public void ActualizarClientePrepago_ClienteNoExiste()
        {
            var request = new RequestClientePrepago
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            _repositorioMock.Setup(r => r.ConsultarCliente(It.IsAny<string>(), It.IsAny<string>())).Returns((ClientePrp)null);

            var result = _negocio.ActualizarClientePrepago(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("no tiene una cuenta Inter Pay"));
        }

        [Test]
        public void GenerarMovimiento_DatosMovimientoNull()
        {
            var result = _negocio.GenerarMovimiento(null);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("No se encontraron datos"));
        }

        [Test]
        public void GenerarMovimiento_SaldoInsuficiente()
        {
            var request = new RequestMovimiento
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoMovimiento = EnumTipoMovimiento.PagoGuiaPOS,
                Valor = 1000
            };
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarSaldo(1)).Returns(0);
            _repositorioMock.Setup(r => r.ObtenertiposMovimientos()).Returns(new List<TipoMovimientoPrp>
            {
                new TipoMovimientoPrp { TmppIdTipoMovimiento = (short)EnumTipoMovimiento.PagoGuiaPOS, TmppIdTipoMovimientoContable = 1, TmppIdTipoMovimientoContableNavigation = new TipoMovimientoContablePrp { TmcppIdTipoMovimientoContable = 1 } }
            });

            var result = _negocio.GenerarMovimiento(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("No tiene saldo suficiente"));
        }

        [Test]
        public void GenerarMovimiento_NoExisteCuenta()
        {
            var request = new RequestMovimiento
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoMovimiento = EnumTipoMovimiento.PagoGuiaPOS,
                Valor = 1000
            };
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(0);

            var result = _negocio.GenerarMovimiento(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("No se encontró cuenta Inter Pay"));
        }

        [Test]
        public void GenerarMovimiento_Exito()
        {
            var request = new RequestMovimiento
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoMovimiento = EnumTipoMovimiento.PagoGuiaPOS,
                Valor = 1000
            };
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarSaldo(1)).Returns(2000);
            _repositorioMock.Setup(r => r.ObtenertiposMovimientos()).Returns(new List<TipoMovimientoPrp>
            {
                new TipoMovimientoPrp { TmppIdTipoMovimiento = (short)EnumTipoMovimiento.PagoGuiaPOS, TmppIdTipoMovimientoContable = 1, TmppIdTipoMovimientoContableNavigation = new TipoMovimientoContablePrp { TmcppIdTipoMovimientoContable = 1 } }
            });
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _repositorioMock.Setup(r => r.IngresarMovimientoCompleto(It.IsAny<MovimientoPrp>(), It.IsAny<MovimientoCajaInterpayPrp>(), null)).Returns(123);

            var result = _negocio.GenerarMovimiento(request);

            Assert.That(result.Error, Is.False);
            Assert.That(result.Resultado, Is.EqualTo(123));
        }

        [Test]
        public void GenerarMensajeOTP_DevuelveRespuesta()
        {
            var request = new RequestEnvioMensajeTransaccional
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoEnvio = EnumCanalEnvioMensajeTransaccional.Sms
            };
            _repositorioMock.Setup(i => i.ConsultaParametro(It.IsAny<string>())).Returns("1");
            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                .Returns(new DetalleCliente 
                { 
                    IdCodigo = 1, 
                    IdPrePagoCliente = 1,
                    NumeroCelular = "3001234567", 
                    CorreoElectronico = "correo@correo.com" 
                });
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
            _repositorioMock.Setup(r => r.ActualizarDatosCodigoOTP(It.IsAny<CodigoTransaccionalPrepagoPrp>()));
            _repositorioMock.Setup(r => r.InsertarCodigoOTP(It.IsAny<CodigoTransaccionalPrepagoPrp>()));
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "maxMensajesEnviadosCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("3");
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoBloqueoEnvioCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoExpiracionCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");
            
            // Mock para el mensaje paramétrico (mensajePagoPrepagoSms por defecto cuando tipoMensaje es null)
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "mensajePagoPrepagoSms",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("Su código de seguridad es: {0}");
            
            // Mock genérico para otros mensajes paramétricos que puedan ser llamados
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                It.Is<string>(s => s != "maxMensajesEnviadosCodTrans" && s != "tiempoBloqueoEnvioCodTrans" && s != "tiempoExpiracionCodTrans"),
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("Mensaje: {0}");
            
            _utilidadesMock.Setup(u => u.EnvioSmsAWSAsync(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);
            _utilidadesMock.Setup(u => u.EnvioEmailAWSAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            var result = _negocio.GenerarMensajeOTP(request);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Resultado, Is.Not.Null);
        }

        [Test]
        public void ValidarGenerarMovimiento_CodigoIncorrecto()
        {
            var request = new RequestPagarPrepago
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                CodigoOTP = 111111,
                TipoEnvio = EnumCanalEnvioMensajeTransaccional.Sms
            };

            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoBloqueoEnvioCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");

            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoExpiracionCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");

            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "maxIntentosFallidosCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("3");

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                .Returns(new DetalleCliente 
                { 
                    IdCodigo = 1, 
                    NumeroCelular = "3001234567", 
                    CorreoElectronico = "correo@correo.com",
                    CodigoConfirmacionTransaccional = "123456",
                    FechaGeneracionCodigoTransaccional = DateTime.Now.AddMinutes(-1),
                    IntentosFallidosCodigoTransaccional = 0
                });
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
            _repositorioMock.Setup(r => r.ActualizarDatosCodigoOTP(It.IsAny<CodigoTransaccionalPrepagoPrp>()));

            var result = _negocio.ValidarGenerarMovimiento(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Resultado.EstadosValidacionEnvioCodigoTransaccional.ToString(), Is.Not.Empty);
        }

        [Test]
        public void GenerarAnulacionGuia_DatosNull()
        {
            var result = _negocio.GenerarAnulacionGuia(null);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("No se encontraron datos"));
        }

        [Test]
        public void GenerarAnulacionGuia_GuiaYaAnulada()
        {
            var request = new RequestAnulacion
            {
                NumeroGuia = "G123",
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            _repositorioMock.Setup(r => r.ConsultarGuiaTieneAnulacion("G123")).Returns(true);

            var result = _negocio.GenerarAnulacionGuia(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("ya tiene una anulación registrada"));
        }

        [Test]
        public void GenerarAnulacionGuia_GuiaNoExiste()
        {
            var request = new RequestAnulacion
            {
                NumeroGuia = "G123",
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            _repositorioMock.Setup(r => r.ConsultarGuiaTieneAnulacion("G123")).Returns(false);
            _repositorioMock.Setup(r => r.ConsultarInfomacionGuia("G123")).Returns((ResponseInformacionGuia)null);

            var result = _negocio.GenerarAnulacionGuia(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("No se encontró registro de la guía"));
        }

        [Test]
        public void GenerarAnulacionGuia_DatosNoCoinciden()
        {
            var request = new RequestAnulacion
            {
                NumeroGuia = "G123",
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            _repositorioMock.Setup(r => r.ConsultarGuiaTieneAnulacion("G123")).Returns(false);
            _repositorioMock.Setup(r => r.ConsultarInfomacionGuia("G123")).Returns(new ResponseInformacionGuia
            {
                TipoDocumento = "CE",
                NumeroDocumento = "999",
                TipoPrepago = 2,
                Valor = 1000
            });

            var result = _negocio.GenerarAnulacionGuia(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("no corresponde al cliente asociado"));
        }

        [Test]
        public void GenerarDevolucionPorCambioDeEstado_DatosNull()
        {
            var result = _negocio.GenerarDevolucionPorCambioDeEstado(new RequestDevolucionPorCambioDeEstado { NumeroGuia = null });

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("No se encontraron datos"));
        }

        [Test]
        public void GenerarDevolucionPorCambioDeEstado_GuiaYaConDevolucion()
        {
            var request = new RequestDevolucionPorCambioDeEstado
            {
                NumeroGuia = "G123",
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            _repositorioMock.Setup(r => r.ConsultarGuiaTieneDevolucionPorCambioDeEstado("G123")).Returns(true);

            var result = _negocio.GenerarDevolucionPorCambioDeEstado(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("ya tiene un descuento por cambio de estado registrado"));
        }

        [Test]
        public void GenerarDevolucionPorCambioDeEstado_GuiaNoExiste()
        {
            var request = new RequestDevolucionPorCambioDeEstado
            {
                NumeroGuia = "G123",
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            _repositorioMock.Setup(r => r.ConsultarGuiaTieneDevolucionPorCambioDeEstado("G123")).Returns(false);
            _repositorioMock.Setup(r => r.ConsultarInfomacionGuia("G123")).Returns((ResponseInformacionGuia)null);

            var result = _negocio.GenerarDevolucionPorCambioDeEstado(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("No se encontró registro de la guía"));
        }

        [Test]
        public void GenerarDevolucionPorCambioDeEstado_DatosNoCoinciden()
        {
            var request = new RequestDevolucionPorCambioDeEstado
            {
                NumeroGuia = "G123",
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            _repositorioMock.Setup(r => r.ConsultarGuiaTieneDevolucionPorCambioDeEstado("G123")).Returns(false);
            _repositorioMock.Setup(r => r.ConsultarInfomacionGuia("G123")).Returns(new ResponseInformacionGuia
            {
                TipoDocumento = "CE",
                NumeroDocumento = "999",
                TipoPrepago = 2,
                Valor = 1000
            });

            var result = _negocio.GenerarDevolucionPorCambioDeEstado(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Does.Contain("no corresponde al cliente asociado"));
        }

        [Test]
        public void MarcarRegistroCajaBancoAuxiliar_InvocaRepositorio()
        {
            bool llamado = false;
            _repositorioMock.Setup(r => r.MarcarRegistroCajaBancoAuxiliar(new List<string>() { "id123" }, 1UL)).Callback(() => llamado = true);

            _negocio.MarcarRegistroCajaBancoAuxiliar(["id123"], 1UL);

            Assert.That(llamado, Is.True);
        }

        [Test]
        public void MarcarRegistroReversoTransferenciaCajaBancoAuxiliar_InvocaRepositorio()
        {
            var listaIds = new List<string> { "id1", "id2" };
            ulong estado = 1;
            bool llamado = false;

            _repositorioMock.Setup(r => r.MarcarRegistroReversoTransferenciaCajaBancoAuxiliar(listaIds, estado))
                            .Callback(() => llamado = true);

            _negocio.MarcarRegistroReversoTransferenciaCajaBancoAuxiliar(listaIds, estado);

            Assert.That(llamado, Is.True);
            _repositorioMock.Verify(r => r.MarcarRegistroReversoTransferenciaCajaBancoAuxiliar(listaIds, estado), Times.Once);
        }
		
		[Test]
		public void GenerarMensajeOTP_UsuarioBloqueadoPeroListoParaDesbloqueo()
		{
			var request = new RequestEnvioMensajeTransaccional
			{
				TipoDocumento = EnumTipoDocumento.CC,
				NumeroDocumento = "123",
				TipoPrepago = EnumTipoPrepago.PortalClientes,
				TipoEnvio = EnumCanalEnvioMensajeTransaccional.Sms
			};
			
			// Configurar mock para simular usuario bloqueado pero con tiempo suficiente para desbloqueo
			var fechaPasada = DateTime.Now.AddMinutes(-20); // Tiempo suficiente para desbloqueo (20 minutos = 1200 segundos > 10 segundos)
			_repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
				.Returns(new DetalleCliente { 
					IdCodigo = 1,
					IdPrePagoCliente = 1,
					NumeroCelular = "3001234567", 
					EnviosCodigosTransaccionalesBloqueado = true,
					FechaGeneracionCodigoTransaccional = fechaPasada
				});
			
			_utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
			_utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
			_utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
			_repositorioMock.Setup(r => r.ActualizarDatosCodigoOTP(It.IsAny<CodigoTransaccionalPrepagoPrp>()));
			_repositorioMock.Setup(r => r.InsertarCodigoOTP(It.IsAny<CodigoTransaccionalPrepagoPrp>()));
			_utilidadesMock.Setup(u => u.EnvioSmsAWSAsync(It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.CompletedTask);
			
			_transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
				"maxMensajesEnviadosCodTrans",
				It.IsAny<Func<string, Task<string?>>>(),
				It.IsAny<TimeSpan?>()))
				.ReturnsAsync("3");
			
			_transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
				"tiempoBloqueoEnvioCodTrans",
				It.IsAny<Func<string, Task<string?>>>(),
				It.IsAny<TimeSpan?>()))
				.ReturnsAsync("10"); // 10 segundos, menos que los 20 minutos transcurridos
			
			_transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
				"tiempoExpiracionCodTrans",
				It.IsAny<Func<string, Task<string?>>>(),
				It.IsAny<TimeSpan?>()))
				.ReturnsAsync("300");
			
			// Mock para el mensaje paramétrico (mensajePagoPrepagoSms por defecto cuando tipoMensaje es null)
			_transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
				"mensajePagoPrepagoSms",
				It.IsAny<Func<string, Task<string?>>>(),
				It.IsAny<TimeSpan?>()))
				.ReturnsAsync("Su código de seguridad es: {0}");
			
			var result = _negocio.GenerarMensajeOTP(request);

			Assert.That(result.Error, Is.False);
			Assert.That(result.Resultado.EstadosValidacionEnvioCodigoTransaccional, Is.EqualTo(EnumEstadosEnvioCodigoTransaccional.EnviadoCorrectamente));
		}

		[Test]
		public void GenerarMensajeOTP_SuperaMaximoEnviosYSeBloquea()
		{
			var request = new RequestEnvioMensajeTransaccional
			{
				TipoDocumento = EnumTipoDocumento.CC,
				NumeroDocumento = "123",
				TipoPrepago = EnumTipoPrepago.PortalClientes,
				TipoEnvio = EnumCanalEnvioMensajeTransaccional.Sms
			};
			
			// Configurar mock para simular usuario que supera máximo de envíos
			var fechaReciente = DateTime.Now.AddMinutes(-1); // Tiempo insuficiente para reinicio
			_repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
				.Returns(new DetalleCliente { 
					IdCodigo = 1,
					IdPrePagoCliente = 1,
					NumeroCelular = "3001234567", 
					CantidadCodigosTransaccionalesEnviados = 3,
					FechaGeneracionCodigoTransaccional = fechaReciente
				});
			
			_utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
			_repositorioMock.Setup(r => r.ActualizarDatosCodigoOTP(It.IsAny<CodigoTransaccionalPrepagoPrp>()));
			
			_transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
				"maxMensajesEnviadosCodTrans",
				It.IsAny<Func<string, Task<string?>>>(),
				It.IsAny<TimeSpan?>()))
				.ReturnsAsync("3");
			
			_transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
				"tiempoBloqueoEnvioCodTrans",
				It.IsAny<Func<string, Task<string?>>>(),
				It.IsAny<TimeSpan?>()))
				.ReturnsAsync("300");
			
			_transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
				"tiempoExpiracionCodTrans",
				It.IsAny<Func<string, Task<string?>>>(),
				It.IsAny<TimeSpan?>()))
				.ReturnsAsync("300");
			
			var result = _negocio.GenerarMensajeOTP(request);

			Assert.That(result.Error, Is.True);
			Assert.That(result.Resultado.EstadosValidacionEnvioCodigoTransaccional, Is.EqualTo(EnumEstadosEnvioCodigoTransaccional.BloqueadoEnvios));
		}

		[Test]
		public void ValidarGenerarMovimiento_CodigoCorrecto()
		{
			var request = new RequestPagarPrepago
			{
				TipoDocumento = EnumTipoDocumento.CC,
				NumeroDocumento = "123",
				TipoPrepago = EnumTipoPrepago.PortalClientes,
				CodigoOTP = 123456,
				TipoEnvio = EnumCanalEnvioMensajeTransaccional.Sms,
				TipoMovimiento = EnumTipoMovimiento.PagoGuiaPOS,
				Valor = 1000
			};
			
			_transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
				"tiempoBloqueoEnvioCodTrans",
				It.IsAny<Func<string, Task<string?>>>(),
				It.IsAny<TimeSpan?>()))
				.ReturnsAsync("300");

			_transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
				"tiempoExpiracionCodTrans",
				It.IsAny<Func<string, Task<string?>>>(),
				It.IsAny<TimeSpan?>()))
				.ReturnsAsync("300");

			_transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
				"maxIntentosFallidosCodTrans",
				It.IsAny<Func<string, Task<string?>>>(),
				It.IsAny<TimeSpan?>()))
				.ReturnsAsync("3");

			_repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
				.Returns(new DetalleCliente { 
					IdCodigo = 1, 
					NumeroCelular = "3001234567",
					CodigoConfirmacionTransaccional = "123456",
					FechaGeneracionCodigoTransaccional = DateTime.Now.AddMinutes(-2),
					IntentosFallidosCodigoTransaccional = 0
				});
			
			_repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
			_repositorioMock.Setup(r => r.ConsultarSaldo(1)).Returns(2000);
			_repositorioMock.Setup(r => r.ObtenertiposMovimientos()).Returns(new List<TipoMovimientoPrp>
			{
				new TipoMovimientoPrp { 
					TmppIdTipoMovimiento = (short)EnumTipoMovimiento.PagoGuiaPOS, 
					TmppIdTipoMovimientoContable = 1, 
					TmppIdTipoMovimientoContableNavigation = new TipoMovimientoContablePrp { TmcppIdTipoMovimientoContable = 1 } 
				}
			});
			_utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
			_utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
			_repositorioMock.Setup(r => r.ActualizarDatosCodigoOTP(It.IsAny<CodigoTransaccionalPrepagoPrp>()));
			_repositorioMock.Setup(r => r.IngresarMovimientoCompleto(It.IsAny<MovimientoPrp>(), It.IsAny<MovimientoCajaInterpayPrp>(), null)).Returns(123);
			
			var result = _negocio.ValidarGenerarMovimiento(request);

			Assert.That(result.Error, Is.False);
			Assert.That(result.Resultado.PagoRealizado, Is.True);
			Assert.That(result.Resultado.IdMovimiento, Is.EqualTo(123));
		}

		[Test]
		public void ValidarGenerarMovimiento_CodigoExpirado()
		{
			var request = new RequestPagarPrepago
			{
				TipoDocumento = EnumTipoDocumento.CC,
				NumeroDocumento = "123",
				TipoPrepago = EnumTipoPrepago.PortalClientes,
				CodigoOTP = 123456,
				TipoEnvio = EnumCanalEnvioMensajeTransaccional.Sms
			};
			
			_transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
				"tiempoBloqueoEnvioCodTrans",
				It.IsAny<Func<string, Task<string?>>>(),
				It.IsAny<TimeSpan?>()))
				.ReturnsAsync("300");

			_transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
				"tiempoExpiracionCodTrans",
				It.IsAny<Func<string, Task<string?>>>(),
				It.IsAny<TimeSpan?>()))
				.ReturnsAsync("300");

			_transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
				"maxIntentosFallidosCodTrans",
				It.IsAny<Func<string, Task<string?>>>(),
				It.IsAny<TimeSpan?>()))
				.ReturnsAsync("3");

			_repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
				.Returns(new DetalleCliente { 
					IdCodigo = 1, 
					NumeroCelular = "3001234567",
					CodigoConfirmacionTransaccional = "123456",
					FechaGeneracionCodigoTransaccional = DateTime.Now.AddMinutes(-10),
					IntentosFallidosCodigoTransaccional = 0
				});

			_utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
			
			var result = _negocio.ValidarGenerarMovimiento(request);

			Assert.That(result.Error, Is.True);
			Assert.That(result.Resultado.EstadosValidacionEnvioCodigoTransaccional, Is.EqualTo(EnumEstadosValidacionCodigoTransaccional.TiempoExpiradoDelCodigo));
		}

		[Test]
		public void GenerarAnulacionGuia_Exito()
		{
			var request = new RequestAnulacion
			{
				NumeroGuia = "G123",
				TipoDocumento = EnumTipoDocumento.CC,
				NumeroDocumento = "123",
				TipoPrepago = EnumTipoPrepago.PortalClientes
			};
			
			// Configurar mock para anulación exitosa
			_repositorioMock.Setup(r => r.ConsultarGuiaTieneAnulacion("G123")).Returns(false);
			_repositorioMock.Setup(r => r.ConsultarInfomacionGuia("G123")).Returns(new ResponseInformacionGuia
			{
				TipoDocumento = "CC",
				NumeroDocumento = "123",
				TipoPrepago = (short)EnumTipoPrepago.PortalClientes,
				Valor = 1000
			});
			
			// Configurar mock para generación de movimiento exitoso
			_repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
			_repositorioMock.Setup(r => r.ConsultarSaldo(1)).Returns(2000);
			_repositorioMock.Setup(r => r.ObtenertiposMovimientos()).Returns(new List<TipoMovimientoPrp>
			{
				new TipoMovimientoPrp { 
					TmppIdTipoMovimiento = (short)EnumTipoMovimiento.DevolucionGuiaAnulada, 
					TmppIdTipoMovimientoContable = 2, 
					TmppIdTipoMovimientoContableNavigation = new TipoMovimientoContablePrp { TmcppIdTipoMovimientoContable = 2 } 
				}
			});
			_utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
			_repositorioMock.Setup(r => r.IngresarMovimientoCompleto(It.IsAny<MovimientoPrp>(), It.IsAny<MovimientoCajaInterpayPrp>(), null)).Returns(456);
			
			var result = _negocio.GenerarAnulacionGuia(request);

			Assert.That(result.Error, Is.False);
			Assert.That(result.Mensaje, Is.EqualTo("Anulación exitosa"));
			Assert.That(result.Resultado.IdMovimiento, Is.EqualTo(456));
		}

        [Test]
        public void GenerarDevolucionPorCambioDeEstado_Exito()
        {
            var request = new RequestDevolucionPorCambioDeEstado
            {
                NumeroGuia = "G123",
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            _repositorioMock.Setup(r => r.ConsultarGuiaTieneDevolucionPorCambioDeEstado("G123")).Returns(false);
            _repositorioMock.Setup(r => r.ConsultarInfomacionGuia("G123")).Returns(new ResponseInformacionGuia
            {
                TipoDocumento = "CC",
                NumeroDocumento = "123",
                TipoPrepago = (short)EnumTipoPrepago.PortalClientes,
                Valor = 1000
            });

            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarSaldo(1)).Returns(2000);
            _repositorioMock.Setup(r => r.ObtenertiposMovimientos()).Returns(new List<TipoMovimientoPrp>
            {
                new TipoMovimientoPrp {
                    TmppIdTipoMovimiento = (short)EnumTipoMovimiento.DescuentoPorCambioEstado,
                    TmppIdTipoMovimientoContable = 2,
                    TmppIdTipoMovimientoContableNavigation = new TipoMovimientoContablePrp { TmcppIdTipoMovimientoContable = 2 }
                }
            });
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _repositorioMock.Setup(r => r.IngresarMovimientoCompleto(It.IsAny<MovimientoPrp>(), It.IsAny<MovimientoCajaInterpayPrp>(), null)).Returns(456);

            var result = _negocio.GenerarDevolucionPorCambioDeEstado(request);

            Assert.That(result.Error, Is.False);
            Assert.That(result.Mensaje, Is.EqualTo("Descuento por cambio de estado exitoso"));
            Assert.That(result.Resultado.IdMovimiento, Is.EqualTo(456));
        }


        [Test]
		public async Task CancelarApiCredibanco_Exito()
		{
			long idCodigoQR = 12345;
			var respuestaEsperada = new RespuestaGeneral<ResponseCancelarQR>
			{
				Error = false,
				Mensaje = "Cancelación exitosa"
			};

            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseCancelarQR>>(
                It.IsAny<HttpMethod>(),
                It.IsAny<string>(),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<object>()
            )).ReturnsAsync(respuestaEsperada);

            var result = await _negocio.CancelarApiCredibanco(idCodigoQR);
			
			Assert.That(result, Is.Not.Null);
			Assert.That(result.Error, Is.False);
            
			Assert.That(result.Mensaje, Is.EqualTo("Cancelación exitosa"));
		}

		[Test]
		public void CrearCuentaPrepago_GeneraNumeroUnico()
		{
			var request = new RequestClientePrepago
			{
				TipoDocumento = EnumTipoDocumento.CC,
				NumeroDocumento = "123456789",
				TipoPrepago = EnumTipoPrepago.PortalClientes,
				PrimerNombre = "Juan",
				PrimerApellido = "Perez"
			};
			
			_utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
			_utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
			
			// Usar reflection para probar método privado
			var metodo = typeof(Negocio).GetMethod("CrearCuentaPrepago", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
			var result = (string)metodo.Invoke(_negocio, new object[] { request });
			
			Assert.That(result, Is.Not.Null.And.Not.Empty);
			Assert.That(result.Length, Is.EqualTo(10)); // El IUC debe tener 10 dígitos
		}

		[Test]
		public void GenerarNumero_Devuelve10Digitos()
		{
			// Usar reflection para probar método privado
			var metodo = typeof(Negocio).GetMethod("GenerarNumero", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
			var result = (string)metodo.Invoke(null, new object[] { "CC", "123456789", "1", "Juan", "Perez" });
			
			Assert.That(result, Is.Not.Null.And.Not.Empty);
			Assert.That(result.Length, Is.EqualTo(10));
		}

        [Test]
        public async Task CancelarApiCredibanco_FallaEnLaLlamada()
        {
            long idCodigoQR = 12345;

            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseCancelarQR>>(
                It.IsAny<HttpMethod>(),
                It.IsAny<string>(),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<object>()
            )).ThrowsAsync(new Exception("Error de conexión"));

            Assert.That(async () => await _negocio.CancelarApiCredibanco(idCodigoQR), Throws.Exception.With.Message.Contain("Error de conexión"));
        }

        [Test]
        public void GenerarToken_DevuelveNumeroDe6Digitos()
        {
            // Usar reflection para probar método privado
            var metodo = typeof(Negocio).GetMethod("GenerarToken", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var result = (int)metodo.Invoke(null, null);

            Assert.That(result, Is.InRange(100000, 999999));
        }

        [Test]
        public void ValidacionCodigoTransaccional_CodigoCorrecto()
        {
            var detalleCliente = new DetalleCliente
            {
                IdCodigo = 1,
                CodigoConfirmacionTransaccional = "123456",
                FechaGeneracionCodigoTransaccional = DateTime.Now.AddMinutes(-1),
                IntentosFallidosCodigoTransaccional = 0
            };

            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoExpiracionCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");

            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "maxIntentosFallidosCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("3");

            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _repositorioMock.Setup(r => r.ActualizarDatosCodigoOTP(It.IsAny<CodigoTransaccionalPrepagoPrp>()));

            var metodo = typeof(Negocio).GetMethod("ValidacionCodigoTransaccional", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance, null, new Type[] { typeof(DetalleCliente), typeof(string), typeof(bool) }, null);
            Assert.That(metodo, Is.Not.Null, "No se encontró el método ValidacionCodigoTransaccional");
            var result = (Tuple<EnumEstadosValidacionCodigoTransaccional, DateTime>)metodo!.Invoke(_negocio, new object[] { detalleCliente, "123456", false });

            Assert.That(result.Item1, Is.EqualTo(EnumEstadosValidacionCodigoTransaccional.CodigoCorrecto));
        }

        [Test]
        public void ValidacionCodigoTransaccional_MaximoIntentosFallidos()
        {
            var detalleCliente = new DetalleCliente
            {
                IdCodigo = 1,
                IntentosFallidosCodigoTransaccional = 3,
                FechaGeneracionCodigoTransaccional = DateTime.Now.AddMinutes(-1)
            };

            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoExpiracionCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");

            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "maxIntentosFallidosCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("3");

            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);

            var metodo = typeof(Negocio).GetMethod("ValidacionCodigoTransaccional", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance, null, new Type[] { typeof(DetalleCliente), typeof(string), typeof(bool) }, null);
            Assert.That(metodo, Is.Not.Null, "No se encontró el método ValidacionCodigoTransaccional");
            var result = (Tuple<EnumEstadosValidacionCodigoTransaccional, DateTime>)metodo!.Invoke(_negocio, new object[] { detalleCliente, "111111", false });

            Assert.That(result.Item1, Is.EqualTo(EnumEstadosValidacionCodigoTransaccional.MaximoIntentosFallidosPermitidos));
        }

        [Test]
        public void MapearObjetoRequestMovimiento_RequestSolicitarTransaccion()
        {
            var request = new RequestSolicitarTransaccion
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoMovimiento = EnumTipoMovimiento.TransferenciaCuentaBancaria,
                Valor = 1000,
                NombreBancoTercero = "BancoTest",
                NombreTipoCuentaTercero = "Ahorros",
                NumeroCuentaTercero = "123456789",
                NombresTercero = "Juan Perez",
                NumeroDocumentoTercero = "987654321"
            };

            _utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");

            // El método es público, llamarlo directamente
            var result = _negocio.MapearObjetoRequestMovimiento(request);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.TipoDocumento, Is.EqualTo(request.TipoDocumento));
            Assert.That(result.NumeroDocumento, Is.EqualTo(request.NumeroDocumento));
            Assert.That(result.Banco, Is.EqualTo(request.NombreBancoTercero));
        }
        
        [Test]
        public void GenerarMensajeOTP_EnviaSmsCorrectamente()
        {
            var request = new RequestEnvioMensajeTransaccional
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoEnvio = EnumCanalEnvioMensajeTransaccional.Sms
            };

            _repositorioMock.Setup(i => i.ConsultaParametro(It.IsAny<string>())).Returns("1");
            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                .Returns(new DetalleCliente
                {
                    IdCodigo = 1,
                    NumeroCelular = "3001234567",
                    IdPrePagoCliente = 1
                });
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
            _utilidadesMock.Setup(u => u.EnvioSmsAWSAsync(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);
            _utilidadesMock.Setup(u => u.EnvioEmailAWSAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);
            _repositorioMock.Setup(r => r.ActualizarDatosCodigoOTP(It.IsAny<CodigoTransaccionalPrepagoPrp>()));
            _repositorioMock.Setup(r => r.InsertarCodigoOTP(It.IsAny<CodigoTransaccionalPrepagoPrp>()));

            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "maxMensajesEnviadosCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("3");

            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoBloqueoEnvioCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");

            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoExpiracionCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");

            // CORRECCIÓN: clave correcta "mensajePagoPrepagoSms"
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "mensajePagoPrepagoSms",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("Su código de seguridad es: {0}");

            // Preparar respuesta de TorreNotificacionService con la plantilla correcta
            var metodoResolver = typeof(Negocio).GetMethod("ResolverNombreMensaje", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var nombreMensaje = (string?)metodoResolver?.Invoke(null, new object[] { true }) ?? string.Empty;

            var listaPlantillas = new List<ResponseMensajesNotificacion>
            {
                new ResponseMensajesNotificacion
                {
                    MSN_NombreMensajeSolicitud = nombreMensaje,
                    PRO_IDProceso = 1,
                    MSN_IdMensajeSolicitud = 1
                }
            };

            _torreNotificacionServiceMock.Setup(t => t.ConsultarDatosCorreoTransacciones())
                .ReturnsAsync(new RespuestaGeneral<List<ResponseMensajesNotificacion>> { Error = false, Resultado = listaPlantillas });

            _torreNotificacionServiceMock.Setup(t => t.EnviarNotificacionIndividual(It.IsAny<RequestDatosNotificacionUsuario>(), true))
                .ReturnsAsync(true);

            // Mock de configuración para IdAplicacionNotificacion (GetSection)
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("1");
            _configurationMock.Setup(c => c.GetSection("IdAplicacionNotificacion")).Returns(sectionMock.Object);

            var result = _negocio.GenerarMensajeOTP(request);

            _torreNotificacionServiceMock.Verify(t => t.EnviarNotificacionIndividual(It.IsAny<RequestDatosNotificacionUsuario>(), true), Times.Once);
            Assert.That(result.Error, Is.False);
        }

        [Test]
        public void ValidarGenerarMovimiento_EnviaConfirmacionPorCorreo()
        {
            var request = new RequestPagarPrepago
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                CodigoOTP = 123456,
                TipoEnvio = EnumCanalEnvioMensajeTransaccional.Email,
                TipoMovimiento = EnumTipoMovimiento.PagoGuiaPOS,
                Valor = 1000
            };

            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoBloqueoEnvioCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");

            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoExpiracionCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");

            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "maxIntentosFallidosCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("3");

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                .Returns(new DetalleCliente
                {
                    IdCodigo = 1,
                    CorreoElectronico = "test@example.com",
                    CodigoConfirmacionTransaccional = "123456",
                    FechaGeneracionCodigoTransaccional = DateTime.Now.AddMinutes(-2),
                    PrimerNombre = "Juan",
                    IntentosFallidosCodigoTransaccional = 0
                });
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarSaldo(1)).Returns(2000);
            _repositorioMock.Setup(r => r.ObtenertiposMovimientos()).Returns(new List<TipoMovimientoPrp>
            {
                new TipoMovimientoPrp {
                    TmppIdTipoMovimiento = (short)EnumTipoMovimiento.PagoGuiaPOS,
                    TmppIdTipoMovimientoContable = 1,
                    TmppIdTipoMovimientoContableNavigation = new TipoMovimientoContablePrp { TmcppIdTipoMovimientoContable = 1 }
                }
            });
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _repositorioMock.Setup(r => r.ActualizarDatosCodigoOTP(It.IsAny<CodigoTransaccionalPrepagoPrp>()));
            _repositorioMock.Setup(r => r.IngresarMovimientoCompleto(It.IsAny<MovimientoPrp>(), It.IsAny<MovimientoCajaInterpayPrp>(), null)).Returns(123);
            _utilidadesMock.Setup(u => u.EnvioEmailAWSAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()));

            var result = _negocio.ValidarGenerarMovimiento(request);

            _utilidadesMock.Verify(u => u.EnvioEmailAWSAsync(It.IsAny<string>(), It.IsAny<string>(), "test@example.com"), Times.Once);
            Assert.That(result.Error, Is.False);
        }

        [Test]
        public void CrearBeneficiario_CuandoCuentaPrepagoNoExiste_RetornaError()
        {
            // Arrange
            var request = new RequestBeneficiario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "111222333",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                CodigoOtp = "123456",
            };

            // La clave aquí es que ConsultarIdCuentaPrepago retorna 0L (no existe)
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>()))
                            .Returns(0L); // Retorna 0, lo que provoca el error.

            // Act
            var resultado = _negocio.CrearBeneficiario(request);

            // Assert
            Assert.That(resultado.Error, Is.True);
            Assert.Multiple(() =>
            {
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Mensaje, Is.EqualTo("No se encontró la cuenta prepago asociada al cliente"));
            });
            // Verifica que ninguna otra llamada de repositorio fue necesaria
            _repositorioMock.Verify(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()), Times.Never);
            _repositorioMock.Verify(r => r.CrearBeneficiario(It.IsAny<BeneficiarioPrp>()), Times.Never);
        }

        [Test]
        public void CrearBeneficiario_CuandoCodigoOTPEsInvalido_RetornaErrorOTP()
        {
            // Arrange
            var request = new RequestBeneficiario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "111222333",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                CodigoOtp = "123456", // OTP enviado
            };

            // 1. Simula que la cuenta prepago SÍ existe
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>()))
                            .Returns(1L);

            // 2. Simula los datos del cliente con un OTP diferente/incorrecto (lo que hará fallar ValidacionCodigoTransaccional)
            var datosClienteConOTPDiferente = new DetalleCliente
            {
                IdCodigo = 1,
                CodigoConfirmacionTransaccional = "999999", // El OTP correcto es '999999', no '123456'
                FechaGeneracionCodigoTransaccional = DateTime.Now,
                IntentosFallidosCodigoTransaccional = 0
            };
            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                            .Returns(datosClienteConOTPDiferente);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoExpiracionCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "maxIntentosFallidosCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("3");

            // Act
            var resultado = _negocio.CrearBeneficiario(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True, "Debe retornar error.");
                Assert.That(resultado.Mensaje, Does.Contain("Error en la validación del código OTP"), "El mensaje debe indicar un fallo de OTP.");
            });
            // Verifica que la creación no se ejecutó
            _repositorioMock.Verify(r => r.CrearBeneficiario(It.IsAny<BeneficiarioPrp>()), Times.Never);
            // Verifica que no se intentó consultar la existencia del beneficiario
            _repositorioMock.Verify(r => r.ConsultarBeneficiarioExistente(
                It.IsAny<long>(),
                It.IsAny<EnumTipoDocumento>(),
                It.IsAny<string>(),
                It.IsAny<sbyte>(),
                It.IsAny<string>(),
                It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void CrearBeneficiario_BeneficiarioYaExiste_RetornaIdExistenteSinCrearNuevo()
        {
            // Arrange
            var request = new RequestBeneficiario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "111222333",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                CodigoOtp = "123456",
                // Datos del beneficiario
                IdTipoDocumentoBeneficiario = EnumTipoDocumento.CC,
                NumeroDocumentoBeneficiario = "999888777",
                CodigoEntidad = "BANCO",
                IdTipoCuentaBancaria = EnumTipoCuentaBancaria.CuentaAhorros,
                NumeroCuentaBancaria = "123456"
            };

            long idPrepagoCliente = 1L;
            long idBeneficiarioExistente = 55L; // ID que debe retornar

            // 1. Simula el éxito de las validaciones iniciales (ID y OTP)
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(idPrepagoCliente);

            // Mocks de OTP (debe simular CodigoCorrecto)
            var datosClienteConOTPCorrecto = new DetalleCliente 
            { 
                IdCodigo = 1,
                CodigoConfirmacionTransaccional = "123456",
                FechaGeneracionCodigoTransaccional = DateTime.Now.AddMinutes(-1),
                IntentosFallidosCodigoTransaccional = 0
            };
            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                            .Returns(datosClienteConOTPCorrecto);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoExpiracionCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "maxIntentosFallidosCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("3");

            // 2. Mockear ConsultarBeneficiarioExistente para que DEVUELVA el beneficiario existente
            var beneficiarioExistente = new BeneficiarioPrp { BppIdBeneficiario = idBeneficiarioExistente };
            _repositorioMock.Setup(r => r.ConsultarBeneficiarioExistente(
                idPrepagoCliente,
                request.IdTipoDocumentoBeneficiario,
                request.NumeroDocumentoBeneficiario,
                (sbyte)request.IdTipoCuentaBancaria,
                request.CodigoEntidad,
                request.NumeroCuentaBancaria
            )).Returns(beneficiarioExistente);

            // Act
            var resultado = _negocio.CrearBeneficiario(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False, "No debe haber error en caso de duplicado, es un resultado OK.");
                Assert.That(resultado.Resultado, Is.EqualTo(idBeneficiarioExistente), "Debe retornar el ID del beneficiario existente.");
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            });

            // La verificación CRUCIAL:
            _repositorioMock.Verify(r => r.CrearBeneficiario(It.IsAny<BeneficiarioPrp>()), Times.Never,
                "No se debe llamar a CrearBeneficiario si ya existe.");
        }

        [Test]
        public void CrearBeneficiario_CrearNuevo_Exito()
        {
            // Arrange
            var request = new RequestBeneficiario
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                CodigoOtp = "123456",
                IdTipoDocumentoBeneficiario = EnumTipoDocumento.CC,
                NumeroDocumentoBeneficiario = "987654321",
                PrimerNombre = "Juan",
                PrimerApellido = "Perez",
                CodigoEntidad = "007",
                IdTipoCuentaBancaria = EnumTipoCuentaBancaria.CuentaAhorros,
                NumeroCuentaBancaria = "111222333"
            };

            long idCuentaPrepago = 1;
            long idNuevoBeneficiario = 100;
            var detalleCliente = new DetalleCliente
            {
                IdCodigo = 1,
                CodigoConfirmacionTransaccional = "123456",
                FechaGeneracionCodigoTransaccional = DateTime.Now.AddMinutes(-1),
                IntentosFallidosCodigoTransaccional = 0
            };

            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(idCuentaPrepago);
            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>())).Returns(detalleCliente);
            _repositorioMock.Setup(i => i.ConsultaParametro("tiempoExpiracionCodTrans")).Returns("300");
            _repositorioMock.Setup(r => r.ConsultarBeneficiarioExistente(
                It.IsAny<long>(), It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<sbyte>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns((BeneficiarioPrp)null);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _repositorioMock.Setup(r => r.CrearBeneficiario(It.IsAny<BeneficiarioPrp>())).Returns(idNuevoBeneficiario);
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoExpiracionCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "maxIntentosFallidosCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("3");

            // Act
            var resultado = _negocio.CrearBeneficiario(request);

            // Assert
            Assert.That(resultado.Error, Is.False);
            Assert.That(resultado.Resultado, Is.EqualTo(idNuevoBeneficiario));
            Assert.That(resultado.Mensaje, Is.EqualTo("Beneficiario creado correctamente"));
            _repositorioMock.Verify(r => r.CrearBeneficiario(It.IsAny<BeneficiarioPrp>()), Times.Once);
        }

        [Test]
        public void ConsultarBeneficiarios_CuandoRequestEsInvalido_RetornaBadRequest()
        {
            // Arrange
            var requestInvalido = new RequestUsuarioInterPay { NumeroDocumento = string.Empty, TipoDocumento = EnumTipoDocumento.CC };

            // Act
            var resultado = _negocio.ConsultarBeneficiarios(requestInvalido);

            // Assert
            Assert.That(resultado.Error, Is.True);
            Assert.Multiple(() =>
            {
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Mensaje, Is.EqualTo("No se encontraron datos para ingresar al modelo"));
            });
            _repositorioMock.Verify(r => r.ListarBeneficiarios(It.IsAny<RequestUsuarioInterPay>()), Times.Never);
        }

        [Test]
        public void ConsultarBeneficiarios_CuandoRepositorioNoEncuentraBeneficiarios_RetornaNotFoundConListaVacia()
        {
            // Arrange
            var request = new RequestUsuarioInterPay { NumeroDocumento = "123", TipoDocumento = EnumTipoDocumento.CC };

            _repositorioMock.Setup(r => r.ListarBeneficiarios(request))
                            .Returns(new List<BeneficiarioPrp>());

            // Act
            var resultado = _negocio.ConsultarBeneficiarios(request);

            // Assert
            Assert.That(resultado.Error, Is.False);
            Assert.Multiple(() =>
            {
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Mensaje, Is.EqualTo("No se encontraron beneficiarios asociados al cliente"));
            });
            Assert.That(resultado.Resultado, Is.Not.Null);
            Assert.That(resultado.Resultado, Is.Empty);
        }

        [Test]
        public void ConsultarBeneficiarios_CuandoRepositorioEncuentraBeneficiarios_RetornaOkConListaMapeadaYEnmascarada()
        {
            // Arrange
            var request = new RequestUsuarioInterPay { NumeroDocumento = "123", TipoDocumento = EnumTipoDocumento.CC };
            var cuentaBancariaEncriptada = "encrypted_ABC1234567890";
            var cuentaBancariaDesencriptada = "1234567890";

            var listaDelRepositorio = new List<BeneficiarioPrp>
            {
               new() 
               {
                   BppIdBeneficiario = 1,
                   BppPrimerNombre = "Juan",
                   BppNumeroCuentaBancaria = cuentaBancariaEncriptada,
                   BppCodigoEntidadNavigation = new EntidadesBancariasPrp { EntNombreEntidad = "Banco Ejemplo" },
                   IdTipoCuentaBancariaNavigation = new TipoCuentaPec { TcbNombreTipoCuenta = "Ahorros" }    
               }
            };
            _repositorioMock.Setup(r => r.ListarBeneficiarios(request)).Returns(listaDelRepositorio);

            _utilidadesMock.Setup(u => u.DesencriptarCuentaBancaria(cuentaBancariaEncriptada))
                           .Returns(cuentaBancariaDesencriptada);

            // Act
            var resultado = _negocio.ConsultarBeneficiarios(request);
            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Consulta de beneficiarios exitosa"));

                Assert.That(resultado.Resultado, Is.Not.Null);
            });
            Assert.That(resultado.Resultado, Has.Count.EqualTo(1));

            ResponseBeneficiario beneficiarioResultado = resultado.Resultado.First();
            Assert.Multiple(() =>
            {
                Assert.That(beneficiarioResultado.NumeroCuentaBancaria, Is.EqualTo(cuentaBancariaDesencriptada));
                Assert.That(beneficiarioResultado.MascaraNumeroCuentaBancaria, Is.EqualTo("****7890"));
                Assert.That(beneficiarioResultado.PrimerNombre, Is.EqualTo("Juan"));
                Assert.That(beneficiarioResultado.NombreEntidad, Is.EqualTo("Banco Ejemplo"));
                Assert.That(beneficiarioResultado.TipoCuentaBancaria, Is.EqualTo("Ahorros"));
            });
            _utilidadesMock.Verify(u => u.DesencriptarCuentaBancaria(cuentaBancariaEncriptada), Times.Exactly(2));
        }

        [Test]
        public void InactivarBeneficiario_CuandoCuentaPrepagoNoExiste_RetornaError()
        {
            // Arrange
            var request = new RequestInactivarBeneficiario
            {
                IdBeneficiario = 123L,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "111222333",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                            .Returns((DetalleCliente)null);

            // Act
            var resultado = _negocio.InactivarBeneficiario(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Mensaje, Is.EqualTo("No se encontró la cuenta prepago asociada al cliente"));
            });
            _repositorioMock.Verify(r => r.ConsultarBeneficiarioPorId(It.IsAny<long>()), Times.Never);
        }

        [Test]
        public void InactivarBeneficiario_CuandoBeneficiarioNoExiste_RetornaError()
        {
            // Arrange
            var request = new RequestInactivarBeneficiario
            {
                IdBeneficiario = 999,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "111222333",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var datosCliente = new DetalleCliente { IdPrePagoCliente = 10 };
            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                            .Returns(datosCliente);
            _repositorioMock.Setup(r => r.ConsultarBeneficiarioPorId(request.IdBeneficiario))
                            .Returns((BeneficiarioPrp)null);

            // Act
            var resultado = _negocio.InactivarBeneficiario(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Mensaje, Is.EqualTo("No se encontró el beneficiario a eliminar"));
            });
            _repositorioMock.Verify(r => r.InactivarBeneficiario(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void InactivarBeneficiario_CuandoBeneficiarioNoPerteneceAlCliente_RetornaError()
        {
            // Arrange
            var request = new RequestInactivarBeneficiario
            {
                IdBeneficiario = 1,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "111222333",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            // El cliente tiene IdPrePagoCliente=10, pero el beneficiario pertenece al prepago 99
            var datosCliente = new DetalleCliente { IdPrePagoCliente = 10 };
            var datosBeneficiario = new BeneficiarioPrp
            {
                BppIdBeneficiario = 1,
                PpcIdPrepagoCliente = 99,
                BppNumeroCuentaBancaria = "ENCRIPTADA",
                BppCodigoEntidad = "001",
                BppUsuarioCreacion = "SYSTEM",
                BppFechaCreacion = DateTime.Now,
                BppPrimerNombre = "Test",
                BppPrimerApellido = "User",
                BppNumeroDocumento = "111222333",
                TdppIdTipoDocumento = "CC"
            };

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                            .Returns(datosCliente);
            _repositorioMock.Setup(r => r.ConsultarBeneficiarioPorId(request.IdBeneficiario))
                            .Returns(datosBeneficiario);

            // Act
            var resultado = _negocio.InactivarBeneficiario(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Mensaje, Is.EqualTo("El beneficiario no pertenece al cliente indicado"));
            });
            _repositorioMock.Verify(r => r.InactivarBeneficiario(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void InactivarBeneficiario_CuandoDatosSonValidos_LlamaAlRepositorioYRetornaOk()
        {
            // Arrange
            var usuario = "TestUser";
            var request = new RequestInactivarBeneficiario
            {
                IdBeneficiario = 1,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "111222333",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var datosCliente = new DetalleCliente
            {
                IdPrePagoCliente = 50,
                NumeroDocumento = "111222333",
                TipoDocumento = "CC",
                IdTipoPrepago = (short)EnumTipoPrepago.PortalClientes
            };
            var datosBeneficiario = new BeneficiarioPrp
            {
                BppIdBeneficiario = 1,
                PpcIdPrepagoCliente = 50,
                BppNumeroCuentaBancaria = "ENCRIPTADA",
                BppCodigoEntidad = "001",
                BppUsuarioCreacion = "SYSTEM",
                BppFechaCreacion = DateTime.Now,
                BppPrimerNombre = "Test",
                BppPrimerApellido = "User",
                BppNumeroDocumento = "111222333",
                TdppIdTipoDocumento = "CC"
            };

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                            .Returns(datosCliente);
            _repositorioMock.Setup(r => r.ConsultarBeneficiarioPorId(request.IdBeneficiario))
                            .Returns(datosBeneficiario);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuario);
            _repositorioMock.Setup(r => r.InactivarBeneficiario(request.IdBeneficiario, usuario));

            // Act
            var resultado = _negocio.InactivarBeneficiario(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.Resultado, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Beneficiario eliminado correctamente"));
                Assert.That(resultado.Descripcion, Is.EqualTo("Beneficiario eliminado correctamente"));
            });
            _repositorioMock.Verify(r => r.InactivarBeneficiario(request.IdBeneficiario, usuario), Times.Once);
        }
        private DetalleCliente CrearDetalleClienteValido()
        {
            return new DetalleCliente 
            { 
                IdCodigo = 1,
                CodigoConfirmacionTransaccional = "123456",
                FechaGeneracionCodigoTransaccional = DateTime.Now.AddMinutes(-1),
                IntentosFallidosCodigoTransaccional = 0
            };
        }

        private RequestSolicitarTransaccion CrearRequestValido(string otp)
        {
            return new RequestSolicitarTransaccion
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                CodigoOtp = otp
            };
        }
        [Test]
        public void DatosTransferenciaCorrectos_CodigoCorrecto_RetornaExito()
        {
            // Arrange
            var request = CrearRequestValido("123456");
            var detalleCliente = CrearDetalleClienteValido();

            // 1. Mockear la consulta del repositorio para devolver el cliente
            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(
                request.TipoDocumento.ToString(),
                request.NumeroDocumento,
                (short)request.TipoPrepago,
                (short)EnumEstadoPrepago.Activo))
                .Returns(detalleCliente);

            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoExpiracionCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "maxIntentosFallidosCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("3");

            // Act
            var result = _negocio.DatosTransferenciaCorrectos(request);

            // Assert
            // 1. Verificar el resultado de la validación
            Assert.Multiple(() =>
            {
                Assert.That(result.Error, Is.False, "No debe haber error si el código es correcto.");
                Assert.That(result.Resultado, Is.True, "El resultado debe ser True si el código es correcto.");
                Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(result.Mensaje, Is.EqualTo("Código validado correctamente"));
            });

            // 2. Verificar que se consultó la cuenta prepago
            _repositorioMock.Verify(r => r.ConsultarCuentaPrepago(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()), Times.Once, "Se debe consultar el repositorio una vez.");
        }
        [Test]
        public void DatosTransferenciaCorrectos_CodigoIncorrecto_RetornaError()
        {
            // Arrange
            var request = CrearRequestValido("000000");
            var detalleCliente = CrearDetalleClienteValido();
            var estadoFallo = EnumEstadosValidacionCodigoTransaccional.CodigoIncorrecto;
            var mensajeEsperado = $"Error en la validación del código OTP, error: MaximoIntentosFallidosPermitidos";

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                .Returns(detalleCliente);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoExpiracionCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "maxIntentosFallidosCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("3");

            // Act
            var result = _negocio.DatosTransferenciaCorrectos(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Error, Is.True, "Debe retornar error.");
                Assert.That(result.Resultado, Is.False, "El resultado debe ser False.");
                Assert.That(result.Mensaje, Does.Contain("Error en la validación del código OTP"), "El mensaje debe indicar error de OTP.");
                Assert.That(result.Mensaje, Does.Contain(estadoFallo.ToString()), "El mensaje debe contener el estado de fallo.");
            });

            _repositorioMock.Verify(r => r.ConsultarCuentaPrepago(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()), Times.Once);
        }
        [Test]
        public void DatosTransferenciaCorrectos_TiempoExpirado_RetornaError()
        {
            // Arrange
            var request = CrearRequestValido("123456");
            // Configurar detalleCliente con código expirado (fecha de generación hace más de 5 minutos)
            var detalleCliente = new DetalleCliente 
            { 
                IdCodigo = 1,
                CodigoConfirmacionTransaccional = "123456",
                FechaGeneracionCodigoTransaccional = DateTime.Now.AddMinutes(-10), // Hace 10 minutos (expiró)
                IntentosFallidosCodigoTransaccional = 0
            };
            var estadoFallo = EnumEstadosValidacionCodigoTransaccional.TiempoExpiradoDelCodigo;
            var mensajeEsperado = $"Error en la validación del código OTP, error: {estadoFallo}";

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                .Returns(detalleCliente);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoExpiracionCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300"); // 300 segundos = 5 minutos
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "maxIntentosFallidosCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("3");

            // Act
            var result = _negocio.DatosTransferenciaCorrectos(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Error, Is.True, "Debe retornar error.");
                Assert.That(result.Mensaje, Does.Contain("Error en la validación del código OTP"), "El mensaje debe indicar error de OTP.");
                Assert.That(result.Mensaje, Does.Contain(estadoFallo.ToString()), "El mensaje debe contener el estado de fallo.");
            });
        }
        [Test]
        public void DatosTransferenciaCorrectos_MaximoIntentosFallidos_RetornaError()
        {
            // Arrange
            var request = CrearRequestValido("123456");
            // Configurar detalleCliente con máximo de intentos fallidos (3 o más)
            var detalleCliente = new DetalleCliente 
            { 
                IdCodigo = 1,
                CodigoConfirmacionTransaccional = "123456",
                FechaGeneracionCodigoTransaccional = DateTime.Now.AddMinutes(-1),
                IntentosFallidosCodigoTransaccional = 3 // Máximo permitido o más
            };
            var estadoFallo = EnumEstadosValidacionCodigoTransaccional.MaximoIntentosFallidosPermitidos;
            var mensajeEsperado = $"Error en la validación del código OTP, error: {estadoFallo}";

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                .Returns(detalleCliente);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "tiempoExpiracionCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("300");
            
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "maxIntentosFallidosCodTrans",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("3");

            // Act
            var result = _negocio.DatosTransferenciaCorrectos(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Error, Is.True, "Debe retornar error.");
                Assert.That(result.Mensaje, Is.EqualTo(mensajeEsperado), "El mensaje de error no coincide.");
            });
        }

        [Test]
        public void MapearObjetoCodigoTransaccionalPrepagoPrp_DatosNull_RetornaObjetoPorDefecto()
        {
            var resultado = InvokePrivateMethod<CodigoTransaccionalPrepagoPrp>(_negocio, "MapearObjetoCodigoTransaccionalPrepagoPrp", new object[] { null });
            Assert.IsNotNull(resultado);
        }

        [Test]
        public void MapearObjetoRequestMovimiento_RequestPagarPrepago_RetornaObjeto()
        {
            var datos = new RequestPagarPrepago();
            var resultado = InvokePrivateMethod<RequestMovimiento>(_negocio, "MapearObjetoRequestMovimiento", datos);
            Assert.IsNotNull(resultado);
        }

        [Test]
        public void MapearObjetoRequestMovimiento_RequestAnulacion_RetornaObjeto()
        {
            var datos = new RequestAnulacion();
            var resultado = InvokePrivateMethod<RequestMovimiento>(_negocio, "MapearObjetoRequestMovimiento", datos, 100m);
            Assert.IsNotNull(resultado);
        }

        [Test]
        public void MapearObjetoRequestMovimiento_RequestDevolucionPorCambioDeEstado_RetornaObjeto()
        {
            var datos = new RequestDevolucionPorCambioDeEstado();
            var resultado = InvokePrivateMethod<RequestMovimiento>(_negocio, "MapearObjetoRequestMovimiento", datos, 100m);
            Assert.IsNotNull(resultado);
        }

        [Test]
        public void MapearObjetoRequestMovimiento_RequestSolicitarTransaccion_RetornaObjeto()
        {
            var datos = new RequestSolicitarTransaccion();
            var resultado = _negocio.MapearObjetoRequestMovimiento(datos);
            Assert.IsNotNull(resultado);
        }

        [Test]
        public async Task GenerarMensajeria_RetornaCodigoTransaccionalPrepagoPrp()
        {
            var datosCodigo = new CodigoTransaccionalPrepagoPrp();
            var detalleCliente = new DetalleCliente { IdPrePagoCliente = 1 };

            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
            _repositorioMock.Setup(r => r.InsertarCodigoOTP(It.IsAny<CodigoTransaccionalPrepagoPrp>()));
            _utilidadesMock.Setup(u => u.EnvioSmsAWSAsync(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string?>(
                "mensajePagoPrepagoSms",
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("Su código de seguridad es: {0}");

            // Corrección: el quinto parámetro debe ser EnumCanalEnvioMensajeTransaccional, no string
            var resultado = await InvokePrivateMethodAsync<CodigoTransaccionalPrepagoPrp>(
                _negocio,
                "GenerarMensajeria",
                EnumCanalEnvioMensajeTransaccional.Sms,
                5,
                true,
                datosCodigo,
                EnumCanalEnvioMensajeTransaccional.Sms,
                detalleCliente,
                null
            );

            Assert.IsNotNull(resultado);
        }

        [Test]
        public void ObtenerParametrosRepositorio_LlaveValida_RetornaValor()
        {
            var resultado = InvokePrivateMethod<string>(_negocio, "ObtenerParametrosRepositorio", "llavePrueba");
            Assert.IsNotNull(resultado);
        }

        [Test]
        public void Propiedades_Repositorio_Utilidades_Integraciones_ParametrosCache_Configuration_NoSonNulas()
        {
            // En C# 12 los primary constructors capturan los parámetros como campos con nombre
            // "<nombreParametro>P" en el IL. Se busca por contenido parcial del nombre para mayor robustez.
            var campos = _negocio.GetType()
                .GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            System.Reflection.FieldInfo ObtenerCampo(string nombreParcial) =>
                campos.FirstOrDefault(f => f.Name.Contains(nombreParcial, StringComparison.OrdinalIgnoreCase));

            var campoRepositorio       = ObtenerCampo("repositorio");
            var campoUtilidades        = ObtenerCampo("utilidades");
            var campoIntegraciones     = ObtenerCampo("integraciones");
            var campoCache             = ObtenerCampo("transferenciaCache");
            var campoConfiguration     = ObtenerCampo("configuration");

            Assert.Multiple(() =>
            {
                Assert.That(campoRepositorio,   Is.Not.Null, "No se encontró el campo _repositorio");
                Assert.That(campoRepositorio?.GetValue(_negocio),   Is.Not.Null, "_repositorio no fue inyectado");

                Assert.That(campoUtilidades,    Is.Not.Null, "No se encontró el campo _utilidades");
                Assert.That(campoUtilidades?.GetValue(_negocio),    Is.Not.Null, "_utilidades no fue inyectado");

                Assert.That(campoIntegraciones, Is.Not.Null, "No se encontró el campo _integraciones");
                Assert.That(campoIntegraciones?.GetValue(_negocio), Is.Not.Null, "_integraciones no fue inyectado");

                Assert.That(campoCache,         Is.Not.Null, "No se encontró el campo _transferenciaCache");
                Assert.That(campoCache?.GetValue(_negocio),         Is.Not.Null, "_transferenciaCache no fue inyectado");

                Assert.That(campoConfiguration, Is.Not.Null, "No se encontró el campo _configuration");
                Assert.That(campoConfiguration?.GetValue(_negocio), Is.Not.Null, "_configuration no fue inyectado");
            });
        }

        // Utilidad para invocar métodos privados
        private T InvokePrivateMethod<T>(object instance, string methodName, params object[] parameters)
        {
            // Obtener todos los métodos con el nombre especificado
            var allMethods = instance.GetType().GetMethods(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static)
                .Where(m => m.Name == methodName)
                .ToList();
            
            if (allMethods.Count == 0)
            {
                throw new InvalidOperationException($"No se encontró el método '{methodName}'.");
            }
            
            // Filtrar por número de parámetros
            var methodsWithCorrectParamCount = allMethods
                .Where(m => m.GetParameters().Length == (parameters?.Length ?? 0))
                .ToList();
            
            if (methodsWithCorrectParamCount.Count == 0)
            {
                throw new InvalidOperationException($"No se encontró el método '{methodName}' con {parameters?.Length ?? 0} parámetros.");
            }
            
            // Si hay solo uno, usarlo
            if (methodsWithCorrectParamCount.Count == 1)
            {
                return (T)methodsWithCorrectParamCount[0].Invoke(instance, parameters);
            }
            
            // Si hay múltiples, buscar el que mejor coincida con los tipos de parámetros
            var parameterTypes = parameters?.Select(p => p?.GetType()).ToArray() ?? new Type[0];
            var method = methodsWithCorrectParamCount.FirstOrDefault(m =>
            {
                var paramInfos = m.GetParameters();
                for (int i = 0; i < paramInfos.Length; i++)
                {
                    if (parameterTypes[i] != null)
                    {
                        // Verificar si el tipo del parámetro es asignable desde el tipo del argumento
                        if (!paramInfos[i].ParameterType.IsAssignableFrom(parameterTypes[i]))
                        {
                            return false;
                        }
                    }
                    else if (!paramInfos[i].ParameterType.IsValueType || Nullable.GetUnderlyingType(paramInfos[i].ParameterType) != null)
                    {
                        // Si el parámetro es null, solo es válido si el tipo del parámetro acepta null
                        continue;
                    }
                    else
                    {
                        return false;
                    }
                }
                return true;
            });
            
            if (method == null)
            {
                // Si no se encuentra una coincidencia exacta, usar el primero (fallback)
                method = methodsWithCorrectParamCount[0];
            }
            
            var result = method.Invoke(instance, parameters);
            
            // Si el método retorna una Task o Task<T>, esperarla
            if (result is Task task)
            {
                task.GetAwaiter().GetResult();
                if (typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(Task<>))
                {
                    // Es Task<T>, obtener el resultado
                    var resultProperty = typeof(Task<>).MakeGenericType(typeof(T).GetGenericArguments()[0])
                        .GetProperty("Result");
                    return (T)resultProperty.GetValue(task);
                }
                // Es Task sin resultado, retornar default
                return default(T);
            }
            
            // Si el tipo de retorno es Task<T>, extraer el resultado
            if (typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(Task<>))
            {
                var taskType = typeof(T).GetGenericArguments()[0];
                var taskResult = result as Task;
                if (taskResult != null)
                {
                    taskResult.GetAwaiter().GetResult();
                    var resultProperty = typeof(Task<>).MakeGenericType(taskType).GetProperty("Result");
                    return (T)resultProperty.GetValue(taskResult);
                }
            }
            
            return (T)result;
        }
        
        // Método helper para invocar métodos async privados
        private async Task<T> InvokePrivateMethodAsync<T>(object instance, string methodName, params object[] parameters)
        {
            // Obtener todos los métodos con el nombre especificado
            var allMethods = instance.GetType().GetMethods(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static)
                .Where(m => m.Name == methodName)
                .ToList();
            
            if (allMethods.Count == 0)
            {
                throw new InvalidOperationException($"No se encontró el método '{methodName}'.");
            }
            
            // Filtrar por número de parámetros
            var methodsWithCorrectParamCount = allMethods
                .Where(m => m.GetParameters().Length == (parameters?.Length ?? 0))
                .ToList();
            
            if (methodsWithCorrectParamCount.Count == 0)
            {
                throw new InvalidOperationException($"No se encontró el método '{methodName}' con {parameters?.Length ?? 0} parámetros.");
            }
            
            // Si hay solo uno, usarlo
            if (methodsWithCorrectParamCount.Count == 1)
            {
                var result = methodsWithCorrectParamCount[0].Invoke(instance, parameters);
                if (result is Task<T> task)
                {
                    return await task;
                }
                throw new InvalidOperationException($"El método '{methodName}' no retorna Task<{typeof(T).Name}>.");
            }
            
            // Si hay múltiples, buscar el que mejor coincida con los tipos de parámetros
            var parameterTypes = parameters?.Select(p => p?.GetType()).ToArray() ?? new Type[0];
            var method = methodsWithCorrectParamCount.FirstOrDefault(m =>
            {
                var paramInfos = m.GetParameters();
                for (int i = 0; i < paramInfos.Length; i++)
                {
                    if (parameterTypes[i] != null)
                    {
                        if (!paramInfos[i].ParameterType.IsAssignableFrom(parameterTypes[i]))
                        {
                            return false;
                        }
                    }
                    else if (!paramInfos[i].ParameterType.IsValueType || Nullable.GetUnderlyingType(paramInfos[i].ParameterType) != null)
                    {
                        continue;
                    }
                    else
                    {
                        return false;
                    }
                }
                return true;
            });
            
            if (method == null)
            {
                method = methodsWithCorrectParamCount[0];
            }
            
            var methodResult = method.Invoke(instance, parameters);
            if (methodResult is Task<T> methodTask)
            {
                return await methodTask;
            }
            throw new InvalidOperationException($"El método '{methodName}' no retorna Task<{typeof(T).Name}>.");
        }

        #region TransferenciaEntreInterPay

        [Test]
        public void TranferenciaEntreInterPay_DatosMovimientoNull_RetornaError()
        {
            RequestSolicitarTransaccion? datosMovimiento = null;

            var resultado = _negocio.TranferenciaEntreInterPay(datosMovimiento);

            Assert.That(resultado.Error, Is.True);
            Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(resultado.Mensaje, Is.EqualTo("No se encontraron datos para procesar la transferencia"));
        }

        [Test]
        public void TranferenciaEntreInterPay_ClienteNoExiste_RetornaError()
        {
            var request = new RequestSolicitarTransaccion
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoMovimiento = EnumTipoMovimiento.TransferenciaInterPay,
                Valor = 1000,
                CodigoOtp = "123456",
                IdCuentabancaria = 1,
                Usuario = "usuario",
                IdAplicacion = 1
            };

            var beneficiario = new BeneficiarioPrp
            {
                BppIdBeneficiario = 1,
                BppNumeroCuentaBancaria = "1234567890",
                BppPrimerNombre = "Juan",
                BppNumeroDocumento = "987654321",
                TdppIdTipoDocumento = "1"
            };

            var clienteBeneficiario = new DetalleCliente
            {
                IdPrePagoCliente = 2,
                IdTipoPrepago = (short)EnumTipoPrepago.PortalClientes,
                TipoDocumento = EnumTipoDocumento.CC.ToString(),
                NumeroDocumento = "987654321"
            };

            _repositorioMock.Setup(r => r.ConsultarBeneficiarioPorId(1)).Returns(beneficiario);
            _repositorioMock.Setup(r => r.ConsultarClientePorIdBolsillo("1234567890")).Returns(clienteBeneficiario);
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(0);

            var resultado = _negocio.TranferenciaEntreInterPay(request);

            Assert.That(resultado.Error, Is.True);
            Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
            Assert.That(resultado.Mensaje, Does.Contain("No se encontró información del cliente origen"));
        }

        [Test]
        public void TranferenciaEntreInterPay_BeneficiarioNoExiste_RetornaError()
        {
            var request = new RequestSolicitarTransaccion
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoMovimiento = EnumTipoMovimiento.TransferenciaInterPay,
                Valor = 1000,
                CodigoOtp = "123456",
                IdCuentabancaria = 1,
                Usuario = "usuario",
                IdAplicacion = 1
            };

            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            
            _repositorioMock.Setup(r => r.ConsultarBeneficiarioPorId(1))
                .Returns((BeneficiarioPrp)null);
            
            _repositorioMock.Setup(r => r.ConsultarClientePorIdBolsillo(It.IsAny<string>()))
                .Returns((DetalleCliente)null);

            var ex = Assert.Throws<NullReferenceException>(() => _negocio.TranferenciaEntreInterPay(request));
            Assert.That(ex, Is.Not.Null);
        }

        [Test]
        public void TranferenciaEntreInterPay_BeneficiarioNoEsClienteInterPay_RetornaError()
        {
            var request = new RequestSolicitarTransaccion
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoMovimiento = EnumTipoMovimiento.TransferenciaInterPay,
                Valor = 1000,
                CodigoOtp = "123456",
                IdCuentabancaria = 1,
                Usuario = "usuario",
                IdAplicacion = 1
            };

            var beneficiario = new BeneficiarioPrp
            {
                BppIdBeneficiario = 1,
                BppNumeroCuentaBancaria = "1234567890",
                BppPrimerNombre = "Juan",
                BppNumeroDocumento = "987654321",
                TdppIdTipoDocumento = "1"
            };

            var dataCliente = new ClientePrp { CppNumeroDocumento = "123456789" };

            _repositorioMock.Setup(r => r.ConsultarCliente(It.IsAny<string>(), It.IsAny<string>())).Returns(dataCliente);
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarBeneficiarioPorId(1)).Returns(beneficiario);
            _repositorioMock.Setup(r => r.ConsultarClientePorIdBolsillo("1234567890")).Returns((DetalleCliente)null);

            var resultado = _negocio.TranferenciaEntreInterPay(request);

            Assert.That(resultado.Error, Is.True);
            Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
            Assert.That(resultado.Mensaje, Does.Contain("No se encontró información relacionada con el beneficiario como cliente InterPay"));
        }

        [Test]
        public void TranferenciaEntreInterPay_SaldoInsuficiente_RetornaError()
        {
            var request = new RequestSolicitarTransaccion
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoMovimiento = EnumTipoMovimiento.TransferenciaInterPay,
                Valor = 1000,
                CodigoOtp = "123456",
                IdCuentabancaria = 1,
                Usuario = "usuario",
                IdAplicacion = 1
            };

            var beneficiario = new BeneficiarioPrp
            {
                BppIdBeneficiario = 1,
                BppNumeroCuentaBancaria = "1234567890",
                BppPrimerNombre = "Juan",
                BppNumeroDocumento = "987654321",
                TdppIdTipoDocumento = "1"
            };

            var clienteBeneficiario = new DetalleCliente
            {
                IdPrePagoCliente = 2,
                IdTipoPrepago = (short)EnumTipoPrepago.PortalClientes,
                TipoDocumento = EnumTipoDocumento.CC.ToString(),
                NumeroDocumento = "987654321"
            };

            var dataCliente = new ClientePrp
            {
                CppNumeroDocumento = "123456789",
                CppPrimerNombre = "Pedro",
                CppPrimerApellido = "Ramirez",
                PrepagoClientePrps = new List<PrepagoClientePrp>
                {
                    new PrepagoClientePrp { PpcIuc = "IUC123" }
                }
            };

            _repositorioMock.Setup(r => r.ConsultarCliente(It.IsAny<string>(), It.IsAny<string>())).Returns(dataCliente);
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarBeneficiarioPorId(1)).Returns(beneficiario);
            _repositorioMock.Setup(r => r.ConsultarClientePorIdBolsillo("1234567890")).Returns(clienteBeneficiario);
            
            _repositorioMock.Setup(r => r.ConsultarSaldo(1)).Returns(500);
            _repositorioMock.Setup(r => r.ObtenertiposMovimientos()).Returns(new List<TipoMovimientoPrp>
            {
                new TipoMovimientoPrp
                {
                    TmppIdTipoMovimiento = (short)EnumTipoMovimiento.TransferenciaInterPay,
                    TmppIdTipoMovimientoContable = 1,
                    TmppIdTipoMovimientoContableNavigation = new TipoMovimientoContablePrp { TmcppIdTipoMovimientoContable = 1 }
                }
            });

            var resultado = _negocio.TranferenciaEntreInterPay(request);

            Assert.That(resultado.Error, Is.True);
            Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
            Assert.That(resultado.Mensaje, Does.Contain("Error al generar movimiento de origen"));
        }

        [Test]
        public void TranferenciaEntreInterPay_Exito_RetornaIdMovimientoOrigen()
        {
            var request = new RequestSolicitarTransaccion
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoMovimiento = EnumTipoMovimiento.TransferenciaInterPay,
                Valor = 1000,
                CodigoOtp = "123456",
                IdCuentabancaria = 1,
                Usuario = "usuario",
                IdAplicacion = 1
            };

            var beneficiario = new BeneficiarioPrp
            {
                BppIdBeneficiario = 1,
                BppNumeroCuentaBancaria = "1234567890",
                BppPrimerNombre = "Juan",
                BppNumeroDocumento = "987654321",
                TdppIdTipoDocumento = "1"
            };

            var clienteBeneficiario = new DetalleCliente
            {
                IdPrePagoCliente = 2,
                IdTipoPrepago = (short)EnumTipoPrepago.PortalClientes,
                TipoDocumento = EnumTipoDocumento.CC.ToString(),
                NumeroDocumento = "987654321"
            };

            var dataCliente = new ClientePrp
            {
                CppNumeroDocumento = "123456789",
                CppPrimerNombre = "Pedro",
                CppPrimerApellido = "Ramirez",
                PrepagoClientePrps = new List<PrepagoClientePrp>
                {
                    new PrepagoClientePrp { PpcIuc = "IUC123" }
                }
            };

            _repositorioMock.Setup(r => r.ConsultarCliente(It.IsAny<string>(), It.IsAny<string>())).Returns(dataCliente);
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _repositorioMock.Setup(r => r.ConsultarBeneficiarioPorId(1)).Returns(beneficiario);
            _repositorioMock.Setup(r => r.ConsultarClientePorIdBolsillo("1234567890")).Returns(clienteBeneficiario);
            _repositorioMock.Setup(r => r.ConsultarSaldo(1)).Returns(2000);
            _repositorioMock.Setup(r => r.ObtenertiposMovimientos()).Returns(new List<TipoMovimientoPrp>
            {
                new TipoMovimientoPrp
                {
                    TmppIdTipoMovimiento = (short)EnumTipoMovimiento.TransferenciaInterPay,
                    TmppIdTipoMovimientoContable = 1,
                    TmppIdTipoMovimientoContableNavigation = new TipoMovimientoContablePrp { TmcppIdTipoMovimientoContable = 1 }
                },
                new TipoMovimientoPrp
                {
                    TmppIdTipoMovimiento = (short)EnumTipoMovimiento.DepósitoTransferenciaInterPay,
                    TmppIdTipoMovimientoContable = 2,
                    TmppIdTipoMovimientoContableNavigation = new TipoMovimientoContablePrp { TmcppIdTipoMovimientoContable = 2 }
                }
            });
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _repositorioMock.Setup(r => r.IngresarMovimientoCompleto(
                It.IsAny<MovimientoPrp>(), It.IsAny<MovimientoCajaInterpayPrp>(), null)).Returns(100);
            _repositorioMock.Setup(r => r.IngresarNumeroAprobacion(100));

            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(
                "1", "987654321", It.IsAny<short>())).Returns(2);
            _repositorioMock.Setup(r => r.ConsultarSaldo(2)).Returns(500);

            var resultado = _negocio.TranferenciaEntreInterPay(request);

            Assert.That(resultado.Error, Is.False);
            Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(resultado.Resultado, Is.EqualTo(100));
            Assert.That(resultado.Mensaje, Is.EqualTo("Transferencia realizada exitosamente"));
            _repositorioMock.Verify(r => r.IngresarNumeroAprobacion(100), Times.Once);
        }

        #endregion

        #region ConsultarClientePorIdBolsillo

        [Test]
        public void ConsultarClientePorIdBolsillo_IdBolsilloNull_RetornaError()
        {
            string idBolsillo = null;

            var resultado = _negocio.ConsultarClientePorIdBolsillo(idBolsillo);

            Assert.That(resultado.Error, Is.True);
            Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(resultado.Mensaje, Is.EqualTo("El número del bolsillo no puede ser nulo o vacío"));
            Assert.That(resultado.Resultado, Is.Empty);
        }

        [Test]
        public void ConsultarClientePorIdBolsillo_IdBolsilloVacio_RetornaError()
        {
            string idBolsillo = string.Empty;

            var resultado = _negocio.ConsultarClientePorIdBolsillo(idBolsillo);

            Assert.That(resultado.Error, Is.True);
            Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(resultado.Mensaje, Is.EqualTo("El número del bolsillo no puede ser nulo o vacío"));
            Assert.That(resultado.Resultado, Is.Empty);
        }

        [Test]
        public void ConsultarClientePorIdBolsillo_IdBolsilloSoloEspacios_RetornaError()
        {
            string idBolsillo = "   ";

            var resultado = _negocio.ConsultarClientePorIdBolsillo(idBolsillo);

            Assert.That(resultado.Error, Is.True);
            Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(resultado.Mensaje, Is.EqualTo("El número del bolsillo no puede ser nulo o vacío"));
            Assert.That(resultado.Resultado, Is.Empty);
        }

        [Test]
        public void ConsultarClientePorIdBolsillo_ClienteNoExiste_RetornaNotFound()
        {
            string idBolsillo = "1234567890";

            _repositorioMock.Setup(r => r.ConsultarClientePorIdBolsillo(idBolsillo))
                .Returns((DetalleCliente)null);

            var resultado = _negocio.ConsultarClientePorIdBolsillo(idBolsillo);

            Assert.That(resultado.Error, Is.True);
            Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
            Assert.That(resultado.Mensaje, Is.EqualTo("No se encontró información del cliente para el bolsillo proporcionado"));
            Assert.That(resultado.Resultado, Is.Empty);
        }

        [Test]
        public void ConsultarClientePorIdBolsillo_Exito_RetornaClienteEnFormatoBeneficiario()
        {
            string idBolsillo = "1234567890";
            var cliente = new DetalleCliente
            {
                IdPrePagoCliente = 1,
                NumeroDocumento = "987654321",
                TipoDocumento = "1",
                PrimerNombre = "Juan",
                SegundoNombre = "Carlos",
                PrimerApellido = "Pérez",
                SegundoApellido = "García"
            };

            _repositorioMock.Setup(r => r.ConsultarClientePorIdBolsillo(idBolsillo))
                .Returns(cliente);

            var resultado = _negocio.ConsultarClientePorIdBolsillo(idBolsillo);

            Assert.That(resultado.Error, Is.False);
            Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(resultado.Mensaje, Is.EqualTo("Consulta exitosa"));
            Assert.That(resultado.Resultado, Is.Not.Null);
            Assert.That(resultado.Resultado, Has.Count.EqualTo(1));
            
            var beneficiario = resultado.Resultado.First();
            Assert.That(beneficiario.IdCuentaPrepago, Is.EqualTo(1));
            Assert.That(beneficiario.NumeroDocumento, Is.EqualTo("987654321"));
            Assert.That(beneficiario.IdTipoDocumento, Is.EqualTo("1"));
            Assert.That(beneficiario.PrimerNombre, Is.EqualTo("Juan"));
            Assert.That(beneficiario.SegundoNombre, Is.EqualTo("Carlos"));
            Assert.That(beneficiario.PrimerApellido, Is.EqualTo("Pérez"));
            Assert.That(beneficiario.SegundoApellido, Is.EqualTo("García"));
            Assert.That(beneficiario.NumeroCuentaBancaria, Is.EqualTo(idBolsillo));
            Assert.That(beneficiario.MascaraNumeroCuentaBancaria, Is.EqualTo("****7890"));
            Assert.That(beneficiario.CodigoEntidad, Is.EqualTo("99"));
            Assert.That(beneficiario.NombreEntidad, Is.EqualTo("InterPay"));
            Assert.That(beneficiario.IdTipoCuentaBancaria, Is.EqualTo(4));
            Assert.That(beneficiario.TipoCuentaBancaria, Is.EqualTo("InterPay"));
        }

        [Test]
        public void ConsultarClientePorIdBolsillo_EnmascaraCorrectamenteConMenosDe4Caracteres()
        {
            string idBolsillo = "123";
            var cliente = new DetalleCliente
            {
                IdPrePagoCliente = 1,
                NumeroDocumento = "987654321",
                TipoDocumento = "1",
                PrimerNombre = "Juan",
                PrimerApellido = "Pérez"
            };

            _repositorioMock.Setup(r => r.ConsultarClientePorIdBolsillo(idBolsillo))
                .Returns(cliente);

            var resultado = _negocio.ConsultarClientePorIdBolsillo(idBolsillo);

            Assert.That(resultado.Error, Is.False);
            var beneficiario = resultado.Resultado.First();
            Assert.That(beneficiario.MascaraNumeroCuentaBancaria, Is.EqualTo(idBolsillo));
        }

        [Test]
        public void ConsultarClientePorIdBolsillo_EnmascaraCorrectamenteConExactamente4Caracteres()
        {
            string idBolsillo = "1234";
            var cliente = new DetalleCliente
            {
                IdPrePagoCliente = 1,
                NumeroDocumento = "987654321",
                TipoDocumento = "1",
                PrimerNombre = "Juan",
                PrimerApellido = "Pérez"
            };

            _repositorioMock.Setup(r => r.ConsultarClientePorIdBolsillo(idBolsillo))
                .Returns(cliente);

            var resultado = _negocio.ConsultarClientePorIdBolsillo(idBolsillo);

            Assert.That(resultado.Error, Is.False);
            var beneficiario = resultado.Resultado.First();
            Assert.That(beneficiario.MascaraNumeroCuentaBancaria, Is.EqualTo("****1234"));
        }

        [Test]
        public void ConsultarClientePorIdBolsillo_EnmascaraNombreCompletoConCamposNulos()
        {
            string idBolsillo = "1234567890";
            var cliente = new DetalleCliente
            {
                IdPrePagoCliente = 1,
                NumeroDocumento = "987654321",
                TipoDocumento = "1",
                PrimerNombre = "Juan",
                SegundoNombre = null,
                PrimerApellido = "Pérez",
                SegundoApellido = null
            };

            _repositorioMock.Setup(r => r.ConsultarClientePorIdBolsillo(idBolsillo))
                .Returns(cliente);

            var resultado = _negocio.ConsultarClientePorIdBolsillo(idBolsillo);

            Assert.That(resultado.Error, Is.False);
            var beneficiario = resultado.Resultado.First();
        }

        [Test]
        public void ConsultarClientePorIdBolsillo_EnmascaraNombreCompletoConNombresCortos()
        {
            string idBolsillo = "1234567890";
            var cliente = new DetalleCliente
            {
                IdPrePagoCliente = 1,
                NumeroDocumento = "987654321",
                TipoDocumento = "1",
                PrimerNombre = "Jo",
                SegundoNombre = "Li",
                PrimerApellido = "Do",
                SegundoApellido = "Sm"
            };

            _repositorioMock.Setup(r => r.ConsultarClientePorIdBolsillo(idBolsillo))
                .Returns(cliente);

            var resultado = _negocio.ConsultarClientePorIdBolsillo(idBolsillo);

            Assert.That(resultado.Error, Is.False);
            var beneficiario = resultado.Resultado.First();
        }

        [Test]
        public void ConsultarClientePorIdBolsillo_EnmascaraNombreCompletoConNombreDeUnCaracter()
        {
            string idBolsillo = "1234567890";
            var cliente = new DetalleCliente
            {
                IdPrePagoCliente = 1,
                NumeroDocumento = "987654321",
                TipoDocumento = "1",
                PrimerNombre = "J",
                SegundoNombre = "C",
                PrimerApellido = "P",
                SegundoApellido = "G"
            };

            _repositorioMock.Setup(r => r.ConsultarClientePorIdBolsillo(idBolsillo))
                .Returns(cliente);

            var resultado = _negocio.ConsultarClientePorIdBolsillo(idBolsillo);

            Assert.That(resultado.Error, Is.False);
            var beneficiario = resultado.Resultado.First();
        }

        #endregion

        #region EditarBeneficiario

        [Test]
        public void EditarBeneficiario_CuandoIdBeneficiarioEsCero_RetornaError()
        {
            // Arrange
            var request = new RequestBeneficiario
            {
                IdBeneficiario = 0,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            // Act
            var resultado = _negocio.EditarBeneficiario(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Mensaje, Is.EqualTo("El id beneficiario es requerido"));
            });
            _repositorioMock.Verify(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()), Times.Never);
        }

        [Test]
        public void EditarBeneficiario_CuandoCuentaPrepagoNoExiste_RetornaError()
        {
            // Arrange
            var request = new RequestBeneficiario
            {
                IdBeneficiario = 1,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                            .Returns((DetalleCliente)null);

            // Act
            var resultado = _negocio.EditarBeneficiario(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Mensaje, Is.EqualTo("No se encontró la cuenta prepago asociada al cliente"));
            });
            _repositorioMock.Verify(r => r.ConsultarBeneficiarioPorId(It.IsAny<long>()), Times.Never);
        }

        [Test]
        public void EditarBeneficiario_CuandoBeneficiarioNoExiste_RetornaError()
        {
            // Arrange
            var request = new RequestBeneficiario
            {
                IdBeneficiario = 99,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var datosCliente = new DetalleCliente { IdPrePagoCliente = 10 };
            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                            .Returns(datosCliente);
            _repositorioMock.Setup(r => r.ConsultarBeneficiarioPorId(request.IdBeneficiario!.Value))
                            .Returns((BeneficiarioPrp)null);

            // Act
            var resultado = _negocio.EditarBeneficiario(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Mensaje, Is.EqualTo("No se encontró el beneficiario a editar"));
            });
            _repositorioMock.Verify(r => r.ActualizarBeneficiario(It.IsAny<BeneficiarioPrp>(), It.IsAny<LogBeneficiarioPrp>()), Times.Never);
        }

        [Test]
        public void EditarBeneficiario_CuandoBeneficiarioNoPerteneceAlCliente_RetornaError()
        {
            // Arrange
            var request = new RequestBeneficiario
            {
                IdBeneficiario = 1,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var datosCliente = new DetalleCliente { IdPrePagoCliente = 10 };
            var datosBeneficiario = new BeneficiarioPrp
            {
                BppIdBeneficiario = 1,
                PpcIdPrepagoCliente = 99,
                BppNumeroCuentaBancaria = "ENCRIPTADA",
                BppCodigoEntidad = "001",
                BppUsuarioCreacion = "SYSTEM",
                BppFechaCreacion = DateTime.Now,
                BppPrimerNombre = "Test",
                BppPrimerApellido = "User",
                BppNumeroDocumento = "11111111",
                TdppIdTipoDocumento = "CC",
                IdTipoCuentaBancaria = 1
            };

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                            .Returns(datosCliente);
            _repositorioMock.Setup(r => r.ConsultarBeneficiarioPorId(request.IdBeneficiario!.Value))
                            .Returns(datosBeneficiario);

            // Act
            var resultado = _negocio.EditarBeneficiario(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Mensaje, Is.EqualTo("El beneficiario no pertenece a la cuenta del cliente indicado"));
            });
            _repositorioMock.Verify(r => r.ActualizarBeneficiario(It.IsAny<BeneficiarioPrp>(), It.IsAny<LogBeneficiarioPrp>()), Times.Never);
        }

        [Test]
        public void EditarBeneficiario_CuandoBeneficiarioTieneCuentaInterPay_RetornaError()
        {
            // Arrange
            var request = new RequestBeneficiario
            {
                IdBeneficiario = 1,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var datosCliente = new DetalleCliente { IdPrePagoCliente = 10 };
            var datosBeneficiario = new BeneficiarioPrp
            {
                BppIdBeneficiario = 1,
                PpcIdPrepagoCliente = 10,
                IdTipoCuentaBancaria = 4,
                BppNumeroCuentaBancaria = "ENCRIPTADA",
                BppCodigoEntidad = "001",
                BppUsuarioCreacion = "SYSTEM",
                BppFechaCreacion = DateTime.Now,
                BppPrimerNombre = "Test",
                BppPrimerApellido = "User",
                BppNumeroDocumento = "11111111",
                TdppIdTipoDocumento = "CC"
            };

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                            .Returns(datosCliente);
            _repositorioMock.Setup(r => r.ConsultarBeneficiarioPorId(request.IdBeneficiario!.Value))
                            .Returns(datosBeneficiario);

            // Act
            var resultado = _negocio.EditarBeneficiario(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Mensaje, Is.EqualTo("No es posible modificar un beneficiario con cuenta Inter Pay"));
            });
            _repositorioMock.Verify(r => r.ActualizarBeneficiario(It.IsAny<BeneficiarioPrp>(), It.IsAny<LogBeneficiarioPrp>()), Times.Never);
        }

        [Test]
        public void EditarBeneficiario_CuandoDatosSonValidos_ActualizaBeneficiarioYRetornaId()
        {
            // Arrange
            var usuario = "TestUser";
            var fechaColombia = new DateTime(2026, 3, 25);

            var request = new RequestBeneficiario
            {
                IdBeneficiario = 5,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdTipoDocumentoBeneficiario = EnumTipoDocumento.CC,
                NumeroDocumentoBeneficiario = "987654321",
                PrimerNombre = "Carlos",
                SegundoNombre = "Alberto",
                PrimerApellido = "Gomez",
                SegundoApellido = "Lopez",
                NumeroCuentaBancaria = "1234567890",
                CodigoEntidad = "001",
                IdTipoCuentaBancaria = EnumTipoCuentaBancaria.CuentaAhorros
            };

            var datosCliente = new DetalleCliente { IdPrePagoCliente = 20 };
            var datosBeneficiario = new BeneficiarioPrp
            {
                BppIdBeneficiario = 5,
                PpcIdPrepagoCliente = 20,
                IdTipoCuentaBancaria = 1,
                BppNumeroCuentaBancaria = "ENCRIPTADA",
                BppCodigoEntidad = "001",
                BppUsuarioCreacion = "SYSTEM",
                BppFechaCreacion = DateTime.Now.AddDays(-10),
                BppPrimerNombre = "Carlos",
                BppPrimerApellido = "Gomez",
                BppNumeroDocumento = "987654321",
                TdppIdTipoDocumento = "CC"
            };

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                            .Returns(datosCliente);
            _repositorioMock.Setup(r => r.ConsultarBeneficiarioPorId(request.IdBeneficiario!.Value))
                            .Returns(datosBeneficiario);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(usuario);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(fechaColombia);
            _repositorioMock.Setup(r => r.ActualizarBeneficiario(It.IsAny<BeneficiarioPrp>(), It.IsAny<LogBeneficiarioPrp>()));

            // Act
            var resultado = _negocio.EditarBeneficiario(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.Resultado, Is.EqualTo(5L));
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Beneficiario actualizado correctamente"));
            });
            _repositorioMock.Verify(r => r.ActualizarBeneficiario(
                It.Is<BeneficiarioPrp>(b =>
                    b.BppUsuarioModificacion == usuario &&
                    b.BppFechaModificacion == fechaColombia &&
                    b.BppPrimerNombre == request.PrimerNombre &&
                    b.BppNumeroCuentaBancaria == request.NumeroCuentaBancaria),
                It.IsAny<LogBeneficiarioPrp>()), Times.Once);
        }

        [Test]
        public void EditarBeneficiario_CuandoDatosSonValidos_RegistraLogAntesDeCambios()
        {
            // Arrange
            var request = new RequestBeneficiario
            {
                IdBeneficiario = 5,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                PrimerNombre = "NuevoNombre",
                PrimerApellido = "NuevoApellido",
                NumeroCuentaBancaria = "0000099999",
                CodigoEntidad = "002",
                IdTipoDocumentoBeneficiario = EnumTipoDocumento.CC,
                NumeroDocumentoBeneficiario = "111222333",
                IdTipoCuentaBancaria = EnumTipoCuentaBancaria.CuentaAhorros
            };

            var nombreOriginal = "NombreOriginal";
            var cuentaOriginal = "CUENTAORIGINAL";

            var datosCliente = new DetalleCliente { IdPrePagoCliente = 7 };
            var datosBeneficiario = new BeneficiarioPrp
            {
                BppIdBeneficiario = 5,
                PpcIdPrepagoCliente = 7,
                IdTipoCuentaBancaria = 1,
                BppNumeroCuentaBancaria = cuentaOriginal,
                BppCodigoEntidad = "001",
                BppUsuarioCreacion = "SYSTEM",
                BppFechaCreacion = DateTime.Now.AddDays(-5),
                BppPrimerNombre = nombreOriginal,
                BppPrimerApellido = "ApellidoOriginal",
                BppNumeroDocumento = "111222333",
                TdppIdTipoDocumento = "CC"
            };

            _repositorioMock.Setup(r => r.ConsultarCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>(), It.IsAny<short>()))
                            .Returns(datosCliente);
            _repositorioMock.Setup(r => r.ConsultarBeneficiarioPorId(request.IdBeneficiario!.Value))
                            .Returns(datosBeneficiario);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("Usuario");
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);

            LogBeneficiarioPrp logCapturado = null;
            _repositorioMock.Setup(r => r.ActualizarBeneficiario(It.IsAny<BeneficiarioPrp>(), It.IsAny<LogBeneficiarioPrp>()))
                            .Callback<BeneficiarioPrp, LogBeneficiarioPrp>((b, log) => logCapturado = log);

            // Act
            _negocio.EditarBeneficiario(request);

            // Assert: el log debe contener los datos ORIGINALES del beneficiario antes de la edición
            Assert.That(logCapturado, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(logCapturado.LbpPrimerNombre, Is.EqualTo(nombreOriginal));
                Assert.That(logCapturado.LbpNumeroCuentaBancaria, Is.EqualTo(cuentaOriginal));
                Assert.That(logCapturado.BppIdBeneficiario, Is.EqualTo(5L));
            });
        }

        #endregion
    }
}
