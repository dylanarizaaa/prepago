using _2.SeguridadNegocio.Interface;
using _4.SeguridadTransversal.Entidades;
using _4.SeguridadTransversal.Entidades.Entidades;
using Amazon.CognitoIdentityProvider.Model;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace _1.SeguridadServicios.Controllers
{
    [Route("api/Seguridad/[controller]")]
    [ApiController]
    public class TransaccionesController(INegocio _negocioPrepago) : ControllerBase
    {
        /// <summary>
        /// Generar Token
        /// </summary>
        /// <param name="SolicitudToken"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ObtenerToken")]
        public async Task<InitiateAuthResponse> ObtenerToken(TokenSolicitud SolicitudToken)
        {
            try
            {
                InitiateAuthResponse respuesta = await _negocioPrepago.ObtenerToken(SolicitudToken);
                return respuesta;
            }
            catch (Exception ex)
            {
                Console.WriteLine("***************Error de ECS (principal)***************");
                Console.WriteLine(JsonConvert.SerializeObject(ex));
                throw new Exception($"Error al obtener el token (controlador): {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Método que permite realizar el envío de un código OTP
        /// </summary>
        /// <param name="DatosEnvio"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("EnviarMensajeOTP")]
        public async Task<RespuestaGeneral<ResponseEnvioMensajeTransaccional>?> EnviarMensajeOTP(RequestEnvioMensajeTransaccional DatosEnvio)
        {
            return await _negocioPrepago.EnviarMensajeOTP(DatosEnvio);
        }

        /// <summary>
        /// Método que permite realizar la validación de un código otp y generación de movimiento de pago prepago
        /// </summary>
        /// <param name="DatosMovimiento">Datos para generar el pago con cuenta prepago</param>
        /// <returns>Objeto con la información de la acción</returns>
        [HttpPost]
        [Route("PagarPregago")]
        public async Task<RespuestaGeneral<ResponsePagarPrepago>?> PagarPregago(RequestPagarPrepago DatosMovimiento)
        {
            return await _negocioPrepago.PagarPrepago(DatosMovimiento);
        }

        /// <summary>
        /// Método que permite realizar la anulación de una guia
        /// </summary>
        /// <param name="DatosMovimiento">Datos para generar la anulación de una guia</param>
        /// <returns>Objeto con la información de la acción</returns>
        [HttpPost]
        [Route("AnulacionGuia")]
        public async Task<RespuestaGeneral<ResponseAnulacion>?> AnulacionGuia(RequestAnulacion DatosMovimiento)
        {
            try
            {
                Console.WriteLine("***************INICIA PROCESO DE ANULACION GUIA de ECS (principal)***************");
                Console.WriteLine("DATOS MOVIMIENTO: " + JsonConvert.SerializeObject(JsonConvert.SerializeObject(DatosMovimiento)));
                RespuestaGeneral<ResponseAnulacion>? respuesta = await _negocioPrepago.GenerarAnulacionGuia(DatosMovimiento);
                Console.WriteLine("Respuesta Anulacion ´Guias: " + JsonConvert.SerializeObject(respuesta));
                Console.WriteLine("***************FINALIZA PROCESO DE ANULACION GUIA de ECS (principal)***************");
                return respuesta;
            }
            catch (Exception ex)
            {
                Console.WriteLine("***************ERROR INICIA PROCESO DE ANULACION GUIA de ECS (principal)***************");
                Console.WriteLine(JsonConvert.SerializeObject(ex));
                throw new Exception($"ERROR AL REALIZARE ANULACION (controlador): {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Notificacion del estado de la transaccion por novasoft
        /// </summary>
        /// <param name="Notificacion"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("EstadoLoteSolicitudRetiro")]
        public async Task<RespuestaGeneral<List<ResponseNotificacionLoteTransaccionNovasoft>?>> NotificacionTransaccionNovasoft(List<RequestNotificacionTransaccion> Notificacion)
        {
            return await _negocioPrepago.NotificacionTransaccionNovasoft(Notificacion);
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
            _negocioPrepago.MarcarRegistroReversoTransferenciaCajaBancoAuxiliar(Datos);
            return Ok();
        }
    }
}
