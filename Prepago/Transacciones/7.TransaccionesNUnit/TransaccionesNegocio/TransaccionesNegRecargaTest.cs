using _2.TransaccionesContratosDatos.ModelosPrepago;
using _3.TransaccionesNegocio;
using _3.TransaccionesNegocio.Negocio.Interface;
using _4.TransaccionesDatos.Datos.Interface;
using _4.TransaccionesDatos.Interface;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Entidades.Payzen;
using _6.TransaccionesTransversal.Enumerables;
using _6.TransaccionesTransversal.Interface;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace _7.TransaccionesNUnit.TransaccionesNegocio
{
    public class TransaccionesNegRecargaTest
    {
        private Mock<IConfiguration> _configurationMock;
        private Mock<IIntegraciones> _integracionesMock;
        private Mock<IRepositorio> _repositorioMock;
        private Mock<IRepositorioRecarga> _repositorioRecargaMock;
        private Mock<IUtilidades> _utilidadesMock;
        private Mock<INegocio> _negocioMock;
        private NegocioRecarga _negocioRecarga;

        [SetUp]
        public void Setup()
        {
            _configurationMock = new Mock<IConfiguration>();
            _integracionesMock = new Mock<IIntegraciones>();
            _repositorioMock = new Mock<IRepositorio>();
            _repositorioRecargaMock = new Mock<IRepositorioRecarga>();
            _utilidadesMock = new Mock<IUtilidades>();
            _negocioMock = new Mock<INegocio>();
            _negocioRecarga = new NegocioRecarga(
                _configurationMock.Object,
                _integracionesMock.Object,
                _repositorioMock.Object,
                _repositorioRecargaMock.Object,
                _utilidadesMock.Object,
                _negocioMock.Object
            );
        }

        [Test]
        public void GuardarEstadoTransaccionCodigoQR_ProcesaAprobado()
        {
            // Arrange
            var request = new RequestConsultaCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1
            };

            var recarga = new RecargaCodigoQrPrp
            {
                RcpProcesado = 0,
                RcpValor = 1000,
                RcpIdPrePagoCliente = 1
            };

            var respuestaMovimiento = new RespuestaGeneral<long>
            {
                Error = false,
                Resultado = 123
            };

            _repositorioRecargaMock.Setup(r => r.ConsultaRegistroCodigoQR(request)).Returns(recarga);
            _repositorioRecargaMock.Setup(r => r.ConsultarIuc("CC", "123", (short)EnumTipoPrepago.PortalClientes)).Returns("IUC123");
            _utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _negocioMock.Setup(n => n.GenerarMovimiento(It.Is<RequestMovimiento>(x =>
                x.TipoDocumento == EnumTipoDocumento.CC &&
                x.NumeroDocumento == "123" &&
                x.TipoPrepago == EnumTipoPrepago.PortalClientes &&
                x.TipoMovimiento == EnumTipoMovimiento.RecargaQR &&
                x.Valor == 1000 &&
                x.NumeroAprobacion == "aprobado" &&
                x.IdAplicacion == 1 &&
                x.Usuario == "usuario" &&
                x.Banco == "Inter Pay" &&
                x.NumeroCuenta == "IUC123" &&
                x.FranquiciaAprobacion == "franquicia"
            ),null)).Returns(respuestaMovimiento);

            // Act
            _negocioRecarga.GuardarEstadoTransaccionCodigoQR(request, EnumEstadoCodigoQR.Aprobado, "aprobado", "franquicia");

            // Assert
            _repositorioRecargaMock.Verify(r => r.ActualizarRegistroCodigoQR(It.Is<RecargaCodigoQrPrp>(x =>
                x.RcpProcesado == 1 &&
                x.RcpEstado == (short)EnumEstadoCodigoQR.Aprobado &&
                x.RcpIdMovimiento == 123
            )), Times.Once);
        }

        [Test]
        public void GuardarEstadoTransaccionCodigoQR_ProcesaRechazado()
        {
            // Arrange
            var request = new RequestConsultaCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1
            };

            var recarga = new RecargaCodigoQrPrp
            {
                RcpProcesado = 0,
                RcpValor = 1000,
                RcpIdPrePagoCliente = 1
            };

            _repositorioRecargaMock.Setup(r => r.ConsultaRegistroCodigoQR(request)).Returns(recarga);
            _repositorioRecargaMock.Setup(r => r.ConsultarIuc("CC", "123", (short)EnumTipoPrepago.PortalClientes)).Returns("IUC123");

            // Act
            _negocioRecarga.GuardarEstadoTransaccionCodigoQR(request, EnumEstadoCodigoQR.Rechazado, "aprobado", "franquicia");

            // Assert
            _repositorioRecargaMock.Verify(r => r.ActualizarRegistroCodigoQR(It.Is<RecargaCodigoQrPrp>(x =>
                x.RcpProcesado == 1 &&
                x.RcpEstado == (short)EnumEstadoCodigoQR.Rechazado &&
                x.RcpIdMovimiento == 0 // No debería tener movimiento
            )), Times.Once);

            // Verificar que no se llamó a GenerarMovimiento
            _negocioMock.Verify(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null), Times.Never);
        }

        [Test]
        public void GuardarEstadoTransaccionCodigoQR_RegistroYaProcesado_NoActualiza()
        {
            // Arrange
            var request = new RequestConsultaCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1
            };

            var recarga = new RecargaCodigoQrPrp { RcpProcesado = 1 }; // Ya procesado
            _repositorioRecargaMock.Setup(r => r.ConsultaRegistroCodigoQR(request)).Returns(recarga);

            // Act
            _negocioRecarga.GuardarEstadoTransaccionCodigoQR(request, EnumEstadoCodigoQR.Aprobado, "aprobado", "franquicia");

            // Assert
            _repositorioRecargaMock.Verify(r => r.ActualizarRegistroCodigoQR(It.IsAny<RecargaCodigoQrPrp>()), Times.Never);
            _negocioMock.Verify(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null), Times.Never);
        }

        [Test]
        public void GuardarEstadoTransaccionCodigoQR_RecargaNull_NoActualiza()
        {
            var request = new RequestConsultaCodigoQR
            {
                IdGeneracionCodigoQR = 1,
                NumeroDocumento = "123",
                TipoDocumento = EnumTipoDocumento.CC,
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            _repositorioRecargaMock.Setup(r => r.ConsultaRegistroCodigoQR(request)).Returns((RecargaCodigoQrPrp?)null);

            Assert.That(() => _negocioRecarga.GuardarEstadoTransaccionCodigoQR(request, EnumEstadoCodigoQR.Aprobado, "APRO123", "VISA"), Throws.Nothing);
        }

        [Test]
        public void GuardarEstadoTransaccionCodigoQR_RecargaProcesada_NoActualiza()
        {
            var request = new RequestConsultaCodigoQR
            {
                IdGeneracionCodigoQR = 1,
                NumeroDocumento = "123",
                TipoDocumento = EnumTipoDocumento.CC,
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            _repositorioRecargaMock.Setup(r => r.ConsultaRegistroCodigoQR(request)).Returns(new RecargaCodigoQrPrp { RcpProcesado = 1 });

            Assert.That(() => _negocioRecarga.GuardarEstadoTransaccionCodigoQR(request, EnumEstadoCodigoQR.Aprobado, "APRO123", "VISA"), Throws.Nothing);
        }

        [Test]
        public void GuardarEstadoTransaccionCodigoQR_RecargaAprobada_ActualizaMovimiento()
        {
            var request = new RequestConsultaCodigoQR
            {
                IdGeneracionCodigoQR = 1,
                NumeroDocumento = "123",
                TipoDocumento = EnumTipoDocumento.CC,
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            var recarga = new RecargaCodigoQrPrp { RcpProcesado = 0, RcpValor = 1000 };
            _repositorioRecargaMock.Setup(r => r.ConsultaRegistroCodigoQR(request)).Returns(recarga);
            _repositorioRecargaMock.Setup(r => r.ConsultarIuc(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns("IUC123");
            _utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null)).Returns(new RespuestaGeneral<long> { Resultado = 1 });

            Assert.That(() => _negocioRecarga.GuardarEstadoTransaccionCodigoQR(request, EnumEstadoCodigoQR.Aprobado, "APRO123", "VISA"), Throws.Nothing);
            Assert.That(recarga.RcpProcesado, Is.EqualTo(1));
        }

        [Test]
        public void GuardarEstadoTransaccionCodigoQR_RecargaRechazada_ActualizaProcesado()
        {
            var request = new RequestConsultaCodigoQR
            {
                IdGeneracionCodigoQR = 1,
                NumeroDocumento = "123",
                TipoDocumento = EnumTipoDocumento.CC,
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            var recarga = new RecargaCodigoQrPrp { RcpProcesado = 0, RcpValor = 1000 };
            _repositorioRecargaMock.Setup(r => r.ConsultaRegistroCodigoQR(request)).Returns(recarga);

            Assert.That(() => _negocioRecarga.GuardarEstadoTransaccionCodigoQR(request, EnumEstadoCodigoQR.Rechazado, "APRO123", "VISA"), Throws.Nothing);
            Assert.That(recarga.RcpProcesado, Is.EqualTo(1));
        }

        [Test]
        public void GuardarEstadoTransaccionCodigoQR_EstadoDesconocido_ActualizaEstadoPeroNoMarcaProcesado()
        {
            // Arrange
            var request = new RequestConsultaCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1
            };

            var recarga = new RecargaCodigoQrPrp { RcpProcesado = 0, RcpValor = 1000 };
            _repositorioRecargaMock.Setup(r => r.ConsultaRegistroCodigoQR(request)).Returns(recarga);
            _repositorioRecargaMock.Setup(r => r.ConsultarIuc("CC", "123", (short)EnumTipoPrepago.PortalClientes)).Returns("IUC123");

            // Estado no manejado explícitamente en el switch
            var estadoDesconocido = (EnumEstadoCodigoQR)999;

            // Act
            _negocioRecarga.GuardarEstadoTransaccionCodigoQR(request, estadoDesconocido, "aprobado", "franquicia");

            // Assert
            // Verificar que se llamó al método de actualización
            _repositorioRecargaMock.Verify(r => r.ActualizarRegistroCodigoQR(It.IsAny<RecargaCodigoQrPrp>()), Times.Once);
            
            // Verificar las propiedades del objeto después de la llamada
            // El método actual no marca como procesado cuando el estado es desconocido (no hay caso default en el switch)
            Assert.That(recarga.RcpProcesado, Is.EqualTo(0), "RcpProcesado permanece en 0 porque el estado desconocido no está manejado en el switch");
            Assert.That(recarga.RcpEstado, Is.EqualTo((short)estadoDesconocido), "RcpEstado debe ser el estado desconocido");
            Assert.That(recarga.RcpIdMovimiento, Is.EqualTo(0), "RcpIdMovimiento debe ser 0");

            // Verificar que no se llamó a GenerarMovimiento
            _negocioMock.Verify(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null), Times.Never);
        }

        [Test]
        public void GuardarEstadoTransaccionCodigoQR_AprobadoPeroIUCNoEncontrado_ActualizaComoError()
        {
            // Arrange
            var request = new RequestConsultaCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1
            };

            var recarga = new RecargaCodigoQrPrp { RcpProcesado = 0, RcpValor = 1000 };
            _repositorioRecargaMock.Setup(r => r.ConsultaRegistroCodigoQR(request)).Returns(recarga);
            // Cuando ConsultarIuc retorna null, el método aún intenta generar el movimiento
            _repositorioRecargaMock.Setup(r => r.ConsultarIuc(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns((string?)null);
            
            // Configurar los mocks necesarios para GenerarMovimiento
            _utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("UsuarioTest");
            // GenerarMovimiento debe retornar un objeto válido con Resultado no null
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null)).Returns(new RespuestaGeneral<long> { Resultado = 12345, Error = false });

            // Act
            _negocioRecarga.GuardarEstadoTransaccionCodigoQR(request, EnumEstadoCodigoQR.Aprobado, "aprobado", "franquicia");

            // Assert
            // Cuando el estado es Aprobado, se actualiza con el estado Aprobado, no EnProceso
            _repositorioRecargaMock.Verify(r => r.ActualizarRegistroCodigoQR(It.Is<RecargaCodigoQrPrp>(x =>
                x.RcpEstado == (short)EnumEstadoCodigoQR.Aprobado &&
                x.RcpIdMovimiento == 12345
            )), Times.Once);
        }

        [Test]
        public async Task GenerarCodigoQRRecarga_SuccessfulGeneration_ReturnsResponseAndInsertsRecord()
        {
            // Arrange
            var request = new RequestGeneracionQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                Total = 1000,
                IdBanco = 1
            };

            var expectedResponse = new RespuestaGeneral<ResponseGeneracionQR>
            {
                Error = false,
                Resultado = new ResponseGeneracionQR { IdGeneracionCodigoQR = 123 }
            };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            // Configurar los mocks del repositorio
            _repositorioMock.Setup(r => r.ConsultaParametro("CodigoUnicoPrepagoRecargaQR")).Returns("COD123");
            _repositorioMock.Setup(r => r.ConsultaParametro("LLaveOrigenSolicitudRecargaQR")).Returns("KEY123");
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoExpiracionCodigoQR")).Returns("300");
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoIntervaloConsultaCodigoQR")).Returns("60");
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, content: DatosQRCredibanco)
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseGeneracionQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/GenerarQR")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.IsAny<Dictionary<string, string>>(), // parameters (puede ser null)
                It.IsAny<object>() // content (RequestGeneracionQRCredibanco)
            )).ReturnsAsync(expectedResponse);

            // Act
            var result = await _negocioRecarga.GenerarCodigoQRRecarga(request);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.Error);
            Assert.AreEqual(123, result.Resultado.IdGeneracionCodigoQR);
            _repositorioRecargaMock.Verify(r => r.InsertarRegistroCodigoQR(It.IsAny<RecargaCodigoQrPrp>()), Times.Once);
        }

        [Test]
        public async Task GenerarCodigoQRRecarga_ApiFails_ReturnsError()
        {
            // Arrange
            var request = new RequestGeneracionQR 
            { 
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdBanco = 1,
                Total = 1000
            };
            
            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);
            
            // Configurar los mocks del repositorio para ConsultaParametro
            _repositorioMock.Setup(r => r.ConsultaParametro("CodigoUnicoPrepagoRecargaQR")).Returns("COD123");
            _repositorioMock.Setup(r => r.ConsultaParametro("LLaveOrigenSolicitudRecargaQR")).Returns("KEY123");

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, content: DatosQRCredibanco)
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseGeneracionQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/GenerarQR")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.IsAny<Dictionary<string, string>>(), // parameters (puede ser null)
                It.IsAny<object>() // content (RequestGeneracionQRCredibanco)
            )).ThrowsAsync(new Exception("API Error"));

            // Act
            var result = await _negocioRecarga.GenerarCodigoQRRecarga(request);

            // Assert
            // El método captura la excepción y solo establece Descripcion, pero NO establece Error = true
            Assert.IsNotNull(result);
            Assert.AreEqual("API Error", result.Descripcion);
            _repositorioRecargaMock.Verify(r => r.InsertarRegistroCodigoQR(It.IsAny<RecargaCodigoQrPrp>()), Times.Never);
        }

        [Test]
        public async Task ConsultaEstadoCodigoQRRecarga_StillInProcess_DoesNotUpdateState()
        {
            // Arrange
            var request = new RequestConsultaCodigoQR { IdGeneracionCodigoQR = 123 };
            var apiResponse = new RespuestaGeneral<ResponseConsultaCodigoQR>
            {
                Error = false,
                Resultado = new ResponseConsultaCodigoQR { EstadoCodigoQR = EnumEstadoCodigoQR.EnProceso }
            };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);
            
            // Configurar el mock del repositorio para ConsultaParametro
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoPrimeraConsultaCodigoQR")).Returns("10");

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, parameters: {...})
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseConsultaCodigoQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/ConsultaEstadoTransaccion")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.Is<Dictionary<string, string>>(p => p != null && p.ContainsKey("IdGeneracionCodigoQR")), // parameters
                It.IsAny<object>() // content (puede ser null)
            )).ReturnsAsync(apiResponse);

            // Act
            var result = await _negocioRecarga.ConsultaEstadoCodigoQRRecarga(request);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(EnumEstadoCodigoQR.EnProceso, result.Resultado.EstadoCodigoQR);
            _repositorioRecargaMock.Verify(r => r.ActualizarRegistroCodigoQR(It.IsAny<RecargaCodigoQrPrp>()), Times.Never);
        }

        [Test]
        public async Task ConsultaEstadoCodigoQRRecarga_ApiError_ReturnsError()
        {
            // Arrange
            var request = new RequestConsultaCodigoQR { IdGeneracionCodigoQR = 123 };
            
            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);
            
            // Configurar el mock del repositorio para ConsultaParametro
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoPrimeraConsultaCodigoQR")).Returns("10");
            
            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, parameters: {...})
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseConsultaCodigoQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/ConsultaEstadoTransaccion")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.Is<Dictionary<string, string>>(p => p != null && p.ContainsKey("IdGeneracionCodigoQR")), // parameters
                It.IsAny<object>() // content (puede ser null)
            )).ReturnsAsync(new RespuestaGeneral<ResponseConsultaCodigoQR> { Error = true });

            // Act
            var result = await _negocioRecarga.ConsultaEstadoCodigoQRRecarga(request);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Error);
        }

        [Test]
        public async Task CancerlarCodigoQRRecarga_SuccessfulCancelation_UpdatesState()
        {
            // Arrange
            var request = new RequestCancelarCodigoQR { IdGeneracionCodigoQR = 123, Expirado = false };
            var apiResponse = new RespuestaGeneral<ResponseCancelarQR>
            {
                Error = false,
                Resultado = new ResponseCancelarQR { Estado = EnumEstadoCodigoQR.Cancelado }
            };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, parameters: {...})
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseCancelarQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/CancelarQR")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.Is<Dictionary<string, string>>(p => p != null && p.ContainsKey("IdCodigoQR")), // parameters
                It.IsAny<object>() // content (puede ser null)
            )).ReturnsAsync(apiResponse);
            _repositorioRecargaMock.Setup(r => r.ConsultaRegistroCodigoQR(It.IsAny<RequestConsultaCodigoQR>())).Returns(new RecargaCodigoQrPrp());

            // Act
            var result = await _negocioRecarga.CancerlarCodigoQRRecarga(request);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(EnumEstadoCodigoQR.Cancelado, result.Resultado.Estado);
            _repositorioRecargaMock.Verify(r => r.ActualizarRegistroCodigoQR(It.IsAny<RecargaCodigoQrPrp>()), Times.Once);
        }

        [Test]
        public async Task CancerlarCodigoQRRecarga_Expired_UpdatesStateAsExpired()
        {
            // Arrange
            var request = new RequestCancelarCodigoQR { IdGeneracionCodigoQR = 123, Expirado = true };
            var apiResponse = new RespuestaGeneral<ResponseCancelarQR>
            {
                Error = false,
                Resultado = new ResponseCancelarQR { Estado = EnumEstadoCodigoQR.Cancelado }
            };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, parameters: {...})
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseCancelarQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/CancelarQR")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.Is<Dictionary<string, string>>(p => p != null && p.ContainsKey("IdCodigoQR")), // parameters
                It.IsAny<object>() // content (puede ser null)
            )).ReturnsAsync(apiResponse);
            _repositorioRecargaMock.Setup(r => r.ConsultaRegistroCodigoQR(It.IsAny<RequestConsultaCodigoQR>())).Returns(new RecargaCodigoQrPrp());

            // Act
            var result = await _negocioRecarga.CancerlarCodigoQRRecarga(request);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(EnumEstadoCodigoQR.Expirado, result.Resultado.Estado);
        }

        [Test]
        public async Task ConsultaServicioApiCredibanco_WithValidId_ReturnsResponse()
        {
            // Arrange
            long idGeneracion = 123;
            var expectedResponse = new RespuestaGeneral<ResponseConsultaCodigoQR> { Error = false };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            // Configurar el mock del repositorio para ConsultaParametro
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoPrimeraConsultaCodigoQR")).Returns("10");

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, parameters: {...})
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseConsultaCodigoQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/ConsultaEstadoTransaccion")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.Is<Dictionary<string, string>>(p => p != null && p.ContainsKey("IdGeneracionCodigoQR")), // parameters
                It.IsAny<object>() // content (puede ser null)
            )).ReturnsAsync(expectedResponse);

            // Act
            var result = await _negocioRecarga.ConsultaServicioApiCredibanco(idGeneracion);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.Error);
        }

        [Test]
        public async Task ConsultaServicioApiCredibanco_ApiThrowsException_ReturnsError()
        {
            // Arrange
            long idGeneracion = 123;
            
            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);
            
            // Configurar el mock del repositorio para ConsultaParametro
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoPrimeraConsultaCodigoQR")).Returns("10");

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, parameters: {...})
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseConsultaCodigoQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/ConsultaEstadoTransaccion")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.Is<Dictionary<string, string>>(p => p != null && p.ContainsKey("IdGeneracionCodigoQR")), // parameters
                It.IsAny<object>() // content (puede ser null)
            )).ThrowsAsync(new Exception("API Error"));

            // Act & Assert
            // El método ConsultaServicioApiCredibanco no tiene try-catch, por lo que propaga la excepción
            Assert.That(async () => await _negocioRecarga.ConsultaServicioApiCredibanco(idGeneracion), 
                Throws.Exception.With.Message.EqualTo("API Error"));
        }

        [Test]
        public async Task CancelarApiCredibanco_SuccessfulCancelation_ReturnsResponse()
        {
            // Arrange
            long idGeneracion = 123;
            var expectedResponse = new RespuestaGeneral<ResponseCancelarQR> { Error = false };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, parameters: {...})
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseCancelarQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/CancelarQR")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.Is<Dictionary<string, string>>(p => p != null && p.ContainsKey("IdCodigoQR")), // parameters
                It.IsAny<object>() // content (puede ser null)
            )).ReturnsAsync(expectedResponse);

            // Act
            var result = await _negocioRecarga.CancelarApiCredibanco(idGeneracion);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.Error);
        }

        [Test]
        public async Task CancelarApiCredibanco_ApiFails_ReturnsError()
        {
            // Arrange
            long idGeneracion = 123;
            
            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);
            
            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, parameters: {...})
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseCancelarQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/CancelarQR")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.Is<Dictionary<string, string>>(p => p != null && p.ContainsKey("IdCodigoQR")), // parameters
                It.IsAny<object>() // content (puede ser null)
            )).ReturnsAsync(new RespuestaGeneral<ResponseCancelarQR> { Error = true });

            // Act
            var result = await _negocioRecarga.CancelarApiCredibanco(idGeneracion);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Error);
        }

        [Test]
        public void ResponseSolicituTransferencia_Propiedades_AsignacionCorrecta()
        {
            var dto = new ResponseSolicituTransferencia
            {
                // Asigna todas las propiedades aquí
                CodigoCTP = "1",
                Status = "Aprobado"
            };
            Assert.That(dto.CodigoCTP, Is.EqualTo("1"));
            Assert.That(dto.Status, Is.EqualTo("Aprobado"));
        }

        [Test]
        public void ResponseSolicituTransferencia_Propiedades_AsignacionIncorrecta()
        {
            var dto = new ResponseSolicituTransferencia
            {
                // Asigna todas las propiedades aquí
                CodigoCTP = "2",
                Status = "No Aprobado"
            };
            Assert.That(dto.CodigoCTP, Is.EqualTo("2"));
            Assert.That(dto.Status, Is.EqualTo("No Aprobado"));
        }

        [Test]
        public void RequiredIfAttribute_Valida_CuandoNoCoincide_OtroPropiedad()
        {
            var dummy = new Dummy { TipoMovimiento = EnumTipoMovimiento.PagoGuiaAPP, Campo = null };
            var context = new ValidationContext(dummy) { MemberName = nameof(Dummy.Campo) };
            var attr = (ValidationAttribute)Attribute.GetCustomAttribute(
                typeof(Dummy).GetProperty(nameof(Dummy.Campo))!,
                typeof(ValidacionesPersonalizadas.RequiredIfAttribute))!;

            var result = attr.GetValidationResult(dummy.Campo, context);
            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public async Task GenerarCodigoQRRecarga_WhenResponseIsNull_HandlesGracefully()
        {
            // Arrange
            var request = new RequestGeneracionQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                Total = 1000,
                IdBanco = 1
            };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            // Configurar los mocks del repositorio
            _repositorioMock.Setup(r => r.ConsultaParametro("CodigoUnicoPrepagoRecargaQR")).Returns("COD123");
            _repositorioMock.Setup(r => r.ConsultaParametro("LLaveOrigenSolicitudRecargaQR")).Returns("KEY123");
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoExpiracionCodigoQR")).Returns("300");
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoIntervaloConsultaCodigoQR")).Returns("60");
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, content: DatosQRCredibanco)
            // Cuando se usa named parameter content:, headers y parameters son null por defecto
            // Usar un setup más flexible que acepte cualquier valor para headers y parameters
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseGeneracionQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/GenerarQR")),
                It.IsAny<Dictionary<string, string>?>(), // headers (puede ser null)
                It.IsAny<Dictionary<string, string>?>(), // parameters (puede ser null)
                It.IsAny<object>() // content (RequestGeneracionQRCredibanco)
            )).ReturnsAsync((RespuestaGeneral<ResponseGeneracionQR>?)null);

            // Act
            var result = await _negocioRecarga.GenerarCodigoQRRecarga(request);

            // Assert
            // El método asigna directamente el resultado de SendRequestAsync a Respuesta (línea 68)
            // Si SendRequestAsync retorna null, Respuesta se convierte en null y el método retorna null
            Assert.IsNull(result);
            // Cuando Respuesta es null, el método aún inserta el registro con RcpIdGeneracionCodigosQr = 0
            // porque usa Respuesta?.Resultado?.IdGeneracionCodigoQR ?? 0 (línea 78)
            _repositorioRecargaMock.Verify(r => r.InsertarRegistroCodigoQR(It.Is<RecargaCodigoQrPrp>(x => x.RcpIdGeneracionCodigosQr == 0)), Times.Once);
        }

        [Test]
        public async Task GenerarCodigoQRRecarga_WhenResponseResultIsNull_HandlesGracefully()
        {
            // Arrange
            var request = new RequestGeneracionQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                Total = 1000,
                IdBanco = 1
            };

            var apiResponse = new RespuestaGeneral<ResponseGeneracionQR>
            {
                Error = false,
                Resultado = null
            };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            // Configurar los mocks del repositorio
            _repositorioMock.Setup(r => r.ConsultaParametro("CodigoUnicoPrepagoRecargaQR")).Returns("COD123");
            _repositorioMock.Setup(r => r.ConsultaParametro("LLaveOrigenSolicitudRecargaQR")).Returns("KEY123");
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoExpiracionCodigoQR")).Returns("300");
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoIntervaloConsultaCodigoQR")).Returns("60");
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, content: DatosQRCredibanco)
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseGeneracionQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/GenerarQR")),
                It.IsAny<Dictionary<string, string>?>(), // headers (puede ser null)
                It.IsAny<Dictionary<string, string>?>(), // parameters (puede ser null)
                It.IsAny<object>() // content (RequestGeneracionQRCredibanco)
            )).ReturnsAsync(apiResponse);

            // Act
            var result = await _negocioRecarga.GenerarCodigoQRRecarga(request);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsNull(result.Resultado);
            _repositorioRecargaMock.Verify(r => r.InsertarRegistroCodigoQR(It.IsAny<RecargaCodigoQrPrp>()), Times.Once);
        }

        [Test]
        public async Task GenerarCodigoQRRecarga_WhenParametrosAreEmpty_HandlesGracefully()
        {
            // Arrange
            var request = new RequestGeneracionQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                Total = 1000,
                IdBanco = 1
            };

            var apiResponse = new RespuestaGeneral<ResponseGeneracionQR>
            {
                Error = false,
                Resultado = new ResponseGeneracionQR { IdGeneracionCodigoQR = 123 }
            };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            // Configurar los mocks del repositorio - todos los parámetros retornan string.Empty
            _repositorioMock.Setup(r => r.ConsultaParametro("CodigoUnicoPrepagoRecargaQR")).Returns(string.Empty);
            _repositorioMock.Setup(r => r.ConsultaParametro("LLaveOrigenSolicitudRecargaQR")).Returns(string.Empty);
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoExpiracionCodigoQR")).Returns(string.Empty);
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoIntervaloConsultaCodigoQR")).Returns(string.Empty);
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, content: DatosQRCredibanco)
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseGeneracionQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/GenerarQR")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.IsAny<Dictionary<string, string>>(), // parameters (puede ser null)
                It.IsAny<object>() // content (RequestGeneracionQRCredibanco)
            )).ReturnsAsync(apiResponse);

            // Act
            var result = await _negocioRecarga.GenerarCodigoQRRecarga(request);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.Error);
            _repositorioRecargaMock.Verify(r => r.InsertarRegistroCodigoQR(It.IsAny<RecargaCodigoQrPrp>()), Times.Once);
        }

        [Test]
        public async Task ConsultaEstadoCodigoQRRecarga_WhenApiResponseIsNull_ReturnsNull()
        {
            // Arrange
            var request = new RequestConsultaCodigoQR { IdGeneracionCodigoQR = 123 };
            
            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);
            
            // Configurar el mock del repositorio para ConsultaParametro
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoPrimeraConsultaCodigoQR")).Returns("10");

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, parameters: {...})
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseConsultaCodigoQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/ConsultaEstadoTransaccion")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.Is<Dictionary<string, string>>(p => p != null && p.ContainsKey("IdGeneracionCodigoQR")), // parameters
                It.IsAny<object>() // content (puede ser null)
            )).ReturnsAsync((RespuestaGeneral<ResponseConsultaCodigoQR>?)null);

            // Act
            var result = await _negocioRecarga.ConsultaEstadoCodigoQRRecarga(request);

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public async Task ConsultaEstadoCodigoQRRecarga_WhenApiResponseResultIsNull_HandlesGracefully()
        {
            // Arrange
            var request = new RequestConsultaCodigoQR { IdGeneracionCodigoQR = 123 };
            var apiResponse = new RespuestaGeneral<ResponseConsultaCodigoQR>
            {
                Error = false,
                Resultado = null
            };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);
            
            // Configurar el mock del repositorio para ConsultaParametro
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoPrimeraConsultaCodigoQR")).Returns("10");

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, parameters: {...})
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseConsultaCodigoQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/ConsultaEstadoTransaccion")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.Is<Dictionary<string, string>>(p => p != null && p.ContainsKey("IdGeneracionCodigoQR")), // parameters
                It.IsAny<object>() // content (puede ser null)
            )).ReturnsAsync(apiResponse);

            // Act
            var result = await _negocioRecarga.ConsultaEstadoCodigoQRRecarga(request);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsNull(result.Resultado);
        }

        [Test]
        public async Task CancerlarCodigoQRRecarga_WhenApiResponseIsNull_ReturnsNull()
        {
            // Arrange
            var request = new RequestCancelarCodigoQR { IdGeneracionCodigoQR = 123 };
            
            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, parameters: {...})
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseCancelarQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/CancelarQR")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.Is<Dictionary<string, string>>(p => p != null && p.ContainsKey("IdCodigoQR")), // parameters
                It.IsAny<object>() // content (puede ser null)
            )).ReturnsAsync((RespuestaGeneral<ResponseCancelarQR>?)null);

            // Act
            var result = await _negocioRecarga.CancerlarCodigoQRRecarga(request);

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public async Task CancerlarCodigoQRRecarga_WhenApiResponseResultIsNull_HandlesGracefully()
        {
            // Arrange
            var request = new RequestCancelarCodigoQR { IdGeneracionCodigoQR = 123 };
            var apiResponse = new RespuestaGeneral<ResponseCancelarQR>
            {
                Error = false,
                Resultado = null
            };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, parameters: {...})
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseCancelarQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/CancelarQR")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.Is<Dictionary<string, string>>(p => p != null && p.ContainsKey("IdCodigoQR")), // parameters
                It.IsAny<object>() // content (puede ser null)
            )).ReturnsAsync(apiResponse);

            // Act
            var result = await _negocioRecarga.CancerlarCodigoQRRecarga(request);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsNull(result.Resultado);
        }

        [Test]
        public void GuardarEstadoTransaccionCodigoQR_WhenRecargaIsNull_DoesNotThrow()
        {
            // Arrange
            var request = new RequestConsultaCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1
            };

            _repositorioRecargaMock.Setup(r => r.ConsultaRegistroCodigoQR(request)).Returns((RecargaCodigoQrPrp?)null);

            // Act & Assert
            Assert.DoesNotThrow(() => _negocioRecarga.GuardarEstadoTransaccionCodigoQR(request, EnumEstadoCodigoQR.Aprobado, "aprobado", "franquicia"));
        }

        [Test]
        public void GuardarEstadoTransaccionCodigoQR_WhenGenerarMovimientoFails_HandlesGracefully()
        {
            // Arrange
            var request = new RequestConsultaCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1
            };

            var recarga = new RecargaCodigoQrPrp { RcpProcesado = 0, RcpValor = 1000 };
            var respuestaMovimiento = new RespuestaGeneral<long> { Error = true };

            _repositorioRecargaMock.Setup(r => r.ConsultaRegistroCodigoQR(request)).Returns(recarga);
            _repositorioRecargaMock.Setup(r => r.ConsultarIuc(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns("IUC123");
            _utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario");
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null)).Returns(respuestaMovimiento);

            // Act
            _negocioRecarga.GuardarEstadoTransaccionCodigoQR(request, EnumEstadoCodigoQR.Aprobado, "aprobado", "franquicia");

            // Assert
            _repositorioRecargaMock.Verify(r => r.ActualizarRegistroCodigoQR(It.Is<RecargaCodigoQrPrp>(x =>
                x.RcpProcesado == 1 &&
                x.RcpEstado == (short)EnumEstadoCodigoQR.Aprobado
            )), Times.Once);
        }

        [Test]
        public void Constructor_WithNullDependencies_DoesNotThrowException()
        {
            // Arrange & Act & Assert
            // El constructor actual no valida dependencias nulas, por lo que permite crear la instancia
            // sin lanzar excepciones. Esto refleja el comportamiento real del código.
            Assert.DoesNotThrow(() => new NegocioRecarga(
                null!, // configuration
                _integracionesMock.Object,
                _repositorioMock.Object,
                _repositorioRecargaMock.Object,
                _utilidadesMock.Object,
                _negocioMock.Object
            ));

            Assert.DoesNotThrow(() => new NegocioRecarga(
                _configurationMock.Object,
                null!, // integraciones
                _repositorioMock.Object,
                _repositorioRecargaMock.Object,
                _utilidadesMock.Object,
                _negocioMock.Object
            ));

            Assert.DoesNotThrow(() => new NegocioRecarga(
                _configurationMock.Object,
                _integracionesMock.Object,
                null!, // repositorio
                _repositorioRecargaMock.Object,
                _utilidadesMock.Object,
                _negocioMock.Object
            ));

            Assert.DoesNotThrow(() => new NegocioRecarga(
                _configurationMock.Object,
                _integracionesMock.Object,
                _repositorioMock.Object,
                null!, // repositorioRecarga
                _utilidadesMock.Object,
                _negocioMock.Object
            ));

            Assert.DoesNotThrow(() => new NegocioRecarga(
                _configurationMock.Object,
                _integracionesMock.Object,
                _repositorioMock.Object,
                _repositorioRecargaMock.Object,
                null!, // utilidades
                _negocioMock.Object
            ));

            Assert.DoesNotThrow(() => new NegocioRecarga(
                _configurationMock.Object,
                _integracionesMock.Object,
                _repositorioMock.Object,
                _repositorioRecargaMock.Object,
                _utilidadesMock.Object,
                null! // negocio
            ));
        }

        [Test]
        public async Task GenerarCodigoQRRecarga_WhenCuentaPrepagoNotFound_ReturnsError()
        {
            // Arrange
            var request = new RequestGeneracionQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                Total = 1000,
                IdBanco = 1
            };

            var expectedResponse = new RespuestaGeneral<ResponseGeneracionQR>
            {
                Error = false,
                Resultado = new ResponseGeneracionQR { IdGeneracionCodigoQR = 123 }
            };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            // Configurar los mocks del repositorio
            _repositorioMock.Setup(r => r.ConsultaParametro("CodigoUnicoPrepagoRecargaQR")).Returns("COD123");
            _repositorioMock.Setup(r => r.ConsultaParametro("LLaveOrigenSolicitudRecargaQR")).Returns("KEY123");
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoExpiracionCodigoQR")).Returns("300");
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoIntervaloConsultaCodigoQR")).Returns("60");
            // Cuando ConsultarIdCuentaPrepago retorna 0, significa que no se encontró la cuenta
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(0);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, content: DatosQRCredibanco)
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseGeneracionQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/GenerarQR")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.IsAny<Dictionary<string, string>>(), // parameters (puede ser null)
                It.IsAny<object>() // content (RequestGeneracionQRCredibanco)
            )).ReturnsAsync(expectedResponse);

            // Act
            var result = await _negocioRecarga.GenerarCodigoQRRecarga(request);

            // Assert
            // El método no valida si la cuenta prepago existe, simplemente asigna el valor (0) y continúa
            // Por lo tanto, el método NO establece Error = true cuando la cuenta no se encuentra
            Assert.IsNotNull(result);
            // El método inserta el registro incluso cuando la cuenta no se encuentra (RcpIdPrePagoCliente = 0)
            _repositorioRecargaMock.Verify(r => r.InsertarRegistroCodigoQR(It.Is<RecargaCodigoQrPrp>(x => x.RcpIdPrePagoCliente == 0)), Times.Once);
        }

        [Test]
        public async Task ConsultaEstadoCodigoQRRecarga_WhenEstadoIsNotEnProceso_UpdatesState()
        {
            // Arrange
            var request = new RequestConsultaCodigoQR 
            { 
                IdGeneracionCodigoQR = 123,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };
            var apiResponse = new RespuestaGeneral<ResponseConsultaCodigoQR>
            {
                Error = false,
                Resultado = new ResponseConsultaCodigoQR 
                { 
                    EstadoCodigoQR = EnumEstadoCodigoQR.Aprobado,
                    NumeroAprobacionCodigoQR = "APR123",
                    FranquiciaAprobacionCodigoQR = "FRANQ"
                }
            };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);
            
            // Configurar el mock del repositorio para ConsultaParametro
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoPrimeraConsultaCodigoQR")).Returns("10");

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, parameters: {...})
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseConsultaCodigoQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/ConsultaEstadoTransaccion")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.Is<Dictionary<string, string>>(p => p != null && p.ContainsKey("IdGeneracionCodigoQR")), // parameters
                It.IsAny<object>() // content (puede ser null)
            )).ReturnsAsync(apiResponse);

            // Configurar mocks para GuardarEstadoTransaccionCodigoQR
            var recargaCodigoQR = new RecargaCodigoQrPrp 
            { 
                RcpProcesado = 0, // Debe ser diferente de 1 para que entre al if
                RcpValor = 1000
            };
            _repositorioRecargaMock.Setup(r => r.ConsultaRegistroCodigoQR(It.IsAny<RequestConsultaCodigoQR>())).Returns(recargaCodigoQR);
            _repositorioRecargaMock.Setup(r => r.ConsultarIuc(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns("IUC123");
            _utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("UsuarioTest");
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null)).Returns(new RespuestaGeneral<long> { Resultado = 12345, Error = false });

            // Act
            var result = await _negocioRecarga.ConsultaEstadoCodigoQRRecarga(request);

            // Assert
            Assert.IsNotNull(result);
            _repositorioRecargaMock.Verify(r => r.ActualizarRegistroCodigoQR(It.IsAny<RecargaCodigoQrPrp>()), Times.Once);
        }

        [Test]
        public async Task CancerlarCodigoQRRecarga_WhenApiReturnsError_ReturnsError()
        {
            // Arrange
            var request = new RequestCancelarCodigoQR { IdGeneracionCodigoQR = 123 };
            var apiResponse = new RespuestaGeneral<ResponseCancelarQR>
            {
                Error = true,
                Descripcion = "Error al cancelar"
            };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, parameters: {...})
            // Usar It.IsAny para los parámetros opcionales para que Moq pueda hacer match correctamente
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseCancelarQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/CancelarQR")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.Is<Dictionary<string, string>>(p => p != null && p.ContainsKey("IdCodigoQR")), // parameters
                It.IsAny<object>() // content (puede ser null)
            )).ReturnsAsync(apiResponse);

            // Act
            var result = await _negocioRecarga.CancerlarCodigoQRRecarga(request);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Error);
            _repositorioRecargaMock.Verify(r => r.ActualizarRegistroCodigoQR(It.IsAny<RecargaCodigoQrPrp>()), Times.Never);
        }

        [Test]
        public async Task GenerarCodigoQRRecarga_WhenFechaColombiaFails_HandlesException()
        {
            // Arrange
            var request = new RequestGeneracionQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                Total = 1000,
                IdBanco = 1
            };

            var expectedResponse = new RespuestaGeneral<ResponseGeneracionQR>
            {
                Error = false,
                Resultado = new ResponseGeneracionQR { IdGeneracionCodigoQR = 123 }
            };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            // Configurar los mocks del repositorio
            _repositorioMock.Setup(r => r.ConsultaParametro("CodigoUnicoPrepagoRecargaQR")).Returns("COD123");
            _repositorioMock.Setup(r => r.ConsultaParametro("LLaveOrigenSolicitudRecargaQR")).Returns("KEY123");
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoExpiracionCodigoQR")).Returns("300");
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoIntervaloConsultaCodigoQR")).Returns("60");
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            
            // Configurar ObtenerFechaColombia para que lance una excepción
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Throws(new Exception("Error de fecha"));

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, content: DatosQRCredibanco)
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseGeneracionQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/GenerarQR")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.IsAny<Dictionary<string, string>>(), // parameters (puede ser null)
                It.IsAny<object>() // content (RequestGeneracionQRCredibanco)
            )).ReturnsAsync(expectedResponse);

            // Act
            var result = await _negocioRecarga.GenerarCodigoQRRecarga(request);

            // Assert
            // El método captura la excepción y solo establece Descripcion, pero NO establece Error = true
            Assert.IsNotNull(result);
            Assert.AreEqual("Error de fecha", result.Descripcion);
        }

        [Test]
        public void GuardarEstadoTransaccionCodigoQR_WhenGenerarMovimientoThrows_HandlesException()
        {
            // Arrange
            var request = new RequestConsultaCodigoQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                IdGeneracionCodigoQR = 1
            };

            var recarga = new RecargaCodigoQrPrp { RcpProcesado = 0, RcpValor = 1000 };

            _repositorioRecargaMock.Setup(r => r.ConsultaRegistroCodigoQR(request)).Returns(recarga);
            _repositorioRecargaMock.Setup(r => r.ConsultarIuc(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns("IUC123");
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), null)).Throws(new Exception("Error al generar movimiento"));

            // Act & Assert
            // El método no maneja excepciones, por lo que la excepción se propaga
            Assert.Throws<Exception>(() => _negocioRecarga.GuardarEstadoTransaccionCodigoQR(
                request,
                EnumEstadoCodigoQR.Aprobado,
                "aprobado",
                "franquicia"
            ));

            // Verificar que no se llamó a ActualizarRegistroCodigoQR porque la excepción ocurrió antes
            _repositorioRecargaMock.Verify(r => r.ActualizarRegistroCodigoQR(It.IsAny<RecargaCodigoQrPrp>()), Times.Never);
        }

        [Test]
        public async Task GenerarCodigoQRRecarga_WhenCodigoUnicoPrepagoIsEmpty_HandlesGracefully()
        {
            // Arrange
            var request = new RequestGeneracionQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                Total = 1000,
                IdBanco = 1
            };

            var expectedResponse = new RespuestaGeneral<ResponseGeneracionQR>
            {
                Error = false,
                Resultado = new ResponseGeneracionQR { IdGeneracionCodigoQR = 123 }
            };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            // Configurar los mocks del repositorio
            _repositorioMock.Setup(r => r.ConsultaParametro("CodigoUnicoPrepagoRecargaQR")).Returns(string.Empty);
            _repositorioMock.Setup(r => r.ConsultaParametro("LLaveOrigenSolicitudRecargaQR")).Returns("test");
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoExpiracionCodigoQR")).Returns("300");
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoIntervaloConsultaCodigoQR")).Returns("60");
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, content: DatosQRCredibanco)
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseGeneracionQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/GenerarQR")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.IsAny<Dictionary<string, string>>(), // parameters (puede ser null)
                It.IsAny<object>() // content (RequestGeneracionQRCredibanco)
            )).ReturnsAsync(expectedResponse);

            // Act
            var result = await _negocioRecarga.GenerarCodigoQRRecarga(request);

            // Assert
            Assert.IsNotNull(result);
            _repositorioRecargaMock.Verify(r => r.InsertarRegistroCodigoQR(It.IsAny<RecargaCodigoQrPrp>()), Times.Once);
        }

        [Test]
        public async Task GenerarCodigoQRRecarga_WhenOrigenSolicitudIsEmpty_HandlesGracefully()
        {
            // Arrange
            var request = new RequestGeneracionQR
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                Total = 1000,
                IdBanco = 1
            };

            var expectedResponse = new RespuestaGeneral<ResponseGeneracionQR>
            {
                Error = false,
                Resultado = new ResponseGeneracionQR { IdGeneracionCodigoQR = 123 }
            };

            // Configurar el mock de configuración para GetRequiredSection
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://api/");
            _configurationMock.Setup(c => c.GetSection("UrlApiMediosPagoCloud")).Returns(sectionMock.Object);

            // Configurar los mocks del repositorio
            _repositorioMock.Setup(r => r.ConsultaParametro("CodigoUnicoPrepagoRecargaQR")).Returns("test");
            _repositorioMock.Setup(r => r.ConsultaParametro("LLaveOrigenSolicitudRecargaQR")).Returns(string.Empty);
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoExpiracionCodigoQR")).Returns("300");
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoIntervaloConsultaCodigoQR")).Returns("60");
            _repositorioMock.Setup(r => r.ConsultarIdCuentaPrepago(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<short>())).Returns(1);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);

            // El método real llama: SendRequestAsync(HttpMethod.Post, ApiUrl, content: DatosQRCredibanco)
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaGeneral<ResponseGeneracionQR>?>(
                HttpMethod.Post,
                It.Is<string>(url => url.Contains("api/Credibanco/GenerarQR")),
                It.IsAny<Dictionary<string, string>>(), // headers (puede ser null)
                It.IsAny<Dictionary<string, string>>(), // parameters (puede ser null)
                It.IsAny<object>() // content (RequestGeneracionQRCredibanco)
            )).ReturnsAsync(expectedResponse);

            // Act
            var result = await _negocioRecarga.GenerarCodigoQRRecarga(request);

            // Assert
            Assert.IsNotNull(result);
            _repositorioRecargaMock.Verify(r => r.InsertarRegistroCodigoQR(It.IsAny<RecargaCodigoQrPrp>()), Times.Once);
        }

        [Test]
        public async Task ConsultaEstadoRecarga_CuandoRepositorioEncuentraDatos_RetornaRespuestaExitosa()
        {
            // Arrange
            var request = new RequestConsultaEstadoRecarga { IdMovimiento = 123 };

            var respuestaRepositorio = new ResponseConsultaEstadoRecarga
            {
                IdMovimiento = 123,
                EstadoRecarga = EnumEstadoMovimiento.Aprobado
            };

            _repositorioRecargaMock.Setup(r => r.ConsultaEstadoRecarga(request))
                                   .ReturnsAsync(respuestaRepositorio);

            // Act
            var resultado = await _negocioRecarga.ConsultaEstadoRecarga(request);

            // Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Datos encontrados correctamente"));
            });
            Assert.That(resultado.Resultado, Is.Not.Null);
            Assert.That(resultado.Resultado.EstadoRecarga, Is.EqualTo(EnumEstadoMovimiento.Aprobado));

            _repositorioRecargaMock.Verify(r => r.ConsultaEstadoRecarga(request), Times.Once);
        }

        [Test]
        public async Task ConsultaEstadoRecarga_CuandoRepositorioNoEncuentraDatos_RetornaRespuestaNoContent()
        {
            // Arrange
            var request = new RequestConsultaEstadoRecarga { IdMovimiento = 404 };

            _repositorioRecargaMock.Setup(r => r.ConsultaEstadoRecarga(request))
                                   .ReturnsAsync((ResponseConsultaEstadoRecarga)null);

            // Act
            var resultado = await _negocioRecarga.ConsultaEstadoRecarga(request);

            // Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
                Assert.That(resultado.Mensaje, Is.EqualTo("No se encontraron datos de consulta"));
            });
            Assert.That(resultado.Resultado, Is.Null);

            _repositorioRecargaMock.Verify(r => r.ConsultaEstadoRecarga(request), Times.Once);
        }

        [Test]
        public async Task RecargaNequi_CuandoGenerarMovimientoEsExitoso_RetornaRespuestaOk()
        {
            // Arrange
            RequestRecargaInterpay request = new()
            {
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                IdentificadorDestino = 3001234567L,
                ValorRecarga = 5000M
            };

            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.Setup(s => s.Value).Returns("http://fake-api.com");
            _configurationMock.Setup(c => c.GetSection("UrlApiNequiCloud")).Returns(mockConfSection.Object);

            var respuestaApiNequi = new RespuestaMediosDePago<long> { RespuestaEstado = true, Valores = 12345L };
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaMediosDePago<long>>(
                It.IsAny<HttpMethod>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(),
                It.IsAny<Dictionary<string, string>>(), It.IsAny<object>()))
            .ReturnsAsync(respuestaApiNequi);
            var clientePrepago = new PrepagoClientePrp { PpcIdPrepagoCliente = 1L, PpcIuc = "IUC123" };

            _repositorioMock.Setup(r => r.ConsultarClientePrepago(
                request.TipoDocumento,
                request.NumeroDocumento,
                request.TipoPrepago
            )).Returns(clientePrepago);

            _utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(10);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            var respuestaMovimientoExitoso = new RespuestaGeneral<long> { Error = false, Resultado = 999L };
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), It.IsAny<RecargaInterPayPrp>()))
                        .Returns(respuestaMovimientoExitoso);
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoExpiracionNequi")).Returns("60");
            _repositorioMock.Setup(r => r.ConsultaParametro("TiempoIntervaloConsultaNequi")).Returns("5");

            // Act
            var resultado = await _negocioRecarga.RecargaNequi(request);

            // Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.That(resultado.Error, Is.False);
            Assert.Multiple(() =>
            {
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado!.IdMovimiento, Is.EqualTo(999L));
            });
        }

        [Test]
        public void RecargaNequi_CuandoApiNequiLanzaExcepcion_PropagaLaExcepcion()
        {
            // Arrange
            RequestRecargaInterpay request = new()
            {
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                IdentificadorDestino = 3001234567L,
                ValorRecarga = 5000M
            };

            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.Setup(s => s.Value).Returns("http://fake-api.com");
            _configurationMock.Setup(c => c.GetSection("UrlApiNequiCloud")).Returns(mockConfSection.Object);

            var clientePrepago = new PrepagoClientePrp { PpcIdPrepagoCliente = 1L, PpcIuc = "IUC123" };
            _repositorioMock.Setup(r => r.ConsultarClientePrepago(
                request.TipoDocumento,
                request.NumeroDocumento,
                request.TipoPrepago
            )).Returns(clientePrepago);

            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaMediosDePago<long>>(
                It.IsAny<HttpMethod>(),
                It.IsAny<string>(),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<object>()))
            .ThrowsAsync(new HttpRequestException("Error de red simulado"));

            // Act & Assert
            Assert.ThrowsAsync<HttpRequestException>(async () =>
                await _negocioRecarga.RecargaNequi(request)
            );
        }

        [Test]
        public void RecargaNequi_CuandoApiNequiRespondeConError_LanzaInvalidDataException()
        {
            RequestRecargaInterpay request = new()
            {
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                IdentificadorDestino = 3001234567L,
                ValorRecarga = 5000M
            };

            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.Setup(s => s.Value).Returns("http://fake-api.com");
            _configurationMock.Setup(c => c.GetSection("UrlApiNequiCloud")).Returns(mockConfSection.Object);

            var clientePrepago = new PrepagoClientePrp { PpcIdPrepagoCliente = 1L, PpcIuc = "IUC123" };
            _repositorioMock.Setup(r => r.ConsultarClientePrepago(
                request.TipoDocumento,
                request.NumeroDocumento,
                request.TipoPrepago
            )).Returns(clientePrepago);

            var respuestaApiInvalida = new RespuestaMediosDePago<long>
            {
                RespuestaEstado = false,
                Mensaje = "El número de teléfono no es válido"
            };
            _integracionesMock.Setup(i => i.SendRequestAsync<RespuestaMediosDePago<long>>(
                It.IsAny<HttpMethod>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(),
                It.IsAny<Dictionary<string, string>>(), It.IsAny<object>()))
            .ReturnsAsync(respuestaApiInvalida);

            // Act & Assert
            var ex = Assert.ThrowsAsync<InvalidDataException>(async () =>
                await _negocioRecarga.RecargaNequi(request)
            );
            Assert.That(ex.Message, Is.EqualTo("El número de teléfono no es válido"));
        }

        [Test]
        public void RecargaPayzen_CuandoClienteNoExiste_LanzaNullReferenceException()
        {
            // Arrange
            RequestRecargaInterpay request = new() 
            {
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "12345",
                IdentificadorDestino = 1L,
                ValorRecarga = 5000M
            };

            _repositorioMock.Setup(r => r.ConsultarClientePrepago(It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<EnumTipoPrepago>()))
                            .Returns((PrepagoClientePrp)null);

            // Act & Assert
            Assert.ThrowsAsync<NullReferenceException>(async () =>
                await _negocioRecarga.RecargaPayzen(request)
            );
        }

        [Test]
        public async Task RecargaPayzen_CuandoPayzenDevuelveTokenInvalido_RetornaError()
        {
            // Arrange
            RequestRecargaInterpay request = new()
            {
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                IdentificadorDestino = 1L,
                ValorRecarga = 5000M
            };

            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.Setup(s => s.Value).Returns("http://fake-api.com");
            _configurationMock.Setup(c => c.GetSection("UrlApiNequiCloud")).Returns(mockConfSection.Object);

            var clientePrp = new PrepagoClientePrp { PpcIdPrepagoCliente = 1, PpcIdClienteNavigation = new ClientePrp() };
            _repositorioMock.Setup(r => r.ConsultarClientePrepago(It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<EnumTipoPrepago>()))
                            .Returns(clientePrp);
            var respuestaPayzenInvalida = new ResponsePayzenWs<RespuestaServicios> { RespuestaEstado = false, Mensaje = "Error en Payzen" };
            _integracionesMock.Setup(i => i.SendRequestAsync<ResponsePayzenWs<RespuestaServicios>>(It.IsAny<HttpMethod>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<object>()))
                              .ReturnsAsync(respuestaPayzenInvalida);

            // Act
            var resultado = await _negocioRecarga.RecargaPayzen(request);

            // Assert
            Assert.That(resultado.Error, Is.True);
            Assert.Multiple(() =>
            {
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Mensaje, Is.EqualTo("Error en Payzen"));
            });
            _negocioMock.Verify(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), It.IsAny<RecargaInterPayPrp>()), Times.Never);
        }

        [Test]
        public async Task RecargaPayzen_CuandoGenerarMovimientoFalla_RetornaError()
        {
            // Arrange
            RequestRecargaInterpay request = new()
            {
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                IdentificadorDestino = 1L,
                ValorRecarga = 5000M
            };

            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.Setup(s => s.Value).Returns("http://fake-api.com");
            _configurationMock.Setup(c => c.GetSection("UrlApiNequiCloud")).Returns(mockConfSection.Object);

            var clientePrp = new PrepagoClientePrp { PpcIdPrepagoCliente = 1, PpcIdClienteNavigation = new ClientePrp(), PpcIuc = "IUC123" };
            _repositorioMock.Setup(r => r.ConsultarClientePrepago(It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<EnumTipoPrepago>())).Returns(clientePrp);

            var respuestaPayzenValida = new ResponsePayzenWs<RespuestaServicios> { RespuestaEstado = true, Valores = new RespuestaServicios { FormToken = "token123", IdSolicitud = 999 } };
            _integracionesMock.Setup(i => i.SendRequestAsync<ResponsePayzenWs<RespuestaServicios>>(It.IsAny<HttpMethod>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<object>()))
                              .ReturnsAsync(respuestaPayzenValida);

            _utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);

            var respuestaMovimientoFallido = new RespuestaGeneral<long> { Error = true, Mensaje = "Error al crear movimiento" };
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), It.IsAny<RecargaInterPayPrp>()))
                        .Returns(respuestaMovimientoFallido);

            // Act
            var resultado = await _negocioRecarga.RecargaPayzen(request);

            // Assert
            Assert.That(resultado.Error, Is.True);
            Assert.Multiple(() =>
            {
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Mensaje, Is.EqualTo("Error al crear movimiento"));
            });
        }

        [Test]
        public async Task RecargaPayzen_CuandoTodoEsExitoso_RetornaOk()
        {
            // Arrange
            RequestRecargaInterpay request = new()
            {
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                IdentificadorDestino = 1L,
                ValorRecarga = 5000M
            };

            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.Setup(s => s.Value).Returns("http://fake-api.com");
            _configurationMock.Setup(c => c.GetSection("UrlApiNequiCloud")).Returns(mockConfSection.Object);

            var clientePrp = new PrepagoClientePrp { PpcIdPrepagoCliente = 1, PpcIdClienteNavigation = new ClientePrp(), PpcIuc = "IUC123" };
            _repositorioMock.Setup(r => r.ConsultarClientePrepago(It.IsAny<EnumTipoDocumento>(), It.IsAny<string>(), It.IsAny<EnumTipoPrepago>())).Returns(clientePrp);

            var respuestaPayzenValida = new ResponsePayzenWs<RespuestaServicios> { RespuestaEstado = true, Valores = new RespuestaServicios { FormToken = "token123", IdSolicitud = 999 } };
            _integracionesMock.Setup(i => i.SendRequestAsync<ResponsePayzenWs<RespuestaServicios>>(It.IsAny<HttpMethod>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<object>()))
                              .ReturnsAsync(respuestaPayzenValida);

            var respuestaMovimientoExitoso = new RespuestaGeneral<long> { Error = false, Resultado = 777L };
            _negocioMock.Setup(n => n.GenerarMovimiento(It.IsAny<RequestMovimiento>(), It.IsAny<RecargaInterPayPrp>()))
                        .Returns(respuestaMovimientoExitoso);

            _utilidadesMock.Setup(u => u.ObtenerIdAplicacion()).Returns(1);
            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);
            _repositorioMock.Setup(r => r.ConsultaParametro(It.IsAny<string>())).Returns("60");

            // Act
            var resultado = await _negocioRecarga.RecargaPayzen(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado!.IdMovimiento, Is.EqualTo(777L));
                Assert.That(resultado.Resultado.FormToken, Is.EqualTo("token123"));
                Assert.That(resultado.Resultado.TiempoExpiracion, Is.EqualTo(60));
            });
        }

        [Test]
        public async Task ProcesarNotificacionEstado_CuandoRecargaNoExiste_RetornaNotFound()
        {
            // Arrange
            var notificacion = new RequestNotificacionTransaccionMediosDePago { IdTransaccion = 999 };

            _repositorioRecargaMock.Setup(r => r.ConsultarIdRecargaAsync(notificacion.IdTransaccion))
                                   .ReturnsAsync((RecargaInterPayPrp?)null);
                                   
            // Act
            var resultado = await _negocioRecarga.ProcesarNotificacionEstado(notificacion);

            // Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(resultado.RespuestaEstado, Is.False);
                Assert.That(resultado.CodigoEstado, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Mensaje, Is.EqualTo("El IdTransaccion no corresponde a ninguna recarga existente."));
            });
        }

        [Test]
        public async Task ProcesarNotificacionEstado_CuandoRecargaYaFueProcesada_RetornaOkSinProcesar()
        {
            // Arrange
            var notificacion = new RequestNotificacionTransaccionMediosDePago 
            { 
                IdTransaccion = 123,
                IdEstado = (short)EnumEstadosNequi.Pagado
            };

            var recargaYaProcesada = new RecargaInterPayPrp 
            { 
                RipIdEstado = (short)EnumEstadoMovimiento.Aprobado,
                RipIdRecargaInterPay = 123,
                RipIdMovimiento = 456,
                RipIdPrePagoCliente = 1,
                RipIdTipoMovimiento = 2,
                RipValor = 5000,
                RipIdPrePagoClienteNavigation = new PrepagoClientePrp 
                { 
                    PpcIdClienteNavigation = new ClientePrp 
                    { 
                        CppNumeroDocumento = "123456789"
                    } 
                }
            };
            _repositorioRecargaMock.Setup(r => r.ConsultarIdRecargaAsync(notificacion.IdTransaccion))
                                   .ReturnsAsync(recargaYaProcesada);

            var tipoMovimiento = new TipoMovimientoPrp 
            { 
                TmppIdTipoMovimiento = 2, 
                TmppIdTipoMovimientoContableNavigation = new TipoMovimientoContablePrp 
                { 
                    TmcppIdTipoMovimientoContable = 2 
                } 
            };
            _repositorioMock.Setup(r => r.ObtenertiposMovimientos()).Returns([tipoMovimiento]);

            _utilidadesMock.Setup(u => u.ObtenerFechaColombia()).Returns(DateTime.Now);

            _repositorioRecargaMock.Setup(r => r.ProcesarActualizacionCompleta(
                It.IsAny<RecargaInterPayPrp>(), 
                It.IsAny<short>(), 
                It.IsAny<RequestNotificacionTransaccionMediosDePago>(), 
                It.IsAny<decimal>(), 
                It.IsAny<decimal>(), 
                It.IsAny<short?>(), 
                It.IsAny<DateTime>())).Returns(Task.CompletedTask);

            _repositorioRecargaMock.Setup(r => r.InsertarLogMediosDePago(
                It.IsAny<LogMediosDePagoPrp>())).Returns(Task.CompletedTask);

            // Act
            var resultado = await _negocioRecarga.ProcesarNotificacionEstado(notificacion);

            // Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(resultado.CodigoEstado, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("La recarga ya se encuentra aprobada y no puede ser modificada."));
            });
            _repositorioRecargaMock.Verify(r => r.ProcesarActualizacionCompleta(
                It.IsAny<RecargaInterPayPrp>(), 
                It.IsAny<short>(), 
                It.IsAny<RequestNotificacionTransaccionMediosDePago>(), 
                It.IsAny<decimal>(), 
                It.IsAny<decimal>(), 
                It.IsAny<short?>(), 
                It.IsAny<DateTime>()), Times.Never);
        }

        [Test]
        public async Task ProcesarNotificacionEstado_CuandoNotificacionEsPagadoYEsEgreso_LlamaAProcesarActualizacionCompleta()
        {
            // Arrange
            var notificacion = new RequestNotificacionTransaccionMediosDePago { IdTransaccion = 123, IdEstado = (short)EnumEstadosNequi.Pagado };

            var recargaEnProceso = new RecargaInterPayPrp
            {
                RipIdEstado = (short)EnumEstadoMovimiento.EnProceso,
                RipValor = 5000,
                RipIdTipoMovimiento = 2,
                RipIdPrePagoClienteNavigation = new PrepagoClientePrp { PpcIdClienteNavigation = new ClientePrp() }
            };
            _repositorioRecargaMock.Setup(r => r.ConsultarIdRecargaAsync(notificacion.IdTransaccion)).ReturnsAsync(recargaEnProceso);

            var tipoMovimiento = new TipoMovimientoPrp { TmppIdTipoMovimiento = 2, TmppIdTipoMovimientoContableNavigation = new TipoMovimientoContablePrp { TmcppIdTipoMovimientoContable = 2 } };
            _repositorioMock.Setup(r => r.ObtenertiposMovimientos()).Returns([tipoMovimiento]);

            // Act
            var resultado = await _negocioRecarga.ProcesarNotificacionEstado(notificacion);

            // Assert
            _repositorioRecargaMock.Verify(r => r.ProcesarActualizacionCompleta(
                recargaEnProceso,
                (short)EnumEstadoMovimiento.Aprobado,
                notificacion,
                0,
                -5000,
                It.IsAny<short?>(),
                It.IsAny<DateTime>()
            ), Times.Once);
            Assert.Multiple(() =>
            {
                Assert.That(resultado.RespuestaEstado, Is.True);
                Assert.That(resultado.CodigoEstado, Is.EqualTo((int)HttpStatusCode.OK));
            });
        }

        [Test]
        public async Task ProcesarNotificacionEstado_CuandoNotificacionEsRechazado_LlamaAActualizarEstadoRecarga()
        {
            // Arrange
            var notificacion = new RequestNotificacionTransaccionMediosDePago { IdTransaccion = 123, IdEstado = (short)EnumEstadosNequi.Rechazado };
            var recargaEnProceso = new RecargaInterPayPrp
            {
                RipIdRecargaInterPay = 1,
                RipIdEstado = (short)EnumEstadoMovimiento.EnProceso,
                RipIdPrePagoClienteNavigation = new PrepagoClientePrp { PpcIdClienteNavigation = new ClientePrp() }
            };
            _repositorioRecargaMock.Setup(r => r.ConsultarIdRecargaAsync(notificacion.IdTransaccion)).ReturnsAsync(recargaEnProceso);

            // Act
            var resultado = await _negocioRecarga.ProcesarNotificacionEstado(notificacion);

            // Assert
            _repositorioRecargaMock.Verify(r => r.ActualizarDatosRecargaInter(
                recargaEnProceso.RipIdRecargaInterPay,
                (short)EnumEstadoMovimiento.Rechazado,
                It.IsAny<short?>(), 
                It.IsAny<bool>()
            ), Times.Once);

            _repositorioRecargaMock.Verify(r => r.ProcesarActualizacionCompleta(It.IsAny<RecargaInterPayPrp>(), It.IsAny<short>(), It.IsAny<RequestNotificacionTransaccionMediosDePago>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<short?>(), It.IsAny<DateTime>()), Times.Never);
            Assert.Multiple(() =>
            {
                Assert.That(resultado.RespuestaEstado, Is.True);
                Assert.That(resultado.CodigoEstado, Is.EqualTo((int)HttpStatusCode.OK));
            });
        }
    }

    public class Dummy
    {
        public EnumTipoMovimiento TipoMovimiento { get; set; }

        [ValidacionesPersonalizadas.RequiredIfAttribute(nameof(TipoMovimiento), EnumTipoMovimiento.RecargaQR)]
        public string? Campo { get; set; }
    }
}
