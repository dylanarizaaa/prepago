using _3.TransaccionesNegocio.Interface;
using _3.TransaccionesNegocio.Negocio.Interface;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Seguridad;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace _1.TransaccionesServicios.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ValidarRolPorMetodo("Rol_CP_Inter_Interpay")]
    public class TransaccionesController(INegocio _negocioPrepago, INegocioNovasoft _negocioNovasoft) : ControllerBase
    {
        /// <summary>
        /// Método que permite la creación de un cliente, una cuenta prepago y log de cuenta prepago
        /// </summary>
        /// <param name="DatosClientePrepago">Información de la cuenta prepago</param>
        /// <returns>Objeto RespuestaGeneral con resultado true en caso de activar la cuenta prepago</returns>
        /// <exception cref="ArgumentNullException"></exception>
        [HttpPost]
        [Route("ActivarCuentaPrepago")]
        public RespuestaGeneral<string> ActivarCuentaPrepago(RequestClientePrepago DatosClientePrepago)
        {
            ArgumentNullException.ThrowIfNull(DatosClientePrepago);
            return _negocioPrepago.ActivarCuentaPrepago(DatosClientePrepago);
        }

        /// <summary>
        /// Método que permite la actualizacion de un cliente, una cuenta prepago y log de cuenta prepago
        /// </summary>
        /// <param name="DatosClientePrepago">Información de la cuenta prepago</param>
        /// <returns>Objeto RespuestaGeneral con resultado true en caso de actualizar la cuenta prepago</returns>
        /// <exception cref="ArgumentNullException"></exception>
        [HttpPost]
        [Route("ActualizarClientePrepago")]
        public RespuestaGeneral<string> ActualizarClientePrepago(RequestClientePrepago DatosClientePrepago)
        {
            ArgumentNullException.ThrowIfNull(DatosClientePrepago);
            return _negocioPrepago.ActualizarClientePrepago(DatosClientePrepago);
        }

        /// <summary>
        /// Método que permite realizar un movimiento
        /// </summary>
        /// <param name="DatosMovimiento">Datos para la generación de un movimiento</param>
        /// <returns>Objeto con la información de la acción</returns>
        [HttpPost]
        [Route("GenerarMovimiento")]
        public RespuestaGeneral<long> GenerarMovimiento(RequestMovimiento DatosMovimiento)
        {
            ArgumentNullException.ThrowIfNull(DatosMovimiento);
            return _negocioPrepago.GenerarMovimiento(DatosMovimiento);
        }

        /// <summary>
        /// Método que permite realizar un movimiento
        /// </summary>
        /// <param name="DatosMovimiento">Datos para la generación de un movimiento</param>
        /// <returns>Objeto con la información de la acción</returns>
        [HttpPost]
        [Route("SolicitarTransferencia")]
        public async Task<RespuestaGeneral<long>> SolicitarTransferencia(RequestSolicitarTransaccion DatosTransferencia)
        {
            RespuestaGeneral<long> Respuesta;

            ArgumentNullException.ThrowIfNull(DatosTransferencia);

            Respuesta = ValidarEstructuraCodigoOTP<long>(DatosTransferencia.CodigoOtp);
            if (Respuesta.Error)
            {
                return Respuesta;
            }

            // Compprueba el OTP y lo actualiza para no utilizarlo de nuevo
            RespuestaGeneral<bool> validacionOTP = _negocioPrepago.DatosTransferenciaCorrectos(DatosTransferencia);

            if(!validacionOTP.Resultado)
            {
                Respuesta = new RespuestaGeneral<long>
                {
                    Error = true,
                    Mensaje = validacionOTP.Mensaje,
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
                return Respuesta;
            }          

            return await _negocioNovasoft.SolicitarTranferencia(DatosTransferencia);
        }

        /// <summary>
        /// Método que permite realizar el envío de un código OTP
        /// </summary>
        /// <param name="DatosEnvio"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("EnviarMensajeOTP")]
        public RespuestaGeneral<ResponseEnvioMensajeTransaccional> EnviarMensajeOTP(RequestEnvioMensajeTransaccional DatosEnvio)
        {
            ArgumentNullException.ThrowIfNull(DatosEnvio);
            return _negocioPrepago.GenerarMensajeOTP(DatosEnvio);
        }

        /// <summary>
        /// Método que permite realizar la validación de un código otp y generación de movimiento de pago prepago
        /// </summary>
        /// <param name="DatosMovimiento">Datos para generar el pago con cuenta prepago</param>
        /// <returns>Objeto con la información de la acción</returns>
        [HttpPost]
        [Route("PagarPregago")]
        public RespuestaGeneral<ResponsePagarPrepago> PagarPregago(RequestPagarPrepago DatosMovimiento)
        {
            ArgumentNullException.ThrowIfNull(DatosMovimiento);
            RespuestaGeneral<ResponsePagarPrepago> Respuesta;
            Respuesta = ValidarEstructuraCodigoOTP<ResponsePagarPrepago>(DatosMovimiento.CodigoOTP.ToString());
            if (Respuesta.Error)
            {
                return Respuesta;
            }
            return _negocioPrepago.ValidarGenerarMovimiento(DatosMovimiento);
        }

        /// <summary>
        /// Notificacion del estado de la transaccion por novasoft
        /// </summary>
        /// <param name="Notificacion"></param>
        /// <returns></returns>
        [HttpPost("EstadoSolicitudRetiro")]
        [ProducesResponseType(typeof(RespuestaGeneral<bool>), StatusCodes.Status200OK)]
        public IActionResult NotificacionTransaccionNovasoft(RequestNotificacionTransaccion Notificacion)
        {
            ArgumentNullException.ThrowIfNull(Notificacion);
            return Ok(_negocioNovasoft.NotificacionTransaccionNovasoft(Notificacion));
        }

        /// <summary>
        /// Notificacion del estado de la transaccion por novasoft
        /// </summary>
        /// <param name="Notificacion"></param>
        /// <returns></returns>
        [HttpPost("EstadoLoteSolicitudRetiro")]
        [ProducesResponseType(typeof(RespuestaGeneral<List<ResponseNotificacionLoteTransaccionNovasoft>>), StatusCodes.Status200OK)]
        public IActionResult NotificacionPorLoteTransaccionNovasoft(List<RequestNotificacionTransaccion> Notificacion)
        {
            ArgumentNullException.ThrowIfNull(Notificacion);
            Console.WriteLine("***************INICIA PROCESO DE ESTADO LOTE SOLICITUD RETIRO***************");
            return Ok(_negocioNovasoft.NotificacionPorLoteTransaccionNovasoft(Notificacion));
        }

        /// <summary>
        /// Consultar el ID del numero de cuenta que tiene un movimiento En Proceso
        /// </summary>
        /// <param name="Notificacion"></param>
        /// <returns></returns>
        [HttpPost("CuentaBancariaConMovimientoEnProceso")]
        [ProducesResponseType(typeof(RespuestaGeneral<ResponseCuentaBancariaEnProceso>), StatusCodes.Status200OK)]
        public IActionResult ConsultarCuentaBancariaConMovimientoEnProceso(RequestCuentaBancariaEnProceso Usuario)
        {
            ArgumentNullException.ThrowIfNull(Usuario);
            return Ok(_negocioNovasoft.ConsultarCuentaBancariaConMovimientoEnProceso(Usuario));
        }

        /// <summary>
        /// Método que permite realizar la anulación de un pago de guía.
        /// </summary>
        /// <param name="DatosMovimiento">Objeto que contiene los datos necesarios para realizar la anulación de la guía.</param>
        /// <returns>
        /// Retorna un objeto de tipo <see cref="RespuestaGeneral{T}"/> que contiene la información de la transacción,
        /// incluyendo el identificador del movimiento generado en caso de éxito.
        /// </returns>
        [HttpPost]
        [Route("AnulacionGuia")]
        public RespuestaGeneral<ResponseAnulacion> AnulacionGuia(RequestAnulacion DatosMovimiento)
        {
            ArgumentNullException.ThrowIfNull(DatosMovimiento);
            return _negocioPrepago.GenerarAnulacionGuia(DatosMovimiento);
        }

        [HttpPost]
        [Route("DevolucionPorCambioDeEstado")]
        public RespuestaGeneral<ResponseDevolucionPorCambioDeEstado> DevolucionPorCambioDeEstado(RequestDevolucionPorCambioDeEstado DatosMovimiento)
        {
            ArgumentNullException.ThrowIfNull(DatosMovimiento);
            return _negocioPrepago.GenerarDevolucionPorCambioDeEstado(DatosMovimiento);
        }

        /// <summary>
        /// Marca el registro de un movimiento como reportado a caja banco auxiliar.
        /// Busca el movimiento asociado a la solicitud de transferencia identificada por el IdSolicitudCxP,
        /// y si existe, actualiza el campo MppReportadoAcajaBanco a 1 y guarda los cambios en la base de datos.
        /// </summary>
        /// <param name="IdSolicitudCxP">Identificador de la solicitud de cuentas por pagar (CPX).</param>
        [HttpPost]
        [Route("MarcarRegistroCajaBancoAuxiliar")]
        public IActionResult MarcarRegistroCajaBancoAuxiliarPorIdSolicitudCxP(RequestMarcarRegistroCajaBanco Datos)
        {
            ArgumentNullException.ThrowIfNull(Datos);
            _negocioPrepago.MarcarRegistroReversoTransferenciaCajaBancoAuxiliar(Datos.ListaIdSolicitudCxP, Datos.Estado);
            return Ok();
        }

        [HttpPost]
        [Route("CrearBeneficiario")]
        public RespuestaGeneral<long> CrearBeneficiario(RequestBeneficiario Beneficiario)
        {
            ArgumentNullException.ThrowIfNull(Beneficiario);
            RespuestaGeneral<long> Respuesta;
            Respuesta = ValidarEstructuraCodigoOTP<long>(Beneficiario.CodigoOtp);
            if (Respuesta.Error)
            {
                return Respuesta;
            }
            return _negocioPrepago.CrearBeneficiario(Beneficiario);
        }
        [HttpPost]
        [Route("EditarBeneficiario")]
        public RespuestaGeneral<long> EditarBeneficiario(RequestBeneficiario beneficiario)
        {
            ArgumentNullException.ThrowIfNull(beneficiario);
            return _negocioPrepago.EditarBeneficiario(beneficiario);
        }

        [HttpGet]
        [Route("ConsultarBeneficiarios")]
        public RespuestaGeneral<List<ResponseBeneficiario>> ConsultarBeneficiarios([FromQuery] RequestUsuarioInterPay requestUsuarioInterPay)
        {
            ArgumentNullException.ThrowIfNull(requestUsuarioInterPay);
            return _negocioPrepago.ConsultarBeneficiarios(requestUsuarioInterPay);
        }

        [HttpPost]
        [Route("InactivarBeneficiario")]
        public RespuestaGeneral<bool> InactivarBeneficiario(RequestInactivarBeneficiario requestBeneficiario)
        {
            ArgumentNullException.ThrowIfNull(requestBeneficiario);
            return _negocioPrepago.InactivarBeneficiario(requestBeneficiario);
        }

        [HttpPost]
        [Route("TransferenciaEntreInterPay")]
        public RespuestaGeneral<long> TransferenciaEntreInterPay(RequestSolicitarTransaccion DatosTransferencia)
        {
            RespuestaGeneral<long> Respuesta;

            ArgumentNullException.ThrowIfNull(DatosTransferencia);

            Respuesta = ValidarEstructuraCodigoOTP<long>(DatosTransferencia.CodigoOtp);
            if (Respuesta.Error)
            {
                return Respuesta;
            }

            RespuestaGeneral<bool> validacionOTP = _negocioPrepago.DatosTransferenciaCorrectos(DatosTransferencia);

            if (validacionOTP.Resultado == false)
            {
                Respuesta = new RespuestaGeneral<long>
                {
                    Error = true,
                    Mensaje = validacionOTP.Mensaje,
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
                return Respuesta;
            }

            return _negocioPrepago.TranferenciaEntreInterPay(DatosTransferencia);
        }
        [HttpGet]
        [Route("ConsultarClientePorIdBolsillo")]
        public RespuestaGeneral<List<ResponseBeneficiario>> ConsultarClientePorIdBolsillo([FromQuery] string idBolsillo)
        {
            return _negocioPrepago.ConsultarClientePorIdBolsillo(idBolsillo);
        }
        private static RespuestaGeneral<T> ValidarEstructuraCodigoOTP<T>(string CodigoOtp)
        {
            RespuestaGeneral<T> respuesta = new();
            if (string.IsNullOrEmpty(CodigoOtp))
            {
                respuesta.Error = true;
                respuesta.Mensaje = "El código OTP no puede ser nulo o vacío";
                return respuesta;
            }
            if (CodigoOtp.Length != 6)
            {
                respuesta.Error = true;
                respuesta.Mensaje = "El código OTP debe tener 6 dígitos";
                return respuesta;
            }
            if (!int.TryParse(CodigoOtp, out _))
            {
                respuesta.Error = true;
                respuesta.Mensaje = "El código OTP debe contener solo dígitos numéricos";
                return respuesta;
            }
            return respuesta;
        }
    }
}
