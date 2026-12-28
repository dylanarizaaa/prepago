using _1.TransaccionesServicios.Controllers;
using _3.TransaccionesNegocio.Interface;
using _3.TransaccionesNegocio.Negocio.Interface;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Enumerables;
using _6.TransaccionesTransversal.Interface;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace _7.TransaccionesNUnit.TransaccionesServicios
{
    public class TransaccionesControllerTest
    {
        private Mock<INegocio> _negocioMock;
        private Mock<INegocioNovasoft> _negocioNovasoftMock;
        private TransaccionesController _controller;

        [SetUp]
        public void Setup()
        {
            _negocioMock = new Mock<INegocio>();
            _negocioNovasoftMock = new Mock<INegocioNovasoft>();
            _controller = new TransaccionesController(_negocioMock.Object, _negocioNovasoftMock.Object);
        }

        [Test]
        public void ActivarCuentaPrepago_DevuelveRespuesta()
        {
            var request = new RequestClientePrepago { PrimerApellido = "Perez" };
            var respuesta = new RespuestaGeneral<string> { Error = false, Mensaje = "ok", Resultado = "1", StatusCode = 200, Descripcion = "desc" };
            _negocioMock.Setup(n => n.ActivarCuentaPrepago(request)).Returns(respuesta);

            var result = _controller.ActivarCuentaPrepago(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public void ActivarCuentaPrepago_Null_ArgumentNullException()
        {
            Assert.That(() => _controller.ActivarCuentaPrepago(null), Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void ActualizarClientePrepago_DevuelveRespuesta()
        {
            var request = new RequestClientePrepago { PrimerApellido = "Perez" };
            var respuesta = new RespuestaGeneral<string> { Error = false, Mensaje = "ok", Resultado = "1", StatusCode = 200, Descripcion = "desc" };
            _negocioMock.Setup(n => n.ActualizarClientePrepago(request)).Returns(respuesta);

            var result = _controller.ActualizarClientePrepago(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public void ActualizarClientePrepago_Null_ArgumentNullException()
        {
            Assert.That(() => _controller.ActualizarClientePrepago(null), Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void GenerarMovimiento_DevuelveRespuesta()
        {
            var request = new RequestMovimiento { Valor = 1000 };
            var respuesta = new RespuestaGeneral<long> { Error = false, Mensaje = "ok", Resultado = 1, StatusCode = 200, Descripcion = "desc" };
            _negocioMock.Setup(n => n.GenerarMovimiento(request, null)).Returns(respuesta);

            var result = _controller.GenerarMovimiento(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public void GenerarMovimiento_Null_ArgumentNullException()
        {
            Assert.That(() => _controller.GenerarMovimiento(null), Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public async Task SolicitarTransferencia_DevuelveRespuesta()
        {
            // Arrange
            // 1. Crear un RequestSolicitarTransaccion válido
            var request = new RequestSolicitarTransaccion { Valor = 1000, CodigoOtp = "123456" };

            // 2. Mockear el éxito de la validación de negocio (la etapa intermedia)
            var validacionOTPSuccess = new RespuestaGeneral<bool> { Resultado = true, Mensaje = "OK" };
            _negocioMock
                .Setup(n => n.DatosTransferenciaCorrectos(request))
                .Returns(validacionOTPSuccess);

            // 3. Crear y mockear la respuesta final de _inegocioNovasoft.SolicitarTranferencia
            var respuestaFinalEsperada = new RespuestaGeneral<long>
            {
                Error = false,
                Mensaje = "Transferencia solicitada",
                Resultado = 1,
                StatusCode = 200
            };
            _negocioNovasoftMock
                .Setup(n => n.SolicitarTranferencia(request))
                .ReturnsAsync(respuestaFinalEsperada)
                .Verifiable(); // Marca para verificar la ejecución

            // Act
            var result = await _controller.SolicitarTransferencia(request);

            // Assert
            // 1. Verificar que la respuesta obtenida es la misma que mockeamos para la llamada final.
            Assert.That(result, Is.EqualTo(respuestaFinalEsperada), "El resultado debe ser la respuesta de la solicitud final a Novasoft.");

            // 2. Verificar que se ejecutó la solicitud final
            _negocioNovasoftMock.Verify(n => n.SolicitarTranferencia(request), Times.Once);
        }

        [Test]
        public void SolicitarTransferencia_Null_ArgumentNullException()
        {
            Assert.That(() => _controller.SolicitarTransferencia(null), Throws.TypeOf<ArgumentNullException>());

            // Act & Assert
            // El método debe ser SolicitarTransferencia y el argumento debe ser null
            Assert.That(() => _controller.SolicitarTransferencia(null), Throws.TypeOf<ArgumentNullException>());

            // Opcional, pero buena práctica: verificar que no se interactuó con ningún mock
            _negocioMock.Verify(n => n.DatosTransferenciaCorrectos(It.IsAny<RequestSolicitarTransaccion>()), Times.Never);
            _negocioNovasoftMock.Verify(n => n.SolicitarTranferencia(It.IsAny<RequestSolicitarTransaccion>()), Times.Never);
        }

        [Test]
        public void EnviarMensajeOTP_DevuelveRespuesta()
        {
            var request = new RequestEnvioMensajeTransaccional
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoEnvio = EnumCanalEnvioMensajeTransaccional.Sms
            };
            var respuesta = new RespuestaGeneral<ResponseEnvioMensajeTransaccional>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseEnvioMensajeTransaccional(),
                StatusCode = 200,
                Descripcion = "desc"
            };
            _negocioMock.Setup(n => n.GenerarMensajeOTP(request)).Returns(respuesta);

            var result = _controller.EnviarMensajeOTP(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public void PagarPregago_CodigoOTPInvalido_Else()
        {
            var request = new RequestPagarPrepago { Valor = 1000, CodigoOTP = 123 }; // Menos de 6 dígitos
            var result = _controller.PagarPregago(request);

            Assert.That(result.Error, Is.True);
            Assert.That(result.Mensaje, Is.EqualTo("El código OTP debe tener 6 dígitos"));
        }

        [Test]
        public void PagarPregago_CodigoOTPValido_DevuelveRespuesta()
        {
            var request = new RequestPagarPrepago { Valor = 1000, CodigoOTP = 123456 };
            var respuesta = new RespuestaGeneral<ResponsePagarPrepago>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponsePagarPrepago(),
                StatusCode = 200,
                Descripcion = "desc"
            };
            _negocioMock.Setup(n => n.ValidarGenerarMovimiento(request)).Returns(respuesta);

            var result = _controller.PagarPregago(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public void PagarPregago_Null_ArgumentNullException()
        {
            Assert.That(() => _controller.PagarPregago(null), Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void NotificacionTransaccionNovasoft_DevuelveOk()
        {
            var request = new RequestNotificacionTransaccion();
            var respuesta = new RespuestaGeneral<bool> { Error = false, Mensaje = "ok", Resultado = true, StatusCode = 200, Descripcion = "desc" };
            _negocioNovasoftMock.Setup(n => n.NotificacionTransaccionNovasoft(request)).Returns(respuesta);

            var result = _controller.NotificacionTransaccionNovasoft(request) as OkObjectResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Value, Is.EqualTo(respuesta));
        }

        [Test]
        public void NotificacionPorLoteTransaccionNovasoft_DevuelveOk()
        {
            var request = new List<RequestNotificacionTransaccion> { new RequestNotificacionTransaccion() };
            var respuesta = new RespuestaGeneral<List<ResponseNotificacionLoteTransaccionNovasoft>>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new List<ResponseNotificacionLoteTransaccionNovasoft>(),
                StatusCode = 200,
                Descripcion = "desc"
            };
            _negocioNovasoftMock.Setup(n => n.NotificacionPorLoteTransaccionNovasoft(request)).Returns(respuesta);

            var result = _controller.NotificacionPorLoteTransaccionNovasoft(request) as OkObjectResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Value, Is.EqualTo(respuesta));
        }

        [Test]
        public void ConsultarCuentaBancariaConMovimientoEnProceso_DevuelveOk()
        {
            var request = new RequestCuentaBancariaEnProceso();
            var respuesta = new RespuestaGeneral<ResponseCuentaBancariaEnProceso>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseCuentaBancariaEnProceso(),
                StatusCode = 200,
                Descripcion = "desc"
            };
            _negocioNovasoftMock.Setup(n => n.ConsultarCuentaBancariaConMovimientoEnProceso(request)).Returns(respuesta);

            var result = _controller.ConsultarCuentaBancariaConMovimientoEnProceso(request) as OkObjectResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Value, Is.EqualTo(respuesta));
        }

        [Test]
        public void AnulacionGuia_DevuelveRespuesta()
        {
            var request = new RequestAnulacion
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                NumeroGuia = "G123"
            };
            var respuesta = new RespuestaGeneral<ResponseAnulacion>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseAnulacion(),
                StatusCode = 200,
                Descripcion = "desc"
            };
            _negocioMock.Setup(n => n.GenerarAnulacionGuia(request)).Returns(respuesta);

            var result = _controller.AnulacionGuia(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public void AnulacionGuia_Null_ArgumentNullException()
        {
            Assert.That(() => _controller.AnulacionGuia(null), Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void DevolucionPorCambioDeEstado_DevuelveRespuesta()
        {
            var request = new RequestDevolucionPorCambioDeEstado
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                NumeroGuia = "G123"
            };
            var respuesta = new RespuestaGeneral<ResponseDevolucionPorCambioDeEstado>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseDevolucionPorCambioDeEstado(),
                StatusCode = 200,
                Descripcion = "desc"
            };
            _negocioMock.Setup(n => n.GenerarDevolucionPorCambioDeEstado(request)).Returns(respuesta);

            var result = _controller.DevolucionPorCambioDeEstado(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }

        [Test]
        public void DevolucionPorCambioDeEstado_Null_ArgumentNullException()
        {
            Assert.That(() => _controller.DevolucionPorCambioDeEstado(null), Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void MarcarRegistroCajaBancoAuxiliarPorIdSolicitudCxP_InvocaNegocio()
        {
            var request = new RequestMarcarRegistroCajaBanco { ListaIdSolicitudCxP = ["id123"], Estado = 1UL };
            bool llamado = false;
            // El controlador llama a MarcarRegistroReversoTransferenciaCajaBancoAuxiliar, no a MarcarRegistroCajaBancoAuxiliar
            _negocioMock.Setup(n => n.MarcarRegistroReversoTransferenciaCajaBancoAuxiliar(request.ListaIdSolicitudCxP, 1UL)).Callback(() => llamado = true);

            var result = _controller.MarcarRegistroCajaBancoAuxiliarPorIdSolicitudCxP(request) as OkResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(llamado, Is.True);
        }

        [Test]
        public void CrearBeneficiario_CuandoRequestEsNulo_LanzaArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() =>
                _controller.CrearBeneficiario(null)
            );
        }

        [Test]
        public void CrearBeneficiario_CuandoCodigoOTPEsInvalido_RetornaErrorSinLlamarAlNegocio()
        {
            // Arrange
            var requestConOtpCorto = new RequestBeneficiario
            {
                CodigoOtp = "123",
            };

            // Act
            var resultado = _controller.CrearBeneficiario(requestConOtpCorto);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.Mensaje, Is.EqualTo("El código OTP debe tener 6 dígitos"));
            });
            _negocioMock.Verify(n => n.CrearBeneficiario(It.IsAny<RequestBeneficiario>()), Times.Never);
        }

        [Test]
        public void CrearBeneficiario_CuandoRequestEsValido_LlamaAlNegocioYRetornaSuRespuesta()
        {
            // Arrange
            var requestValido = new RequestBeneficiario
            {
                CodigoOtp = "123456",
            };

            var respuestaDelNegocio = new RespuestaGeneral<long>
            {
                Error = false,
                Resultado = 99L,
                StatusCode = (int)HttpStatusCode.OK
            };

            _negocioMock.Setup(n => n.CrearBeneficiario(requestValido))
                        .Returns(respuestaDelNegocio);

            // Act
            var resultado = _controller.CrearBeneficiario(requestValido);

            // Assert
            Assert.That(resultado, Is.SameAs(respuestaDelNegocio));
            _negocioMock.Verify(n => n.CrearBeneficiario(requestValido), Times.Once);
        }

        [Test]
        public void ConsultarBeneficiarios_CuandoNegocioEsExitoso_RetornaResultadoDelNegocio()
        {
            // Arrange
            var request = new RequestUsuarioInterPay
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "12345",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var respuestaNegocio = new RespuestaGeneral<List<ResponseBeneficiario>>
            {
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Resultado = [new() { IdBeneficiario = 1, PrimerNombre = "Juan" }]
            };

            _negocioMock.Setup(n => n.ConsultarBeneficiarios(request))
                        .Returns(respuestaNegocio);

            // Act
            var resultado = _controller.ConsultarBeneficiarios(request);

            // Assert
            Assert.That(resultado, Is.Not.Null);
            Assert.That(resultado, Is.SameAs(respuestaNegocio));
            _negocioMock.Verify(n => n.ConsultarBeneficiarios(request), Times.Once);
        }

        [Test]
        public void ConsultarBeneficiarios_CuandoNegocioLanzaExcepcion_PropagaLaExcepcion()
        {
            // Arrange
            var request = new RequestUsuarioInterPay
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "12345",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            _negocioMock.Setup(n => n.ConsultarBeneficiarios(request))
                        .Throws(new InvalidOperationException("Error de base de datos simulado"));

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                _controller.ConsultarBeneficiarios(request)
            );
        }

        [Test]
        public void InactivarBeneficiario_CuandoRequestEsNulo_LanzaArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() =>
                _controller.InactivarBeneficiario(null)
            );
        }

        [Test]
        public void InactivarBeneficiario_CuandoNegocioRetornaError_ControllerPropagaRespuestaError()
        {
            // Arrange: el negocio retorna error cuando el beneficiario no existe
            var request = new RequestInactivarBeneficiario { IdBeneficiario = 99 };
            var respuestaError = new RespuestaGeneral<bool>
            {
                Error = true,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Mensaje = "No se encontró el beneficiario a eliminar"
            };

            _negocioMock.Setup(n => n.InactivarBeneficiario(request)).Returns(respuestaError);

            // Act
            var resultado = _controller.InactivarBeneficiario(request);

            // Assert
            Assert.That(resultado, Is.SameAs(respuestaError));
            _negocioMock.Verify(n => n.InactivarBeneficiario(request), Times.Once);
        }

        [Test]
        public void InactivarBeneficiario_CuandoNegocioRetornaOtroError_ControllerPropagaRespuestaError()
        {
            // Arrange: el negocio retorna error cuando el beneficiario no pertenece al cliente
            var request = new RequestInactivarBeneficiario { IdBeneficiario = 1 };
            var respuestaError = new RespuestaGeneral<bool>
            {
                Error = true,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Mensaje = "El beneficiario no pertenece al cliente indicado"
            };

            _negocioMock.Setup(n => n.InactivarBeneficiario(request)).Returns(respuestaError);

            // Act
            var resultado = _controller.InactivarBeneficiario(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Mensaje, Is.EqualTo("El beneficiario no pertenece al cliente indicado"));
            });
            _negocioMock.Verify(n => n.InactivarBeneficiario(request), Times.Once);
        }

        [Test]
        public void InactivarBeneficiario_CuandoRequestEsValido_LlamaAlNegocioYRetornaSuRespuesta()
        {
            // Arrange
            var requestValido = new RequestInactivarBeneficiario
            {
                IdBeneficiario = 123,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes
            };

            var respuestaDelNegocio = new RespuestaGeneral<bool>
            {
                Error = false,
                Resultado = true,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Beneficiario eliminado correctamente"
            };

            _negocioMock.Setup(n => n.InactivarBeneficiario(requestValido))
                        .Returns(respuestaDelNegocio);

            // Act
            var resultado = _controller.InactivarBeneficiario(requestValido);

            // Assert
            Assert.That(resultado, Is.SameAs(respuestaDelNegocio));
            _negocioMock.Verify(n => n.InactivarBeneficiario(requestValido), Times.Once);
        }

        #region EditarBeneficiario

        [Test]
        public void EditarBeneficiario_CuandoRequestEsNulo_LanzaArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() =>
                _controller.EditarBeneficiario(null)
            );
        }

        [Test]
        public void EditarBeneficiario_CuandoRequestEsValido_LlamaAlNegocioYRetornaSuRespuesta()
        {
            // Arrange
            var request = new RequestBeneficiario
            {
                IdBeneficiario = 5,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                PrimerNombre = "Carlos",
                PrimerApellido = "Gomez"
            };

            var respuestaDelNegocio = new RespuestaGeneral<long>
            {
                Error = false,
                Resultado = 5L,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Beneficiario actualizado correctamente"
            };

            _negocioMock.Setup(n => n.EditarBeneficiario(request)).Returns(respuestaDelNegocio);

            // Act
            var resultado = _controller.EditarBeneficiario(request);

            // Assert
            Assert.That(resultado, Is.SameAs(respuestaDelNegocio));
            _negocioMock.Verify(n => n.EditarBeneficiario(request), Times.Once);
        }

        [Test]
        public void EditarBeneficiario_CuandoNegocioRetornaError_ControllerPropagaRespuestaError()
        {
            // Arrange
            var request = new RequestBeneficiario
            {
                IdBeneficiario = 5,
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123456789"
            };

            var respuestaError = new RespuestaGeneral<long>
            {
                Error = true,
                StatusCode = (int)HttpStatusCode.NotFound,
                Mensaje = "No se encontró el beneficiario a editar"
            };

            _negocioMock.Setup(n => n.EditarBeneficiario(request)).Returns(respuestaError);

            // Act
            var resultado = _controller.EditarBeneficiario(request);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.True);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Mensaje, Is.EqualTo("No se encontró el beneficiario a editar"));
            });
            _negocioMock.Verify(n => n.EditarBeneficiario(request), Times.Once);
        }

        #endregion

        #region TransferenciaEntreInterPay

        [Test]
        public void TransferenciaEntreInterPay_CuandoRequestEsNulo_LanzaArgumentNullException()
        {
            Assert.That(() => _controller.TransferenciaEntreInterPay(null!), Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void TransferenciaEntreInterPay_CuandoCodigoOTPEsNulo_RetornaErrorSinLlamarAlNegocio()
        {
            var request = new RequestSolicitarTransaccion { Valor = 1000, CodigoOtp = null };

            var resultado = _controller.TransferenciaEntreInterPay(request);

            Assert.That(resultado.Error, Is.True);
            Assert.That(resultado.Mensaje, Does.Contain("OTP"));
            _negocioMock.Verify(n => n.DatosTransferenciaCorrectos(It.IsAny<RequestSolicitarTransaccion>()), Times.Never);
            _negocioMock.Verify(n => n.TranferenciaEntreInterPay(It.IsAny<RequestSolicitarTransaccion>()), Times.Never);
        }

        [Test]
        public void TransferenciaEntreInterPay_CuandoCodigoOTPTieneLongitudIncorrecta_RetornaErrorSinLlamarAlNegocio()
        {
            var request = new RequestSolicitarTransaccion { Valor = 1000, CodigoOtp = "12345" };

            var resultado = _controller.TransferenciaEntreInterPay(request);

            Assert.That(resultado.Error, Is.True);
            Assert.That(resultado.Mensaje, Does.Contain("6 dígitos"));
            _negocioMock.Verify(n => n.TranferenciaEntreInterPay(It.IsAny<RequestSolicitarTransaccion>()), Times.Never);
        }

        [Test]
        public void TransferenciaEntreInterPay_CuandoValidacionOTPFalla_RetornaBadRequest()
        {
            var request = new RequestSolicitarTransaccion { Valor = 1000, CodigoOtp = "123456" };
            _negocioMock.Setup(n => n.DatosTransferenciaCorrectos(request))
                .Returns(new RespuestaGeneral<bool> { Resultado = false, Mensaje = "Datos inválidos" });

            var resultado = _controller.TransferenciaEntreInterPay(request);

            Assert.That(resultado.Error, Is.True);
            Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            _negocioMock.Verify(n => n.TranferenciaEntreInterPay(It.IsAny<RequestSolicitarTransaccion>()), Times.Never);
        }

        [Test]
        public void TransferenciaEntreInterPay_CuandoRequestEsValido_RetornaRespuestaDelNegocio()
        {
            var request = new RequestSolicitarTransaccion { Valor = 1000, CodigoOtp = "123456" };
            var respuestaNegocio = new RespuestaGeneral<long>
            {
                Error = false,
                Resultado = 1,
                StatusCode = (int)HttpStatusCode.OK
            };
            _negocioMock.Setup(n => n.DatosTransferenciaCorrectos(request))
                .Returns(new RespuestaGeneral<bool> { Resultado = true });
            _negocioMock.Setup(n => n.TranferenciaEntreInterPay(request)).Returns(respuestaNegocio);

            var resultado = _controller.TransferenciaEntreInterPay(request);

            Assert.That(resultado, Is.EqualTo(respuestaNegocio));
            _negocioMock.Verify(n => n.TranferenciaEntreInterPay(request), Times.Once);
        }

        #endregion

        #region ConsultarClientePorIdBolsillo

        [Test]
        public void ConsultarClientePorIdBolsillo_DevuelveRespuestaDelNegocio()
        {
            var idBolsillo = "1234567890";
            var respuestaNegocio = new RespuestaGeneral<List<ResponseBeneficiario>>
            {
                Error = false,
                Resultado = new List<ResponseBeneficiario> { new ResponseBeneficiario() },
                StatusCode = (int)HttpStatusCode.OK
            };
            _negocioMock.Setup(n => n.ConsultarClientePorIdBolsillo(idBolsillo)).Returns(respuestaNegocio);

            var resultado = _controller.ConsultarClientePorIdBolsillo(idBolsillo);

            Assert.That(resultado, Is.EqualTo(respuestaNegocio));
            _negocioMock.Verify(n => n.ConsultarClientePorIdBolsillo(idBolsillo), Times.Once);
        }

        [Test]
        public void ConsultarClientePorIdBolsillo_CuandoNegocioRetornaError_RetornaRespuestaConError()
        {
            var idBolsillo = "999";
            var respuestaNegocio = new RespuestaGeneral<List<ResponseBeneficiario>>
            {
                Error = true,
                StatusCode = (int)HttpStatusCode.NotFound,
                Mensaje = "Cliente no encontrado"
            };
            _negocioMock.Setup(n => n.ConsultarClientePorIdBolsillo(idBolsillo)).Returns(respuestaNegocio);

            var resultado = _controller.ConsultarClientePorIdBolsillo(idBolsillo);

            Assert.That(resultado.Error, Is.True);
            Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
        }

        #endregion
    }
}
